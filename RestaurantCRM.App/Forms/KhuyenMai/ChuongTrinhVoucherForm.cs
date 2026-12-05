using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Controls;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Models;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Forms.KhuyenMai
{
    public class ChuongTrinhVoucherForm : Form
    {
        private readonly KhuyenMaiService _service;
        private readonly ChuongTrinhDto _chuongTrinh;

        private List<VoucherDto> _voucherList = new List<VoucherDto>();

        public bool HasChanges { get; private set; }

        private bool IsProgramEnded =>
            string.Equals(_chuongTrinh?.TrangThai, "Đã kết thúc", StringComparison.OrdinalIgnoreCase);

        // UI Stats
        private Label _lblStatTong;
        private Label _lblStatVoucherDon;
        private Label _lblStatVoucherLoai;
        private Label _lblStatVoucherMon;

        private TabControl _tabMain;
        private TabPage _tabDon;
        private TabPage _tabLoai;
        private TabPage _tabMon;

        // DataGridViews cho 3 tab voucher
        private DataGridView _dgvVoucherDon;
        private DataGridView _dgvVoucherLoai;
        private DataGridView _dgvVoucherMon;

        // Controls tìm kiếm & lọc trạng thái
        private TextBox _txtSearchDon;
        private ComboBox _cboStatusDon;

        private TextBox _txtSearchLoai;
        private ComboBox _cboStatusLoai;

        private TextBox _txtSearchMon;
        private ComboBox _cboStatusMon;

        // Mã voucher (MaKmvoucher) cần chọn sẵn sau lần tải đầu (mở từ tab "Tất cả mã khuyến mãi")
        private string _focusMaKmvoucher;

        public ChuongTrinhVoucherForm(KhuyenMaiService service, ChuongTrinhDto chuongTrinh, string focusMaKmvoucher = null)
        {
            _service = service ?? new KhuyenMaiService();
            _chuongTrinh = chuongTrinh ?? throw new ArgumentNullException(nameof(chuongTrinh));
            _focusMaKmvoucher = focusMaKmvoucher;

            Text = $"Voucher chương trình [{_chuongTrinh.MaChuongTrinh}] {_chuongTrinh.TenChuongTrinh}";
            Size = new Size(1220, 740);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = ThemeManager.Bg;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            InitFormLayout();
            LoadVouchersAsync();

            // Vừa màn hình: không tràn xuống Taskbar trên laptop / màn hình phóng to 125–150%
            Load += (s, e) => UiStyler.FitToScreen(this);
        }

        private void InitFormLayout()
        {
            Padding = new Padding(14, 6, 14, 10);

            // ── 1. Header (Thông tin chương trình + Thao tác nhanh) ───────
            var header = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = ThemeManager.Bg };

            var lblTitle = new Label
            {
                Text = $"[{_chuongTrinh.MaChuongTrinh}] {_chuongTrinh.TenChuongTrinh}",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = ThemeManager.Ink,
                Location = new Point(10, 8),
                AutoSize = false,
                Height = 32,
                AutoEllipsis = true,
                UseMnemonic = false
            };

            string startText = string.IsNullOrEmpty(_chuongTrinh.NgayBatDau) ? "-" : _chuongTrinh.NgayBatDau;
            string endText = string.IsNullOrEmpty(_chuongTrinh.NgayKetThuc) ? "Vô thời hạn" : _chuongTrinh.NgayKetThuc;
            string subText = $"Thời gian: {startText} → {endText}  •  Trạng thái: {_chuongTrinh.TrangThai}";
            if (IsProgramEnded)
                subText += "  •  Chương trình đã kết thúc (không thể thêm hoặc sửa voucher)";

            var lblSub = new Label
            {
                Text = subText,
                Font = new Font("Segoe UI", 9F),
                ForeColor = IsProgramEnded ? ThemeManager.Red : ThemeManager.Muted,
                Location = new Point(12, 44),
                AutoSize = false,
                Height = 20,
                AutoEllipsis = true,
                UseMnemonic = false
            };

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = ThemeManager.Bg,
                Padding = new Padding(0, 14, 8, 0)
            };

            var btnTaoVoucher = new Button
            {
                Text = "+ Tạo Voucher mới",
                Enabled = !IsProgramEnded
            };
            ButtonSkin.SetKind(btnTaoVoucher, ButtonSkin.Kind.Primary);
            PageKit.FitButton(btnTaoVoucher);
            btnTaoVoucher.Margin = new Padding(8, 0, 0, 0);
            btnTaoVoucher.Click += (s, e) => OpenTaoVoucherDialog(GetCurrentTabScope());

            var btnRefresh = new Button { Text = "Làm mới dữ liệu" };
            ButtonSkin.SetKind(btnRefresh, ButtonSkin.Kind.Secondary);
            PageKit.FitButton(btnRefresh);
            btnRefresh.Margin = new Padding(8, 0, 0, 0);
            btnRefresh.Click += (s, e) => LoadVouchersAsync();

            // Xuất / In danh sách voucher của tab đang mở
            var btnExport = ExportActions.CreateButton(() =>
            {
                var tab = _tabMain.SelectedTab;
                var grid = tab == _tabLoai ? _dgvVoucherLoai : tab == _tabMon ? _dgvVoucherMon : _dgvVoucherDon;
                var loai = tab == _tabLoai ? "theo loại món" : tab == _tabMon ? "theo món ăn" : "theo đơn hàng";
                return GridTable.FromGrid(grid, "Voucher " + loai + " – " + _chuongTrinh.TenChuongTrinh, "Chương trình: " + _chuongTrinh.MaChuongTrinh);
            });
            ButtonSkin.SetKind(btnExport, ButtonSkin.Kind.Secondary);
            PageKit.FitButton(btnExport);
            btnExport.Margin = new Padding(8, 0, 0, 0);

            actions.Controls.Add(btnTaoVoucher);
            actions.Controls.Add(btnRefresh);
            actions.Controls.Add(btnExport);
            header.Controls.Add(actions);
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);

            Action fitHeaderText = () =>
            {
                int maxW = Math.Max(160, actions.Left - 24);
                lblTitle.Width = maxW;
                lblSub.Width = maxW;
            };
            header.Resize += (s, e) => fitHeaderText();
            actions.SizeChanged += (s, e) => fitHeaderText();
            fitHeaderText();

            // ── 2. Thẻ KPI Thống kê voucher của chương trình ─────────────
            // Gọn 1 dòng chip (giống Đơn hàng)
            _lblStatTong = new Label { Text = "0" };
            _lblStatVoucherDon = new Label { Text = "0" };
            _lblStatVoucherLoai = new Label { Text = "0" };
            _lblStatVoucherMon = new Label { Text = "0" };

            var kpis = KpiStrip.Create(
                new KpiChip(_lblStatTong, "Tổng voucher CT", ThemeManager.Primary),
                new KpiChip(_lblStatVoucherDon, "Toàn đơn", ThemeManager.Violet),
                new KpiChip(_lblStatVoucherLoai, "Theo loại món", ThemeManager.Amber),
                new KpiChip(_lblStatVoucherMon, "Theo món ăn", ThemeManager.Green));

            // ── 3. Khung Card chứa 3 Tab Voucher ─────────────────────────
            var card = PageKit.NewCard();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(16, 12, 16, 14);

            _tabMain = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular)
            };

            _tabDon = new TabPage("Voucher theo đơn hàng");
            InitTabVoucherDon(_tabDon);
            _tabMain.TabPages.Add(_tabDon);

            _tabLoai = new TabPage("Voucher theo loại món");
            InitTabVoucherLoai(_tabLoai);
            _tabMain.TabPages.Add(_tabLoai);

            _tabMon = new TabPage("Voucher theo món ăn");
            InitTabVoucherMon(_tabMon);
            _tabMain.TabPages.Add(_tabMon);

            card.Controls.Add(_tabMain);
            Controls.Add(card);
            Controls.Add(kpis);
            Controls.Add(header);
            card.BringToFront();
        }

        // ================= TAB 1: VOUCHER THEO ĐƠN HÀNG (TOAN_DON) =================
        private void InitTabVoucherDon(TabPage tab)
        {
            tab.BackColor = Color.White;
            tab.Padding = new Padding(4, 2, 4, 4);

            var btnAdd = KhuyenMaiUi.CreateToolButton("Thêm Voucher đơn", ButtonSkin.Kind.Primary);
            btnAdd.Enabled = !IsProgramEnded;
            btnAdd.Click += (s, e) => OpenTaoVoucherDialog(scope: "TOAN_DON");

            var btnEdit = KhuyenMaiUi.CreateToolButton("Chỉnh sửa", ButtonSkin.Kind.Secondary);
            btnEdit.Enabled = !IsProgramEnded;
            btnEdit.Click += (s, e) => EditSelectedVoucher(_dgvVoucherDon);

            var btnDelete = KhuyenMaiUi.CreateToolButton("Xóa / Hủy mã", ButtonSkin.Kind.Danger);
            btnDelete.Click += async (s, e) => await DeleteSelectedVoucherAsync(_dgvVoucherDon);

            _txtSearchDon = new TextBox();
            _cboStatusDon = new ComboBox();
            _txtSearchDon.TextChanged += (s, e) => RenderVoucherDonGrid();
            _cboStatusDon.SelectedIndexChanged += (s, e) => RenderVoucherDonGrid();

            var toolbar = KhuyenMaiUi.CreateToolbar(btnAdd, btnEdit, btnDelete, _txtSearchDon, _cboStatusDon, "Tìm mã voucher, mức giảm...");
            tab.Controls.Add(toolbar);

            _dgvVoucherDon = KhuyenMaiUi.CreateStyledGrid();
            _dgvVoucherDon.Columns.Add("MaVoucher", "Mã Voucher");
            _dgvVoucherDon.Columns.Add("HinhThuc", "Mức giảm giá");
            _dgvVoucherDon.Columns.Add("GiaTriDonToiThieu", "Đơn tối thiểu");
            _dgvVoucherDon.Columns.Add("GiamToiDa", "Giảm tối đa");
            _dgvVoucherDon.Columns.Add("LuotDung", "Lượt áp dụng");
            _dgvVoucherDon.Columns.Add("NgayBatDau", "Bắt đầu");
            _dgvVoucherDon.Columns.Add("NgayKetThuc", "Kết thúc");
            _dgvVoucherDon.Columns.Add("TrangThai", "Trạng thái");

            _dgvVoucherDon.Columns["MaVoucher"].Width = 155;
            _dgvVoucherDon.Columns["HinhThuc"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvVoucherDon.Columns["HinhThuc"].FillWeight = 240;
            _dgvVoucherDon.Columns["HinhThuc"].MinimumWidth = 160;
            _dgvVoucherDon.Columns["GiaTriDonToiThieu"].Width = 140;
            _dgvVoucherDon.Columns["GiamToiDa"].Width = 130;
            _dgvVoucherDon.Columns["LuotDung"].Width = 130;
            _dgvVoucherDon.Columns["NgayBatDau"].Width = 110;
            _dgvVoucherDon.Columns["NgayKetThuc"].Width = 110;
            _dgvVoucherDon.Columns["TrangThai"].Width = 130;

            AttachVoucherGridEvents(_dgvVoucherDon);
            PageKit.FitColumns(_dgvVoucherDon);
            tab.Controls.Add(_dgvVoucherDon);
            _dgvVoucherDon.BringToFront();
        }

        // ================= TAB 2: VOUCHER THEO LOẠI MÓN (THEO_LOAI) =================
        private void InitTabVoucherLoai(TabPage tab)
        {
            tab.BackColor = Color.White;
            tab.Padding = new Padding(4, 2, 4, 4);

            var btnAdd = KhuyenMaiUi.CreateToolButton("Thêm Voucher loại món", ButtonSkin.Kind.Primary);
            btnAdd.Enabled = !IsProgramEnded;
            btnAdd.Click += (s, e) => OpenTaoVoucherDialog(scope: "THEO_LOAI");

            var btnEdit = KhuyenMaiUi.CreateToolButton("Chỉnh sửa", ButtonSkin.Kind.Secondary);
            btnEdit.Enabled = !IsProgramEnded;
            btnEdit.Click += (s, e) => EditSelectedVoucher(_dgvVoucherLoai);

            var btnDelete = KhuyenMaiUi.CreateToolButton("Xóa / Hủy mã", ButtonSkin.Kind.Danger);
            btnDelete.Click += async (s, e) => await DeleteSelectedVoucherAsync(_dgvVoucherLoai);

            _txtSearchLoai = new TextBox();
            _cboStatusLoai = new ComboBox();
            _txtSearchLoai.TextChanged += (s, e) => RenderVoucherLoaiGrid();
            _cboStatusLoai.SelectedIndexChanged += (s, e) => RenderVoucherLoaiGrid();

            var toolbar = KhuyenMaiUi.CreateToolbar(btnAdd, btnEdit, btnDelete, _txtSearchLoai, _cboStatusLoai, "Tìm mã voucher, loại món...");
            tab.Controls.Add(toolbar);

            _dgvVoucherLoai = KhuyenMaiUi.CreateStyledGrid();
            _dgvVoucherLoai.Columns.Add("MaVoucher", "Mã Voucher");
            _dgvVoucherLoai.Columns.Add("TenLoaiMon", "Nhóm loại món áp dụng");
            _dgvVoucherLoai.Columns.Add("HinhThuc", "Mức giảm giá");
            _dgvVoucherLoai.Columns.Add("GiaTriDonToiThieu", "Giá tối thiểu được giảm");
            _dgvVoucherLoai.Columns.Add("GiamToiDa", "Giảm tối đa");
            _dgvVoucherLoai.Columns.Add("LuotDung", "Lượt áp dụng");
            _dgvVoucherLoai.Columns.Add("NgayBatDau", "Bắt đầu");
            _dgvVoucherLoai.Columns.Add("NgayKetThuc", "Kết thúc");
            _dgvVoucherLoai.Columns.Add("TrangThai", "Trạng thái");

            _dgvVoucherLoai.Columns["MaVoucher"].Width = 140;
            _dgvVoucherLoai.Columns["TenLoaiMon"].Width = 180;
            _dgvVoucherLoai.Columns["HinhThuc"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvVoucherLoai.Columns["HinhThuc"].FillWeight = 280;
            _dgvVoucherLoai.Columns["HinhThuc"].MinimumWidth = 200;
            _dgvVoucherLoai.Columns["GiaTriDonToiThieu"].Width = 155;
            _dgvVoucherLoai.Columns["GiamToiDa"].Width = 120;
            _dgvVoucherLoai.Columns["LuotDung"].Width = 120;
            _dgvVoucherLoai.Columns["NgayBatDau"].Width = 105;
            _dgvVoucherLoai.Columns["NgayKetThuc"].Width = 105;
            _dgvVoucherLoai.Columns["TrangThai"].Width = 120;

            AttachVoucherGridEvents(_dgvVoucherLoai);
            PageKit.FitColumns(_dgvVoucherLoai);
            tab.Controls.Add(_dgvVoucherLoai);
            _dgvVoucherLoai.BringToFront();
        }

        // ================= TAB 3: VOUCHER THEO MÓN ĂN (THEO_MON) =================
        private void InitTabVoucherMon(TabPage tab)
        {
            tab.BackColor = Color.White;
            tab.Padding = new Padding(4, 2, 4, 4);

            var btnAdd = KhuyenMaiUi.CreateToolButton("Thêm Voucher món", ButtonSkin.Kind.Primary);
            btnAdd.Enabled = !IsProgramEnded;
            btnAdd.Click += (s, e) => OpenTaoVoucherDialog(scope: "THEO_MON");

            var btnEdit = KhuyenMaiUi.CreateToolButton("Chỉnh sửa", ButtonSkin.Kind.Secondary);
            btnEdit.Enabled = !IsProgramEnded;
            btnEdit.Click += (s, e) => EditSelectedVoucher(_dgvVoucherMon);

            var btnDelete = KhuyenMaiUi.CreateToolButton("Xóa / Hủy mã", ButtonSkin.Kind.Danger);
            btnDelete.Click += async (s, e) => await DeleteSelectedVoucherAsync(_dgvVoucherMon);

            _txtSearchMon = new TextBox();
            _cboStatusMon = new ComboBox();
            _txtSearchMon.TextChanged += (s, e) => RenderVoucherMonGrid();
            _cboStatusMon.SelectedIndexChanged += (s, e) => RenderVoucherMonGrid();

            var toolbar = KhuyenMaiUi.CreateToolbar(btnAdd, btnEdit, btnDelete, _txtSearchMon, _cboStatusMon, "Tìm mã voucher, tên món ăn...");
            tab.Controls.Add(toolbar);

            _dgvVoucherMon = KhuyenMaiUi.CreateStyledGrid();
            _dgvVoucherMon.Columns.Add("MaVoucher", "Mã Voucher");
            _dgvVoucherMon.Columns.Add("TenMon", "Tên món ăn áp dụng");
            _dgvVoucherMon.Columns.Add("HinhThuc", "Mức giảm ưu đãi");
            _dgvVoucherMon.Columns.Add("GiamToiDa", "Giảm tối đa");
            _dgvVoucherMon.Columns.Add("LuotDung", "Lượt áp dụng");
            _dgvVoucherMon.Columns.Add("NgayBatDau", "Bắt đầu");
            _dgvVoucherMon.Columns.Add("NgayKetThuc", "Kết thúc");
            _dgvVoucherMon.Columns.Add("TrangThai", "Trạng thái");

            _dgvVoucherMon.Columns["MaVoucher"].Width = 140;
            _dgvVoucherMon.Columns["TenMon"].Width = 200;
            _dgvVoucherMon.Columns["HinhThuc"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvVoucherMon.Columns["HinhThuc"].FillWeight = 280;
            _dgvVoucherMon.Columns["HinhThuc"].MinimumWidth = 200;
            _dgvVoucherMon.Columns["GiamToiDa"].Width = 125;
            _dgvVoucherMon.Columns["LuotDung"].Width = 125;
            _dgvVoucherMon.Columns["NgayBatDau"].Width = 105;
            _dgvVoucherMon.Columns["NgayKetThuc"].Width = 105;
            _dgvVoucherMon.Columns["TrangThai"].Width = 125;

            AttachVoucherGridEvents(_dgvVoucherMon);
            PageKit.FitColumns(_dgvVoucherMon);
            tab.Controls.Add(_dgvVoucherMon);
            _dgvVoucherMon.BringToFront();
        }

        private void AttachVoucherGridEvents(DataGridView grid)
        {
            grid.CellFormatting += KhuyenMaiUi.FormatGridCell;
            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && !IsProgramEnded)
                    EditSelectedVoucher(grid);
            };
            grid.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !IsProgramEnded)
                {
                    e.Handled = true;
                    EditSelectedVoucher(grid);
                }
                else if (e.KeyCode == Keys.Delete)
                {
                    e.Handled = true;
                    await DeleteSelectedVoucherAsync(grid);
                }
            };
        }

        private static string FormatLuotDung(VoucherDto v) => KhuyenMaiUi.FormatLuotDung(v);

        /// <summary>Chọn tab theo phạm vi của mã cần focus rồi chọn & cuộn tới dòng của mã đó (chỉ 1 lần).</summary>
        private void FocusVoucherOnce()
        {
            if (string.IsNullOrEmpty(_focusMaKmvoucher)) return;
            string ma = _focusMaKmvoucher;
            _focusMaKmvoucher = null;

            var v = _voucherList.FirstOrDefault(x => string.Equals(x.MaKmvoucher, ma, StringComparison.OrdinalIgnoreCase));
            if (v == null) return;

            SelectTabByScope(v.PhamViApDung);
            var grid = v.PhamViApDung == "THEO_LOAI" ? _dgvVoucherLoai : v.PhamViApDung == "THEO_MON" ? _dgvVoucherMon : _dgvVoucherDon;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (!(row.Tag is VoucherDto rv) || !string.Equals(rv.MaKmvoucher, ma, StringComparison.OrdinalIgnoreCase)) continue;
                grid.ClearSelection();
                row.Selected = true;
                try
                {
                    grid.CurrentCell = row.Cells[0];
                    grid.FirstDisplayedScrollingRowIndex = row.Index;
                }
                catch (InvalidOperationException) { /* lưới chưa hiển thị: vẫn giữ dòng được chọn */ }
                grid.Focus();
                break;
            }
        }

        private VoucherDto GetSelectedVoucher(DataGridView targetGrid)
        {
            if (targetGrid == null || targetGrid.SelectedRows.Count == 0) return null;
            return targetGrid.SelectedRows[0].Tag as VoucherDto
                   ?? _voucherList.FirstOrDefault(x => x.MaVoucher == targetGrid.SelectedRows[0].Cells["MaVoucher"].Value?.ToString());
        }

        // ================= DATA LOADING & RENDER 3 TAB =================
        private async void LoadVouchersAsync()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var allVouchers = await _service.GetVoucherListAsync();
                if (IsDisposed || Disposing) return;

                _voucherList = allVouchers
                    .Where(v => string.Equals(v.MaChuongTrinh, _chuongTrinh.MaChuongTrinh, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                RenderVoucherDonGrid();
                RenderVoucherLoaiGrid();
                RenderVoucherMonGrid();

                int countDon = _voucherList.Count(x => x.PhamViApDung == "TOAN_DON");
                int countLoai = _voucherList.Count(x => x.PhamViApDung == "THEO_LOAI");
                int countMon = _voucherList.Count(x => x.PhamViApDung == "THEO_MON");

                _tabDon.Text = $"Voucher theo đơn hàng ({countDon})";
                _tabLoai.Text = $"Voucher theo loại món ({countLoai})";
                _tabMon.Text = $"Voucher theo món ăn ({countMon})";

                _lblStatTong.Text = _voucherList.Count(x => x.TrangThai == "Đang áp dụng") + " / " + _voucherList.Count;
                _lblStatVoucherDon.Text = _voucherList.Count(x => x.PhamViApDung == "TOAN_DON" && x.TrangThai == "Đang áp dụng") + " / " + countDon;
                _lblStatVoucherLoai.Text = _voucherList.Count(x => x.PhamViApDung == "THEO_LOAI" && x.TrangThai == "Đang áp dụng") + " / " + countLoai;
                _lblStatVoucherMon.Text = _voucherList.Count(x => x.PhamViApDung == "THEO_MON" && x.TrangThai == "Đang áp dụng") + " / " + countMon;

                FocusVoucherOnce();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, "Lỗi khi tải danh sách voucher của chương trình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !Disposing) Cursor = Cursors.Default;
            }
        }

        private void RenderVoucherDonGrid()
        {
            if (_dgvVoucherDon == null) return;
            string keyword = _txtSearchDon?.Text?.Trim() ?? "";
            string statusFilter = _cboStatusDon?.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            var filtered = _voucherList.Where(v => v.PhamViApDung == "TOAN_DON"
                && UiStyler.MatchesSearch(keyword, v.MaVoucher, v.HinhThuc)
                && (statusFilter == "Tất cả trạng thái" || v.TrangThai == statusFilter)
            ).ToList();

            _dgvVoucherDon.Rows.Clear();
            foreach (var v in filtered)
            {
                int idx = _dgvVoucherDon.Rows.Add(
                    v.MaVoucher,
                    v.HinhThuc,
                    v.GiaTriDonToiThieu ?? 0,
                    v.GiamToiDa ?? 0,
                    FormatLuotDung(v),
                    string.IsNullOrEmpty(v.NgayBatDau) ? "-" : v.NgayBatDau,
                    string.IsNullOrEmpty(v.NgayKetThuc) ? "Vô thời hạn" : v.NgayKetThuc,
                    v.TrangThai
                );
                _dgvVoucherDon.Rows[idx].Tag = v;
            }
        }

        private void RenderVoucherLoaiGrid()
        {
            if (_dgvVoucherLoai == null) return;
            string keyword = _txtSearchLoai?.Text?.Trim() ?? "";
            string statusFilter = _cboStatusLoai?.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            var filtered = _voucherList.Where(v => v.PhamViApDung == "THEO_LOAI"
                && UiStyler.MatchesSearch(keyword, v.MaVoucher, v.TenLoaiMon, v.MaLoaiMon, v.HinhThuc)
                && (statusFilter == "Tất cả trạng thái" || v.TrangThai == statusFilter)
            ).ToList();

            _dgvVoucherLoai.Rows.Clear();
            foreach (var v in filtered)
            {
                int idx = _dgvVoucherLoai.Rows.Add(
                    v.MaVoucher,
                    v.TenLoaiMon ?? v.MaLoaiMon,
                    v.HinhThuc,
                    v.GiaTriDonToiThieu ?? 0,
                    v.GiamToiDa ?? 0,
                    FormatLuotDung(v),
                    string.IsNullOrEmpty(v.NgayBatDau) ? "-" : v.NgayBatDau,
                    string.IsNullOrEmpty(v.NgayKetThuc) ? "Vô thời hạn" : v.NgayKetThuc,
                    v.TrangThai
                );
                _dgvVoucherLoai.Rows[idx].Tag = v;
            }
        }

        private void RenderVoucherMonGrid()
        {
            if (_dgvVoucherMon == null) return;
            string keyword = _txtSearchMon?.Text?.Trim() ?? "";
            string statusFilter = _cboStatusMon?.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            var filtered = _voucherList.Where(v => v.PhamViApDung == "THEO_MON"
                && UiStyler.MatchesSearch(keyword, v.MaVoucher, v.TenMon, v.MaMon, v.HinhThuc)
                && (statusFilter == "Tất cả trạng thái" || v.TrangThai == statusFilter)
            ).ToList();

            _dgvVoucherMon.Rows.Clear();
            foreach (var v in filtered)
            {
                int idx = _dgvVoucherMon.Rows.Add(
                    v.MaVoucher,
                    v.TenMon ?? v.MaMon,
                    v.HinhThuc,
                    v.GiamToiDa ?? 0,
                    FormatLuotDung(v),
                    string.IsNullOrEmpty(v.NgayBatDau) ? "-" : v.NgayBatDau,
                    string.IsNullOrEmpty(v.NgayKetThuc) ? "Vô thời hạn" : v.NgayKetThuc,
                    v.TrangThai
                );
                _dgvVoucherMon.Rows[idx].Tag = v;
            }
        }

        // ================= ACTIONS =================
        private string GetCurrentTabScope()
        {
            if (_tabMain == null) return "TOAN_DON";
            if (_tabMain.SelectedTab == _tabLoai) return "THEO_LOAI";
            if (_tabMain.SelectedTab == _tabMon) return "THEO_MON";
            return "TOAN_DON";
        }

        private void SelectTabByScope(string scope)
        {
            if (_tabMain == null) return;
            if (scope == "THEO_LOAI") _tabMain.SelectedTab = _tabLoai;
            else if (scope == "THEO_MON") _tabMain.SelectedTab = _tabMon;
            else _tabMain.SelectedTab = _tabDon;
        }

        private void OpenTaoVoucherDialog(string scope = "TOAN_DON")
        {
            if (IsProgramEnded)
            {
                MessageBox.Show(this, "Chương trình khuyến mãi này đã kết thúc nên không thể tạo thêm voucher.", "Chương trình đã kết thúc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new TaoVoucherDialog(_service, _chuongTrinh.MaChuongTrinh, scope, null, lockChuongTrinh: true))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    HasChanges = true;
                    if (!string.IsNullOrEmpty(dlg.SelectedScope))
                        SelectTabByScope(dlg.SelectedScope);
                    LoadVouchersAsync();
                }
            }
        }

        private void EditSelectedVoucher(DataGridView targetGrid)
        {
            if (IsProgramEnded)
            {
                MessageBox.Show(this, "Chương trình khuyến mãi này đã kết thúc nên không thể chỉnh sửa voucher.", "Chương trình đã kết thúc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = GetSelectedVoucher(targetGrid);
            if (item == null)
            {
                MessageBox.Show(this, "Vui lòng chọn Voucher cần chỉnh sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(item.MaVoucher) && item.MaVoucher.StartsWith("[DA_HUY]_", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Voucher này đã bị hủy nên không thể chỉnh sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new TaoVoucherDialog(_service, _chuongTrinh.MaChuongTrinh, item.PhamViApDung, item, lockChuongTrinh: true))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    HasChanges = true;
                    LoadVouchersAsync();
                }
            }
        }

        private async Task DeleteSelectedVoucherAsync(DataGridView targetGrid)
        {
            var item = GetSelectedVoucher(targetGrid);
            if (item == null)
            {
                MessageBox.Show(this, "Vui lòng chọn Voucher cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(this,
                $"Bạn có chắc chắn muốn xóa / hủy Voucher '{item.MaVoucher}' không?\n\n(Lưu ý: Nếu voucher đã từng được áp dụng trong đơn hàng, hệ thống sẽ ẨN voucher và kết thúc hiệu lực để bảo toàn dữ liệu hóa đơn)",
                "Xác nhận xóa / ẩn Voucher", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var (ok, msg) = await _service.DeleteVoucherAsync(item.MaKmvoucher);
            if (ok)
            {
                HasChanges = true;
                MessageBox.Show(this, msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadVouchersAsync();
            }
            else
            {
                MessageBox.Show(this, msg, "Không thể xử lý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
