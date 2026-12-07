using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.App.Controls;
using RestaurantCRM.App.Helpers;
using RestaurantCRM.App.Models;
using RestaurantCRM.App.Services;

namespace RestaurantCRM.App.Forms.KhuyenMai
{
    public class KhuyenMaiForm : Form
    {
        private readonly KhuyenMaiService _service;

        private List<ChuongTrinhDto> _chuongTrinhList = new List<ChuongTrinhDto>();
        private List<VoucherDto> _voucherList = new List<VoucherDto>();

        // UI Stats
        private Label _lblStatTongCT;
        private Label _lblStatDangApDung;
        private Label _lblStatChuaDienRa;
        private Label _lblStatTongVoucher;

        // Danh sách chương trình khuyến mãi (Main bên trái) & Sub bên phải
        private SplitContainer _splitMain;
        private KhuyenMaiSubPanel _subPanel;
        private bool _splitInitialized;
        private DataGridView _dgvChuongTrinh;
        private TextBox _txtSearchCT;
        private ComboBox _cboStatusCT;
        private Label _lblCount;

        // Tab
        private TabControl _tabMain;
        private TabPage _tabChuongTrinh;
        private TabPage _tabVoucher;
        private TabPage _tabLichSu;
        private Label _lblSub;

        // Tất cả mã khuyến mãi (mọi chương trình)
        private DataGridView _dgvVoucher;
        private TextBox _txtVcSearch;
        private SearchScopes<VoucherDto> _vcScopes;
        private ComboBox _cboVcChuongTrinh;
        private ComboBox _cboVcPhamVi;
        private ComboBox _cboVcTrangThai;
        private Label _lblVcCount;
        private bool _voucherDirty;
        private const int LsScopeMaKm = 3; // vị trí "Mã khuyến mãi" trong _lsScopes
        private static readonly Font FontLsBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private static readonly Font FontLsStrike = new Font("Segoe UI", 9.5F, FontStyle.Italic | FontStyle.Strikeout);

        // Lịch sử sử dụng khuyến mãi
        private LichSuKhuyenMaiDto _lichSu;
        private bool _lichSuLoaded;
        private bool _lichSuLoading;
        private DataGridView _dgvLichSu;
        private ComboBox _cboLsChuongTrinh;
        private ComboBox _cboLsPhamVi;
        private ComboBox _cboLsThoiGian;
        private ComboBox _cboLsTtChuongTrinh;
        private ComboBox _cboLsTtMa;
        private SearchScopes<LuotDungKhuyenMaiDto> _lsScopes;
        private TextBox _txtLsSearch;
        private const int ThoiGianTatCa = 0;
        private const int ThoiGianMacDinh = 4; // "30 ngày qua"
        private Label _lblLsTomTat;
        private Label _lblLsCount;

        private const string SubChuongTrinh = "Trái: Danh sách chương trình khuyến mãi • Phải: Quản lý trực tiếp 3 loại khuyến mãi (Toàn đơn, Loại món, Món ăn).";
        private const string SubVoucher = "Tra cứu mọi mã khuyến mãi của tất cả chương trình. Nhấp đúp vào mã để nhảy về chương trình và mã đó ở tab Main–Sub.";
        private const string SubLichSu ="Lịch sử sử dụng khuyến mãi: hóa đơn nào, khách nào, lúc nào và được giảm bao nhiêu. Nhấp đúp để xem hóa đơn.";

        private sealed class CtFilterItem
        {
            public string Ma;
            public string Ten;
            public override string ToString() => Ma == null ? "Tất cả chương trình" : $"[{Ma}] {Ten}";
        }

        private sealed class PhamViItem
        {
            public string Ma;
            public string Ten;
            public override string ToString() => Ten;
        }

        public KhuyenMaiForm()
        {
            _service = new KhuyenMaiService();

            Text = "Quản lý Khuyến Mãi & Voucher";
            Size = new Size(1220, 750);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ThemeManager.Bg;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            InitFormLayout();
            Load += (s, e) => LoadAllDataAsync();
        }

        private void InitFormLayout()
        {
            SuspendLayout();
            Padding = new Padding(14, 6, 14, 10);

            // ── 1. Header (Tiêu đề + Thao tác nhanh) ─────────────────────
            var header = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = ThemeManager.Bg };
            var lblTitle = new Label
            {
                Text = "Quản lý khuyến mãi",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = ThemeManager.Ink,
                Location = new Point(10, 8),
                AutoSize = true,
                UseMnemonic = false
            };
            var lblSub = new Label
            {
                Text = SubChuongTrinh,
                Font = new Font("Segoe UI", 9F),
                ForeColor = ThemeManager.Muted,
                Location = new Point(12, 44),
                AutoSize = false,
                Height = 20,
                AutoEllipsis = true,
                UseMnemonic = false
            };
            _lblSub = lblSub;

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

            var btnTaoCT = new Button { Text = "+ Thêm chương trình" };
            ButtonSkin.SetKind(btnTaoCT, ButtonSkin.Kind.Primary);
            PageKit.FitButton(btnTaoCT);
            btnTaoCT.Margin = new Padding(8, 0, 0, 0);
            btnTaoCT.Click += (s, e) => OpenTaoChuongTrinhDialog();

            var btnRefresh = new Button { Text = "Làm mới dữ liệu" };
            ButtonSkin.SetKind(btnRefresh, ButtonSkin.Kind.Secondary);
            PageKit.FitButton(btnRefresh);
            btnRefresh.Margin = new Padding(8, 0, 0, 0);
            btnRefresh.Click += (s, e) =>
            {
                LoadAllDataAsync();
                if (_lichSuLoaded) LoadLichSuAsync();
            };

            // Xuất / In bảng của tab đang mở (Chương trình hoặc Lịch sử sử dụng)
            var btnExport = ExportActions.CreateButton(() => _tabMain.SelectedTab == _tabLichSu
                ? GridTable.FromGrid(_dgvLichSu, "Lịch sử sử dụng khuyến mãi")
                : _tabMain.SelectedTab == _tabVoucher
                    ? GridTable.FromGrid(_dgvVoucher, "Danh sách mã khuyến mãi")
                    : GridTable.FromGrid(_dgvChuongTrinh, "Danh sách chương trình khuyến mãi"));
            ButtonSkin.SetKind(btnExport, ButtonSkin.Kind.Secondary);
            PageKit.FitButton(btnExport);
            btnExport.Margin = new Padding(8, 0, 0, 0);

            actions.Controls.Add(btnTaoCT);
            actions.Controls.Add(btnRefresh);
            actions.Controls.Add(btnExport);
            header.Controls.Add(actions);
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);

            Action placeTitle = () =>
            {
                bool embedded = !TopLevel;
                lblTitle.Visible = !embedded;
                lblSub.Location = new Point(12, embedded ? 16 : 44);
                header.Height = embedded ? 54 : 76;
                actions.Padding = new Padding(0, embedded ? 4 : 14, 8, 0);
                lblSub.Width = Math.Max(120, actions.Left - lblSub.Left - 16);
            };
            placeTitle();
            ParentChanged += (s, e) => placeTitle();
            header.Resize += (s, e) => lblSub.Width = Math.Max(120, actions.Left - lblSub.Left - 16);
            actions.SizeChanged += (s, e) => lblSub.Width = Math.Max(120, actions.Left - lblSub.Left - 16);

            // ── 2. Thẻ KPI Thống kê ──────────────────────────────────────
            // Gọn 1 dòng chip (giống Đơn hàng)
            _lblStatTongCT = new Label { Text = "0" };
            _lblStatDangApDung = new Label { Text = "0" };
            _lblStatChuaDienRa = new Label { Text = "0" };
            _lblStatTongVoucher = new Label { Text = "0" };

            var kpis = KpiStrip.Create(
                new KpiChip(_lblStatTongCT, "Tổng chương trình", ThemeManager.Primary),
                new KpiChip(_lblStatDangApDung, "Đang áp dụng", ThemeManager.Green),
                new KpiChip(_lblStatChuaDienRa, "Chưa diễn ra", ThemeManager.Amber),
                new KpiChip(_lblStatTongVoucher, "Tổng số voucher", ThemeManager.Violet));

            // ── 3. Khung Card chứa 2 tab: Chương trình | Lịch sử sử dụng ─
            var card = PageKit.NewCard();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(16, 10, 16, 12);

            _tabMain = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular)
            };
            _tabChuongTrinh = new TabPage("Chương trình khuyến mãi") { BackColor = Color.White, Padding = new Padding(4, 2, 4, 4) };
            _tabVoucher = new TabPage("Tất cả mã khuyến mãi") { BackColor = Color.White, Padding = new Padding(4, 2, 4, 4) };
            _tabLichSu = new TabPage("Lịch sử sử dụng") { BackColor = Color.White, Padding = new Padding(4, 2, 4, 4) };
            _tabMain.TabPages.Add(_tabChuongTrinh);
            _tabMain.TabPages.Add(_tabVoucher);
            _tabMain.TabPages.Add(_tabLichSu);
            _tabMain.SelectedIndexChanged += (s, e) =>
            {
                bool lichSu = _tabMain.SelectedTab == _tabLichSu;
                bool voucher = _tabMain.SelectedTab == _tabVoucher;
                _lblSub.Text = lichSu ? SubLichSu : voucher ? SubVoucher : SubChuongTrinh;
                if (voucher && _voucherDirty)
                {
                    _voucherDirty = false;
                    RenderVoucherGrid();
                }
                if (lichSu && !_lichSuLoaded) LoadLichSuAsync();
            };

            var btnLichSuCT = KhuyenMaiUi.CreateToolButton("Lịch sử", ButtonSkin.Kind.Soft);
            btnLichSuCT.Click += (s, e) => OpenLichSuForSelected();

            var btnEdit = KhuyenMaiUi.CreateToolButton("Sửa", ButtonSkin.Kind.Secondary);
            btnEdit.Click += (s, e) => EditSelectedChuongTrinh();

            var btnDelete = KhuyenMaiUi.CreateToolButton("Xóa / Dừng", ButtonSkin.Kind.Danger);
            btnDelete.Click += async (s, e) => await DeleteSelectedChuongTrinhAsync();

            _txtSearchCT = new TextBox();
            _cboStatusCT = new ComboBox();
            _txtSearchCT.TextChanged += (s, e) => Debounce.Run(_txtSearchCT, () => RenderChuongTrinhGrid());
            _cboStatusCT.SelectedIndexChanged += (s, e) => RenderChuongTrinhGrid();

            var toolbar = BuildMainCompactToolbar(btnEdit, btnDelete, btnLichSuCT, _txtSearchCT, _cboStatusCT);

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 30, BackColor = Color.White };
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };
            _lblCount = new Label
            {
                Text = "Hiển thị 0 chương trình",
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 175,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = ThemeManager.Muted,
                Padding = new Padding(2, 2, 0, 0)
            };
            var lblHint = new Label
            {
                Text = "Nhấp đúp để sửa chương trình",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = ThemeManager.Muted,
                Padding = new Padding(4, 2, 2, 0)
            };
            footer.Controls.Add(lblHint);
            footer.Controls.Add(_lblCount);

            _dgvChuongTrinh = KhuyenMaiUi.CreateStyledGrid();
            _dgvChuongTrinh.Columns.Add("MaChuongTrinh", "Mã CT");
            _dgvChuongTrinh.Columns.Add("TenChuongTrinh", "Tên chương trình");
            _dgvChuongTrinh.Columns.Add("TrangThai", "Trạng thái");
            _dgvChuongTrinh.Columns.Add("SoLuongVoucher", "SL");

            _dgvChuongTrinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvChuongTrinh.Columns["MaChuongTrinh"].FillWeight = 22;
            _dgvChuongTrinh.Columns["MaChuongTrinh"].MinimumWidth = 76;
            _dgvChuongTrinh.Columns["TenChuongTrinh"].FillWeight = 44;
            _dgvChuongTrinh.Columns["TenChuongTrinh"].MinimumWidth = 120;
            _dgvChuongTrinh.Columns["TrangThai"].FillWeight = 22;
            _dgvChuongTrinh.Columns["TrangThai"].MinimumWidth = 92;
            _dgvChuongTrinh.Columns["SoLuongVoucher"].FillWeight = 12;
            _dgvChuongTrinh.Columns["SoLuongVoucher"].MinimumWidth = 42;
            _dgvChuongTrinh.Columns["SoLuongVoucher"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            _dgvChuongTrinh.Columns["SoLuongVoucher"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            _dgvChuongTrinh.CellFormatting += KhuyenMaiUi.FormatGridCell;
            _dgvChuongTrinh.SelectionChanged += (s, e) => SyncSubPanel();
            _dgvChuongTrinh.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) EditSelectedChuongTrinh();
            };
            _dgvChuongTrinh.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    EditSelectedChuongTrinh();
                }
                else if (e.KeyCode == Keys.Delete)
                {
                    e.Handled = true;
                    await DeleteSelectedChuongTrinhAsync();
                }
            };

            // ── Bố cục chia đôi Main (trái ~42%) – Sub (phải ~58%) ──────
            _splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterWidth = 8,
                BackColor = ThemeManager.Bg,
                FixedPanel = FixedPanel.None
            };
            _splitMain.Panel1.BackColor = Color.White;
            _splitMain.Panel1.Padding = new Padding(0, 0, 2, 0);
            _splitMain.Panel2.BackColor = Color.White;
            _splitMain.Panel1.Controls.Add(_dgvChuongTrinh);
            _splitMain.Panel1.Controls.Add(footer);
            _splitMain.Panel1.Controls.Add(toolbar);
            _dgvChuongTrinh.BringToFront();

            _subPanel = new KhuyenMaiSubPanel(_service) { Dock = DockStyle.Fill };
            _subPanel.DataChanged += maCT => LoadAllDataAsync(maCT);
            _subPanel.ExpandRequested += ct => OpenChuongTrinhVoucherModal(ct);
            _splitMain.Panel2.Controls.Add(_subPanel);

            _splitMain.SizeChanged += (s, e) => EnsureSplitRatio();
            _splitMain.SplitterMoved += (s, e) =>
            {
                if (_splitMain.Width > 0) _splitInitialized = true;
            };

            _tabChuongTrinh.Controls.Add(_splitMain);

            InitTabVoucher(_tabVoucher);
            InitTabLichSu(_tabLichSu);

            card.Controls.Add(_tabMain);
            Controls.Add(card);
            Controls.Add(kpis);
            Controls.Add(header);
            card.BringToFront();
            ResumeLayout(true);
        }

        // ================= DATA LOADING & RENDER =================
        private async void LoadAllDataAsync(string selectMaCT = null)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                if (selectMaCT == null) selectMaCT = GetSelectedChuongTrinh()?.MaChuongTrinh;

                var ctTask = _service.GetChuongTrinhListAsync();
                var vcTask = _service.GetVoucherListAsync();
                await Task.WhenAll(ctTask, vcTask);
                if (IsDisposed || Disposing) return;

                _chuongTrinhList = ctTask.Result;
                _voucherList = vcTask.Result;

                RenderChuongTrinhGrid(selectMaCT);
                PopulateLsChuongTrinh();
                PopulateVcChuongTrinh();
                if (_tabMain.SelectedTab == _tabVoucher)
                {
                    _voucherDirty = false;
                    RenderVoucherGrid();
                }
                else
                {
                    _voucherDirty = true;
                }

                _lblStatTongCT.Text = _chuongTrinhList.Count.ToString("N0");
                _lblStatDangApDung.Text = _chuongTrinhList.Count(x => x.TrangThai == "Đang áp dụng").ToString("N0");
                _lblStatChuaDienRa.Text = _chuongTrinhList.Count(x => x.TrangThai == "Chưa diễn ra").ToString("N0");
                _lblStatTongVoucher.Text = _chuongTrinhList.Sum(x => x.SoLuongVoucher).ToString("N0");
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, "Lỗi khi tải dữ liệu khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !Disposing) Cursor = Cursors.Default;
            }
        }

        private void RenderChuongTrinhGrid(string selectMaCT = null)
        {
            if (_dgvChuongTrinh == null) return;
            string keyword = _txtSearchCT?.Text?.Trim() ?? "";
            string statusFilter = _cboStatusCT?.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            // Gõ mã voucher cũng ra chương trình chứa mã đó
            var ctCoMaKhop = keyword.Length == 0
                ? null
                : new HashSet<string>(
                    _voucherList.Where(v => UiStyler.MatchesSearch(keyword, v.MaVoucher)).Select(v => v.MaChuongTrinh ?? ""),
                    StringComparer.OrdinalIgnoreCase);

            var filtered = _chuongTrinhList.Where(ct =>
            {
                if (!UiStyler.MatchesSearch(keyword, ct.MaChuongTrinh, ct.TenChuongTrinh)
                    && (ctCoMaKhop == null || !ctCoMaKhop.Contains(ct.MaChuongTrinh ?? "")))
                    return false;
                if (statusFilter != "Tất cả trạng thái" && ct.TrangThai != statusFilter) return false;
                return true;
            }).ToList();

            int restoreIdx = -1;
            UiStyler.WithRedrawSuspended(_dgvChuongTrinh, () =>
            {
                _dgvChuongTrinh.Rows.Clear();
                foreach (var ct in filtered)
                {
                    int idx = _dgvChuongTrinh.Rows.Add(
                        ct.MaChuongTrinh,
                        ct.TenChuongTrinh,
                        ct.TrangThai,
                        ct.SoLuongVoucher
                    );
                    _dgvChuongTrinh.Rows[idx].Tag = ct;
                    if (!string.IsNullOrEmpty(selectMaCT) && string.Equals(ct.MaChuongTrinh, selectMaCT, StringComparison.OrdinalIgnoreCase))
                    {
                        restoreIdx = idx;
                    }
                }

                if (_dgvChuongTrinh.Rows.Count > 0)
                {
                    int targetIdx = (restoreIdx >= 0 && restoreIdx < _dgvChuongTrinh.Rows.Count) ? restoreIdx : 0;
                    _dgvChuongTrinh.ClearSelection();
                    _dgvChuongTrinh.Rows[targetIdx].Selected = true;
                    _dgvChuongTrinh.CurrentCell = _dgvChuongTrinh.Rows[targetIdx].Cells[0];
                }
            });

            if (_lblCount != null)
            {
                _lblCount.Text = filtered.Count == _chuongTrinhList.Count
                    ? $"Hiển thị {filtered.Count} chương trình"
                    : $"Hiển thị {filtered.Count} / {_chuongTrinhList.Count} chương trình";
            }

            SyncSubPanel();
        }

        private void EnsureSplitRatio()
        {
            if (_splitMain == null || _splitMain.IsDisposed || _splitMain.Width < 500 || _splitInitialized) return;
            try
            {
                int w = _splitMain.Width;
                int min1 = Math.Min(320, w / 3);
                int min2 = Math.Min(420, w / 2);
                if (w > min1 + min2 + _splitMain.SplitterWidth)
                {
                    _splitMain.Panel1MinSize = min1;
                    _splitMain.Panel2MinSize = min2;
                    int target = (int)Math.Round(w * 0.42);
                    target = Math.Max(min1, Math.Min(w - min2 - _splitMain.SplitterWidth, target));
                    _splitMain.SplitterDistance = target;
                    _splitInitialized = true;
                }
            }
            catch { /* bỏ qua khi form chưa hoàn tất đo kích thước */ }
        }

        private Panel BuildMainCompactToolbar(Button btnEdit, Button btnDelete, Button btnHistory, TextBox txtSearch, ComboBox cboStatus)
        {
            var host = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = Color.White };
            host.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, 0, host.Height - 1, host.Width, host.Height - 1);
            };

            // Hàng 1: nút thao tác chương trình
            var rowButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(0, 4, 0, 2)
            };
            rowButtons.Controls.Add(btnEdit);
            rowButtons.Controls.Add(btnDelete);
            rowButtons.Controls.Add(btnHistory);

            // Hàng 2: ô tìm kiếm + lọc trạng thái vừa khít chiều rộng 42%
            var rowSearch = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(0, 2, 0, 6)
            };

            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.Clear();
            cboStatus.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang áp dụng", "Chưa diễn ra", "Đã kết thúc" });
            cboStatus.SelectedIndex = 0;
            cboStatus.Visible = false;
            host.Controls.Add(cboStatus);

            var chipStatus = new ComboChip(cboStatus, "Trạng thái")
            {
                Dock = DockStyle.Right,
                Margin = new Padding(6, 0, 0, 0)
            };
            var pillSearch = new PillSearch(txtSearch, "Tìm mã, tên CT hoặc mã voucher...")
            {
                Dock = DockStyle.Fill
            };
            var searchWrap = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(0, 0, 6, 0)
            };
            searchWrap.Controls.Add(pillSearch);

            rowSearch.Controls.Add(searchWrap);
            rowSearch.Controls.Add(chipStatus);
            searchWrap.BringToFront();

            host.Controls.Add(rowSearch);
            host.Controls.Add(rowButtons);
            rowSearch.BringToFront();
            return host;
        }

        private void SyncSubPanel(string focusMaKmvoucher = null)
        {
            if (_subPanel == null) return;
            var ct = GetSelectedChuongTrinh();
            if (ct == null)
            {
                _subPanel.ClearSelection(_chuongTrinhList.Count == 0
                    ? "Chưa có chương trình khuyến mãi nào.\nHãy bấm \"+ Thêm chương trình\" ở góc trên để tạo mới."
                    : "Không có chương trình nào khớp bộ lọc hiện tại.");
                return;
            }

            var vouchersOfCt = _voucherList
                .Where(v => string.Equals(v.MaChuongTrinh, ct.MaChuongTrinh, StringComparison.OrdinalIgnoreCase))
                .ToList();
            _subPanel.SetProgram(ct, vouchersOfCt, focusMaKmvoucher);
        }

        private ChuongTrinhDto GetSelectedChuongTrinh()
        {
            if (_dgvChuongTrinh == null || _dgvChuongTrinh.SelectedRows.Count == 0) return null;
            var row = _dgvChuongTrinh.SelectedRows[0];
            var dto = row.Tag as ChuongTrinhDto;
            if (dto != null) return dto;

            string maCT = row.Cells["MaChuongTrinh"].Value?.ToString();
            return _chuongTrinhList.FirstOrDefault(x => x.MaChuongTrinh == maCT);
        }

        // ================= TAB: TẤT CẢ MÃ KHUYẾN MÃI =================
        private bool _suppressVcEvents;

        private void InitTabVoucher(TabPage tab)
        {
            // Dữ liệu đã tải đủ ở LoadAllDataAsync → mọi bộ lọc/ô tìm chỉ lọc phía client.
            _cboVcChuongTrinh = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboVcChuongTrinh.Items.Add(new CtFilterItem());
            _cboVcChuongTrinh.SelectedIndex = 0;

            _cboVcPhamVi = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboVcPhamVi.Items.AddRange(new object[]
            {
                new PhamViItem { Ma = null, Ten = "Tất cả phạm vi" },
                new PhamViItem { Ma = "TOAN_DON", Ten = "Toàn đơn" },
                new PhamViItem { Ma = "THEO_LOAI", Ten = "Theo loại món" },
                new PhamViItem { Ma = "THEO_MON", Ten = "Theo món ăn" }
            });
            _cboVcPhamVi.SelectedIndex = 0;

            _cboVcTrangThai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboVcTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang áp dụng", "Chưa diễn ra", "Đã kết thúc" });
            _cboVcTrangThai.SelectedIndex = 0;

            EventHandler rerender = (s, e) => { if (!_suppressVcEvents) RenderVoucherGrid(); };
            _cboVcChuongTrinh.SelectedIndexChanged += rerender;
            _cboVcPhamVi.SelectedIndexChanged += rerender;
            _cboVcTrangThai.SelectedIndexChanged += rerender;

            _vcScopes = new SearchScopes<VoucherDto>("TatCaMaKhuyenMai")
                .AddAll("Tìm mã KM, chương trình, món, loại món...", x => new[] { TenPhamVi(x.PhamViApDung), x.TrangThai })
                .Add("Mã khuyến mãi", "Mã KM", "Tìm theo mã khuyến mãi / voucher...", x => new[] { x.MaVoucher, x.MaKmvoucher })
                .Add("Chương trình (tên, mã)", "CT", "Tìm tên hoặc mã chương trình...", x => new[] { x.TenChuongTrinh, x.MaChuongTrinh })
                .Add("Áp dụng cho (món, loại món)", "Áp dụng", "Tìm theo món hoặc loại món...", x => new[] { x.TenMon, x.MaMon, x.TenLoaiMon, x.MaLoaiMon })
                .Add("Mức giảm", "Mức giảm", "Tìm theo mức giảm...", x => new[] { x.HinhThuc });
            _vcScopes.Changed += (s, e) => RenderVoucherGrid();

            _txtVcSearch = new TextBox();
            _txtVcSearch.TextChanged += (s, e) => Debounce.Run(_txtVcSearch, () => RenderVoucherGrid());

            _lblVcCount = new Label { Text = "Hiển thị 0 mã" };

            var filterRow = PageKit.BuildFilterRow(new ListPageSpec
            {
                Search = _txtVcSearch,
                SearchScopes = _vcScopes,
                Filters = new[]
                {
                    new FilterSpec(_cboVcChuongTrinh, new Label { Text = "Chương trình" }),
                    new FilterSpec(_cboVcPhamVi, new Label { Text = "Phạm vi" }),
                    new FilterSpec(_cboVcTrangThai, new Label { Text = "Trạng thái" })
                },
                CountLabel = _lblVcCount
            });

            // ── Footer: nút thao tác (trái) + gợi ý (phải) ──
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 46, BackColor = Color.White };
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };
            var footerActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(0, 8, 0, 0)
            };
            var btnMo = KhuyenMaiUi.CreateToolButton("Mở trong chương trình", ButtonSkin.Kind.Soft);
            btnMo.Click += (s, e) => OpenSelectedVoucherInChuongTrinh();
            var btnLs = KhuyenMaiUi.CreateToolButton("Lịch sử sử dụng mã", ButtonSkin.Kind.Secondary);
            btnLs.Click += (s, e) => OpenLichSuForSelectedVoucher();
            footerActions.Controls.Add(btnMo);
            footerActions.Controls.Add(btnLs);

            var lblHint = new Label
            {
                Text = "Nhấp đúp vào mã để mở chương trình và chọn sẵn mã đó",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = ThemeManager.Muted,
                Padding = new Padding(8, 4, 2, 0)
            };
            footer.Controls.Add(lblHint);
            footer.Controls.Add(footerActions);

            // ── Lưới ──
            _dgvVoucher = KhuyenMaiUi.CreateStyledGrid();
            _dgvVoucher.Columns.Add("MaVoucher", "Mã KM");
            _dgvVoucher.Columns.Add("ChuongTrinh", "Chương trình");
            _dgvVoucher.Columns.Add("PhamVi", "Phạm vi");
            _dgvVoucher.Columns.Add("ApDungCho", "Áp dụng cho");
            _dgvVoucher.Columns.Add("HinhThuc", "Mức giảm");
            _dgvVoucher.Columns.Add("GiaTriDonToiThieu", "Đơn / giá tối thiểu");
            _dgvVoucher.Columns.Add("GiamToiDa", "Giảm tối đa");
            _dgvVoucher.Columns.Add("LuotDung", "Lượt áp dụng");
            _dgvVoucher.Columns.Add("NgayBatDau", "Bắt đầu");
            _dgvVoucher.Columns.Add("NgayKetThuc", "Kết thúc");
            _dgvVoucher.Columns.Add("TrangThai", "Trạng thái");

            _dgvVoucher.Columns["MaVoucher"].Width = 140;
            _dgvVoucher.Columns["ChuongTrinh"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvVoucher.Columns["ChuongTrinh"].FillWeight = 180;
            _dgvVoucher.Columns["ChuongTrinh"].MinimumWidth = 160;
            _dgvVoucher.Columns["PhamVi"].Width = 95;
            _dgvVoucher.Columns["ApDungCho"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvVoucher.Columns["ApDungCho"].FillWeight = 130;
            _dgvVoucher.Columns["ApDungCho"].MinimumWidth = 120;
            _dgvVoucher.Columns["HinhThuc"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvVoucher.Columns["HinhThuc"].FillWeight = 160;
            _dgvVoucher.Columns["HinhThuc"].MinimumWidth = 140;
            _dgvVoucher.Columns["GiaTriDonToiThieu"].Width = 130;
            _dgvVoucher.Columns["GiamToiDa"].Width = 120;
            _dgvVoucher.Columns["LuotDung"].Width = 120;
            _dgvVoucher.Columns["NgayBatDau"].Width = 100;
            _dgvVoucher.Columns["NgayKetThuc"].Width = 100;
            _dgvVoucher.Columns["TrangThai"].Width = 120;

            _dgvVoucher.CellFormatting += KhuyenMaiUi.FormatGridCell;
            _dgvVoucher.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) OpenSelectedVoucherInChuongTrinh();
            };
            _dgvVoucher.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    OpenSelectedVoucherInChuongTrinh();
                }
            };
            PageKit.FitColumns(_dgvVoucher);

            tab.Controls.Add(_dgvVoucher);
            tab.Controls.Add(footer);
            tab.Controls.Add(filterRow);
            _dgvVoucher.BringToFront();
        }

        /// <summary>Đổ lại danh sách chương trình vào bộ lọc của tab Tất cả mã, giữ nguyên lựa chọn hiện tại.</summary>
        private void PopulateVcChuongTrinh()
        {
            if (_cboVcChuongTrinh == null) return;
            string selectMa = (_cboVcChuongTrinh.SelectedItem as CtFilterItem)?.Ma;

            _suppressVcEvents = true;
            try
            {
                _cboVcChuongTrinh.BeginUpdate();
                _cboVcChuongTrinh.Items.Clear();
                _cboVcChuongTrinh.Items.Add(new CtFilterItem());
                int selIdx = 0;
                foreach (var ct in _chuongTrinhList.OrderByDescending(x => x.NgayBatDau).ThenBy(x => x.MaChuongTrinh))
                {
                    int idx = _cboVcChuongTrinh.Items.Add(new CtFilterItem { Ma = ct.MaChuongTrinh, Ten = ct.TenChuongTrinh });
                    if (selectMa != null && string.Equals(ct.MaChuongTrinh, selectMa, StringComparison.OrdinalIgnoreCase)) selIdx = idx;
                }
                _cboVcChuongTrinh.SelectedIndex = selIdx;
            }
            finally
            {
                _cboVcChuongTrinh.EndUpdate();
                _suppressVcEvents = false;
            }
        }

        private static string ApDungCho(VoucherDto v)
        {
            switch (v.PhamViApDung)
            {
                case "THEO_LOAI": return v.TenLoaiMon ?? v.MaLoaiMon ?? "—";
                case "THEO_MON": return v.TenMon ?? v.MaMon ?? "—";
                default: return "Toàn bộ đơn hàng";
            }
        }

        private void RenderVoucherGrid()
        {
            if (_dgvVoucher == null) return;
            string keyword = _txtVcSearch?.Text?.Trim() ?? "";
            string maCT = (_cboVcChuongTrinh?.SelectedItem as CtFilterItem)?.Ma;
            string phamVi = (_cboVcPhamVi?.SelectedItem as PhamViItem)?.Ma;
            string trangThai = _cboVcTrangThai != null && _cboVcTrangThai.SelectedIndex > 0 ? _cboVcTrangThai.SelectedItem as string : null;

            string selectedMa = (_dgvVoucher.SelectedRows.Count > 0 ? _dgvVoucher.SelectedRows[0].Tag as VoucherDto : null)?.MaKmvoucher;

            var filtered = _voucherList.Where(v =>
                (maCT == null || string.Equals(v.MaChuongTrinh, maCT, StringComparison.OrdinalIgnoreCase))
                && (phamVi == null || v.PhamViApDung == phamVi)
                && (trangThai == null || v.TrangThai == trangThai)
                && _vcScopes.Matches(keyword, v)
            ).ToList();

            int restoreIdx = -1;
            UiStyler.WithRedrawSuspended(_dgvVoucher, () =>
            {
                _dgvVoucher.Rows.Clear();
                foreach (var v in filtered)
                {
                    int idx = _dgvVoucher.Rows.Add(
                        v.MaVoucher,
                        string.IsNullOrEmpty(v.MaChuongTrinh) ? "-" : $"[{v.MaChuongTrinh}] {v.TenChuongTrinh}",
                        TenPhamVi(v.PhamViApDung),
                        ApDungCho(v),
                        v.HinhThuc,
                        v.PhamViApDung == "THEO_MON" ? (object)"—" : (v.GiaTriDonToiThieu ?? 0),
                        v.GiamToiDa ?? 0,
                        KhuyenMaiUi.FormatLuotDung(v),
                        string.IsNullOrEmpty(v.NgayBatDau) ? "-" : v.NgayBatDau,
                        string.IsNullOrEmpty(v.NgayKetThuc) ? "Vô thời hạn" : v.NgayKetThuc,
                        v.TrangThai
                    );
                    _dgvVoucher.Rows[idx].Tag = v;
                    if (selectedMa != null && v.MaKmvoucher == selectedMa) restoreIdx = idx;
                }

                if (restoreIdx >= 0)
                {
                    _dgvVoucher.ClearSelection();
                    _dgvVoucher.Rows[restoreIdx].Selected = true;
                    _dgvVoucher.CurrentCell = _dgvVoucher.Rows[restoreIdx].Cells[0];
                }
            });

            _lblVcCount.Text = filtered.Count == _voucherList.Count
                ? $"Hiển thị {filtered.Count:N0} mã"
                : $"Hiển thị {filtered.Count:N0} / {_voucherList.Count:N0} mã";
        }

        private VoucherDto GetSelectedVoucher()
        {
            if (_dgvVoucher == null || _dgvVoucher.SelectedRows.Count == 0) return null;
            return _dgvVoucher.SelectedRows[0].Tag as VoucherDto;
        }

        /// <summary>Chuyển về tab Main–Sub, chọn đúng chương trình bên trái và focus đúng tab + dòng mã bên phải.</summary>
        private void OpenSelectedVoucherInChuongTrinh()
        {
            var v = GetSelectedVoucher();
            if (v == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một mã khuyến mãi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ct = _chuongTrinhList.FirstOrDefault(x => string.Equals(x.MaChuongTrinh, v.MaChuongTrinh, StringComparison.OrdinalIgnoreCase));
            if (ct == null)
            {
                MessageBox.Show(this, "Không tìm thấy chương trình chứa mã này. Hãy bấm \"Làm mới dữ liệu\" rồi thử lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Đảm bảo chương trình cần chọn không bị ẩn bởi bộ lọc bên trái
            if (!string.IsNullOrWhiteSpace(_txtSearchCT.Text)) _txtSearchCT.Text = "";
            if (_cboStatusCT.SelectedIndex != 0) _cboStatusCT.SelectedIndex = 0;

            _tabMain.SelectedTab = _tabChuongTrinh;
            RenderChuongTrinhGrid(ct.MaChuongTrinh);
            SyncSubPanel(v.MaKmvoucher);
        }

        /// <summary>Từ tab Tất cả mã: chuyển sang tab Lịch sử, lọc theo chương trình và mã đang chọn.</summary>
        private void OpenLichSuForSelectedVoucher()
        {
            var v = GetSelectedVoucher();
            if (v == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một mã khuyến mãi để xem lịch sử sử dụng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _lsScopes.SelectedIndex = LsScopeMaKm;
            _txtLsSearch.Text = string.IsNullOrEmpty(v.MaVoucher) ? v.MaKmvoucher : v.MaVoucher;
            ShowLichSuForChuongTrinh(v.MaChuongTrinh);
        }

        // ================= TAB: LỊCH SỬ SỬ DỤNG KHUYẾN MÃI =================
        private bool _suppressLsEvents;
        private bool _lichSuReloadPending;

        private void InitTabLichSu(TabPage tab)
        {
            // ── Bộ lọc: cùng kiểu hàng lọc chuẩn của các trang danh sách (PageKit.BuildFilterRow) ──
            // Chương trình / Phạm vi / Thời gian do server lọc (đổi là tải lại); ô tìm chỉ lọc dữ liệu đã tải.
            _cboLsChuongTrinh = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboLsChuongTrinh.Items.Add(new CtFilterItem());
            _cboLsChuongTrinh.SelectedIndex = 0;

            _cboLsPhamVi = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboLsPhamVi.Items.AddRange(new object[]
            {
                new PhamViItem { Ma = null, Ten = "Tất cả phạm vi" },
                new PhamViItem { Ma = "TOAN_DON", Ten = "Toàn đơn" },
                new PhamViItem { Ma = "THEO_LOAI", Ten = "Theo loại món" },
                new PhamViItem { Ma = "THEO_MON", Ten = "Theo món ăn" }
            });
            _cboLsPhamVi.SelectedIndex = 0;

            _cboLsThoiGian = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboLsThoiGian.Items.AddRange(new object[]
            {
                "Tất cả thời gian",
                "Hôm nay",
                "Hôm qua",
                "7 ngày qua",
                "30 ngày qua",
                "Tháng này",
                "Năm nay"
            });
            _cboLsThoiGian.SelectedIndex = ThoiGianMacDinh;

            // Trạng thái do server tính & lọc; App chỉ gửi giá trị được chọn (mục 0 = tất cả).
            _cboLsTtChuongTrinh = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboLsTtChuongTrinh.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang áp dụng", "Chưa diễn ra", "Đã kết thúc" });
            _cboLsTtChuongTrinh.SelectedIndex = 0;

            _cboLsTtMa = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cboLsTtMa.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang áp dụng", "Chưa diễn ra", "Đã kết thúc" });
            _cboLsTtMa.SelectedIndex = 0;

            EventHandler reload = (s, e) => { if (!_suppressLsEvents && _lichSuLoaded) LoadLichSuAsync(); };
            _cboLsChuongTrinh.SelectedIndexChanged += reload;
            _cboLsPhamVi.SelectedIndexChanged += reload;
            _cboLsThoiGian.SelectedIndexChanged += reload;
            _cboLsTtChuongTrinh.SelectedIndexChanged += reload;
            _cboLsTtMa.SelectedIndexChanged += reload;

            _lsScopes = new SearchScopes<LuotDungKhuyenMaiDto>("LichSuKhuyenMai")
                .AddAll("Tìm mã HĐ, chương trình, mã KM, khách, món...",
                    x => new[] { TenPhamVi(x.PhamViApDung), ThemeManager.CleanStatus(x.TrangThaiDon), x.TrangThaiMa })
                .Add("Mã hóa đơn", "Mã HĐ", "Tìm theo mã hóa đơn...", x => new[] { x.MaHoaDon })
                .Add("Chương trình (tên, mã)", "CT", "Tìm tên hoặc mã chương trình...", x => new[] { x.TenChuongTrinh, x.MaChuongTrinh })
                .Add("Mã khuyến mãi", "Mã KM", "Tìm theo mã khuyến mãi / voucher...", x => new[] { x.MaVoucher, x.MaKmvoucher })
                .Add("Khách hàng (tên, mã)", "Khách", "Tìm tên hoặc mã khách...", x => new[] { x.TenKhachHang, x.MaKhachHang })
                .Add("Món", "Món", "Tìm theo món...", x => new[] { x.TenMon })
                .Add("Nhân viên", "NV", "Tìm theo nhân viên...", x => new[] { x.TenNhanVien });
            _lsScopes.Changed += (s, e) => RenderLichSuGrid();

            _txtLsSearch = new TextBox();
            _txtLsSearch.TextChanged += (s, e) => Debounce.Run(_txtLsSearch, () => RenderLichSuGrid());

            _lblLsCount = new Label { Text = "Hiển thị 0 lượt dùng" };

            var filterRow = PageKit.BuildFilterRow(new ListPageSpec
            {
                Search = _txtLsSearch,
                SearchScopes = _lsScopes,
                Filters = new[]
                {
                    new FilterSpec(_cboLsChuongTrinh, new Label { Text = "Chương trình" }),
                    new FilterSpec(_cboLsPhamVi, new Label { Text = "Phạm vi" }),
                    new FilterSpec(_cboLsThoiGian, new Label { Text = "Thời gian" }),
                    new FilterSpec(_cboLsTtChuongTrinh, new Label { Text = "TT chương trình" }),
                    new FilterSpec(_cboLsTtMa, new Label { Text = "TT mã" })
                },
                CountLabel = _lblLsCount
            });

            // ── Footer: tóm tắt (trái) + gợi ý (phải) ──
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = Color.White };
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };
            _lblLsTomTat = new Label
            {
                Text = "Chưa tải dữ liệu.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = ThemeManager.Ink,
                Padding = new Padding(2, 4, 0, 0)
            };
            var lblHint = new Label
            {
                Text = "Đơn đã hủy tô xám, không tính vào tổng · Nhấp đúp để xem hóa đơn",
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = ThemeManager.Muted,
                Padding = new Padding(8, 10, 2, 0)
            };
            footer.Controls.Add(_lblLsTomTat);
            footer.Controls.Add(lblHint);

            // ── Lưới ──
            _dgvLichSu = KhuyenMaiUi.CreateStyledGrid();
            _dgvLichSu.Columns.Add("MaHoaDon", "Mã HĐ");
            _dgvLichSu.Columns.Add("ThoiGian", "Thời gian");
            _dgvLichSu.Columns.Add("KhachHang", "Khách hàng");
            _dgvLichSu.Columns.Add("NhanVien", "Nhân viên");
            _dgvLichSu.Columns.Add("ChuongTrinh", "Chương trình");
            _dgvLichSu.Columns.Add("Voucher", "Mã KM");
            _dgvLichSu.Columns.Add("TrangThaiMa", "TT mã");
            _dgvLichSu.Columns.Add("PhamVi", "Phạm vi");
            _dgvLichSu.Columns.Add("Mon", "Món (SL)");
            _dgvLichSu.Columns.Add("TienGiam", "Tiền giảm");
            _dgvLichSu.Columns.Add("TongThanhToan", "Tổng thanh toán");
            _dgvLichSu.Columns.Add("TrangThaiDon", "Trạng thái đơn");

            _dgvLichSu.Columns["MaHoaDon"].Width = 110;
            _dgvLichSu.Columns["ThoiGian"].Width = 130;
            _dgvLichSu.Columns["KhachHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvLichSu.Columns["KhachHang"].FillWeight = 140;
            _dgvLichSu.Columns["KhachHang"].MinimumWidth = 130;
            _dgvLichSu.Columns["NhanVien"].Width = 130;
            _dgvLichSu.Columns["ChuongTrinh"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvLichSu.Columns["ChuongTrinh"].FillWeight = 160;
            _dgvLichSu.Columns["ChuongTrinh"].MinimumWidth = 150;
            _dgvLichSu.Columns["Voucher"].Width = 140;
            _dgvLichSu.Columns["TrangThaiMa"].Width = 115;
            _dgvLichSu.Columns["PhamVi"].Width = 100;
            _dgvLichSu.Columns["Mon"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvLichSu.Columns["Mon"].FillWeight = 140;
            _dgvLichSu.Columns["Mon"].MinimumWidth = 120;
            _dgvLichSu.Columns["TienGiam"].Width = 110;
            _dgvLichSu.Columns["TongThanhToan"].Width = 125;
            _dgvLichSu.Columns["TrangThaiDon"].Width = 125;
            _dgvLichSu.Columns["TienGiam"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            _dgvLichSu.Columns["TongThanhToan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            _dgvLichSu.CellFormatting += FormatLichSuCell;
            _dgvLichSu.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) OpenHoaDonFromLichSu();
            };
            _dgvLichSu.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    OpenHoaDonFromLichSu();
                }
            };
            PageKit.FitColumns(_dgvLichSu);

            tab.Controls.Add(_dgvLichSu);
            tab.Controls.Add(footer);
            tab.Controls.Add(filterRow);
            _dgvLichSu.BringToFront();
        }

        /// <summary>Đổ lại danh sách chương trình vào bộ lọc của tab Lịch sử, giữ nguyên lựa chọn hiện tại.</summary>
        private void PopulateLsChuongTrinh(string selectMa = null)
        {
            if (_cboLsChuongTrinh == null) return;
            if (selectMa == null) selectMa = (_cboLsChuongTrinh.SelectedItem as CtFilterItem)?.Ma;

            _suppressLsEvents = true;
            try
            {
                _cboLsChuongTrinh.BeginUpdate();
                _cboLsChuongTrinh.Items.Clear();
                _cboLsChuongTrinh.Items.Add(new CtFilterItem());
                int selIdx = 0;
                foreach (var ct in _chuongTrinhList.OrderByDescending(x => x.NgayBatDau).ThenBy(x => x.MaChuongTrinh))
                {
                    int idx = _cboLsChuongTrinh.Items.Add(new CtFilterItem { Ma = ct.MaChuongTrinh, Ten = ct.TenChuongTrinh });
                    if (selectMa != null && string.Equals(ct.MaChuongTrinh, selectMa, StringComparison.OrdinalIgnoreCase)) selIdx = idx;
                }
                _cboLsChuongTrinh.SelectedIndex = selIdx;
            }
            finally
            {
                _cboLsChuongTrinh.EndUpdate();
                _suppressLsEvents = false;
            }
        }

        private async void LoadLichSuAsync()
        {
            if (_dgvLichSu == null) return;
            if (_lichSuLoading)
            {
                // Đang tải: ghi nhận để tải lại theo bộ lọc mới khi xong.
                _lichSuReloadPending = true;
                return;
            }

            DateTime? tu, den;
            KhoangThoiGian(_cboLsThoiGian.SelectedIndex, out tu, out den);

            string maCT = (_cboLsChuongTrinh.SelectedItem as CtFilterItem)?.Ma;
            string phamVi = (_cboLsPhamVi.SelectedItem as PhamViItem)?.Ma;
            string ttChuongTrinh = _cboLsTtChuongTrinh.SelectedIndex > 0 ? _cboLsTtChuongTrinh.SelectedItem as string : null;
            string ttMa = _cboLsTtMa.SelectedIndex > 0 ? _cboLsTtMa.SelectedItem as string : null;

            try
            {
                _lichSuLoading = true;
                Cursor = Cursors.WaitCursor;
                _lblLsTomTat.Text = "Đang tải lịch sử sử dụng...";

                var (data, error) = await _service.GetLichSuSuDungAsync(maCT, phamVi, tu, den, ttChuongTrinh, ttMa);
                if (IsDisposed || Disposing) return;

                if (data == null)
                {
                    _lblLsTomTat.Text = "Không tải được dữ liệu.";
                    MessageBox.Show(this, "Lỗi khi tải lịch sử sử dụng khuyến mãi: " + error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _lichSu = data;
                _lichSuLoaded = true;
                RenderLichSuGrid();
            }
            finally
            {
                _lichSuLoading = false;
                if (!IsDisposed && !Disposing)
                {
                    Cursor = Cursors.Default;
                    if (_lichSuReloadPending)
                    {
                        _lichSuReloadPending = false;
                        LoadLichSuAsync();
                    }
                }
            }
        }

        /// <summary>
        /// Đổi lựa chọn "Thời gian" trên giao diện thành khoảng ngày gửi lên API (chỉ là tham số lọc; server lọc dữ liệu).
        /// Thứ tự mục giống trang Hóa đơn: Tất cả / Hôm nay / Hôm qua / 7 ngày qua / 30 ngày qua / Tháng này / Năm nay.
        /// </summary>
        private static void KhoangThoiGian(int idx, out DateTime? tu, out DateTime? den)
        {
            DateTime today = DateTime.Today;
            tu = null;
            den = null;
            switch (idx)
            {
                case 1: tu = today; den = today; break;
                case 2: tu = today.AddDays(-1); den = today.AddDays(-1); break;
                case 3: tu = today.AddDays(-6); den = today; break;
                case 4: tu = today.AddDays(-29); den = today; break;
                case 5: tu = new DateTime(today.Year, today.Month, 1); den = today; break;
                case 6: tu = new DateTime(today.Year, 1, 1); den = today; break;
            }
        }

        private static string TenPhamVi(string ma)
        {
            switch (ma)
            {
                case "TOAN_DON": return "Toàn đơn";
                case "THEO_LOAI": return "Theo loại";
                case "THEO_MON": return "Theo món";
                default: return ma ?? "";
            }
        }

        private static string HienThiVoucher(LuotDungKhuyenMaiDto x)
        {
            return string.IsNullOrEmpty(x.MaVoucher) ? x.MaKmvoucher + " (tự áp dụng)" : x.MaVoucher;
        }

        private void RenderLichSuGrid()
        {
            if (_dgvLichSu == null || _lichSu == null) return;
            string keyword = _txtLsSearch?.Text?.Trim() ?? "";
            var all = _lichSu.DanhSach ?? new List<LuotDungKhuyenMaiDto>();

            var filtered = all.Where(x => _lsScopes.Matches(keyword, x)).ToList();

            UiStyler.WithRedrawSuspended(_dgvLichSu, () =>
            {
                _dgvLichSu.Rows.Clear();
                foreach (var x in filtered)
                {
                    string mon = string.IsNullOrEmpty(x.TenMon) ? "—" : (x.SoLuong.HasValue ? $"{x.TenMon} (x{x.SoLuong})" : x.TenMon);
                    int idx = _dgvLichSu.Rows.Add(
                        x.MaHoaDon,
                        x.ThoiGian.HasValue ? x.ThoiGian.Value.ToString("dd/MM/yyyy HH:mm") : "-",
                        string.IsNullOrEmpty(x.TenKhachHang) ? "Khách vãng lai" : x.TenKhachHang,
                        string.IsNullOrEmpty(x.TenNhanVien) ? "—" : x.TenNhanVien,
                        string.IsNullOrEmpty(x.MaChuongTrinh) ? "-" : $"[{x.MaChuongTrinh}] {x.TenChuongTrinh}",
                        HienThiVoucher(x),
                        x.TrangThaiMa ?? "-",
                        TenPhamVi(x.PhamViApDung),
                        mon,
                        x.TienGiam.ToString("N0") + " đ",
                        x.TongThanhToan.HasValue ? x.TongThanhToan.Value.ToString("N0") + " đ" : "-",
                        ThemeManager.CleanStatus(x.TrangThaiDon)
                    );
                    _dgvLichSu.Rows[idx].Tag = x;
                }
            });

            // Tóm tắt theo đúng các dòng đang hiển thị; dòng nào được tính do server đánh dấu (TinhVaoTong).
            var hopLe = filtered.Where(x => x.TinhVaoTong).ToList();
            int soHoaDon = hopLe.Select(x => x.MaHoaDon).Distinct().Count();
            int soKhach = hopLe.Where(x => !string.IsNullOrEmpty(x.MaKhachHang)).Select(x => x.MaKhachHang).Distinct().Count();
            double tongGiam = hopLe.Sum(x => x.TienGiam);
            int soKhongTinh = filtered.Count - hopLe.Count;

            _lblLsTomTat.Text = $"{hopLe.Count:N0} lượt dùng  •  {soHoaDon:N0} hóa đơn  •  {soKhach:N0} khách hàng  •  Tổng đã giảm: {tongGiam:N0} đ"
                + (soKhongTinh > 0 ? $"   ({soKhongTinh:N0} lượt không tính vào tổng – đơn đã hủy)" : "");

            _lblLsCount.Text = filtered.Count == all.Count
                ? $"Hiển thị {filtered.Count:N0} lượt dùng"
                : $"Hiển thị {filtered.Count:N0} / {all.Count:N0} lượt dùng";
        }

        private void FormatLichSuCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _dgvLichSu.Rows.Count) return;
            var x = _dgvLichSu.Rows[e.RowIndex].Tag as LuotDungKhuyenMaiDto;
            if (x == null) return;

            string col = _dgvLichSu.Columns[e.ColumnIndex].Name;
            if (!x.TinhVaoTong)
            {
                e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                e.CellStyle.BackColor = Color.FromArgb(248, 250, 252);
                e.CellStyle.SelectionForeColor = Color.FromArgb(148, 163, 184);
                if (col == "TrangThaiDon" || col == "TienGiam")
                    e.CellStyle.Font = FontLsStrike;
            }
            else if (col == "TienGiam")
            {
                e.CellStyle.ForeColor = ThemeManager.Green;
                e.CellStyle.Font = FontLsBold;
            }
            else if (col == "TrangThaiMa")
            {
                // Cùng màu cột trạng thái ở danh sách chương trình / voucher (KhuyenMaiUi.FormatGridCell)
                if (x.TrangThaiMa == "Đang áp dụng")
                {
                    e.CellStyle.ForeColor = ThemeManager.Green;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (x.TrangThaiMa == "Chưa diễn ra")
                {
                    e.CellStyle.ForeColor = ThemeManager.Amber;
                }
                else if (x.TrangThaiMa == "Đã kết thúc")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
                }
            }
        }

        private void OpenHoaDonFromLichSu()
        {
            if (_dgvLichSu.SelectedRows.Count == 0) return;
            var x = _dgvLichSu.SelectedRows[0].Tag as LuotDungKhuyenMaiDto;
            if (x == null || string.IsNullOrEmpty(x.MaHoaDon)) return;

            using (var dialog = new RestaurantCRM.App.Forms.HoaDon.HoaDonDialog(x.MaHoaDon))
            {
                dialog.ShowDialog(this);
            }
        }

        /// <summary>Từ tab Chương trình: chuyển sang tab Lịch sử, lọc sẵn chương trình đang chọn.</summary>
        private void OpenLichSuForSelected()
        {
            var item = GetSelectedChuongTrinh();
            if (item == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một chương trình khuyến mãi để xem lịch sử sử dụng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _txtLsSearch.Text = "";
            ShowLichSuForChuongTrinh(item.MaChuongTrinh);
        }

        /// <summary>Chuyển sang tab Lịch sử, lọc sẵn 1 chương trình, mọi thời gian.</summary>
        private void ShowLichSuForChuongTrinh(string maChuongTrinh)
        {
            PopulateLsChuongTrinh(maChuongTrinh);
            // Xem lịch sử của 1 chương trình: bỏ giới hạn thời gian để thấy toàn bộ lượt dùng (tải 1 lần ở dưới).
            _suppressLsEvents = true;
            try { _cboLsThoiGian.SelectedIndex = ThoiGianTatCa; }
            finally { _suppressLsEvents = false; }

            if (_tabMain.SelectedTab == _tabLichSu) LoadLichSuAsync();
            else
            {
                _tabMain.SelectedTab = _tabLichSu; // SelectedIndexChanged sẽ tải nếu chưa tải lần nào
                if (_lichSuLoaded) LoadLichSuAsync();
            }
        }

        // ================= ACTIONS =================
        private void OpenChuongTrinhVoucherModal(ChuongTrinhDto item)
        {
            if (item == null) return;
            using (var frm = new ChuongTrinhVoucherForm(_service, item))
            {
                frm.ShowDialog(this);
                if (frm.HasChanges)
                {
                    LoadAllDataAsync(item.MaChuongTrinh);
                }
            }
        }

        private void OpenTaoChuongTrinhDialog()
        {
            using (var dlg = new ChuongTrinhDialog(_service))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadAllDataAsync();
                }
            }
        }

        private void EditSelectedChuongTrinh()
        {
            var item = GetSelectedChuongTrinh();
            if (item == null)
            {
                MessageBox.Show(this, "Vui lòng chọn chương trình cần chỉnh sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new ChuongTrinhDialog(_service, item))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadAllDataAsync(item.MaChuongTrinh);
                }
            }
        }

        private async Task DeleteSelectedChuongTrinhAsync()
        {
            var item = GetSelectedChuongTrinh();
            if (item == null)
            {
                MessageBox.Show(this, "Vui lòng chọn chương trình cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(this,
                $"Bạn có chắc chắn muốn xóa/dừng chương trình '{item.TenChuongTrinh}' không?\n\n(Hệ thống sẽ bảo vệ dữ liệu kế toán: nếu đã có đơn hàng sử dụng, chương trình sẽ được đóng kết thúc hiệu lực an toàn)",
                "Xác nhận xóa / dừng chương trình", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var (ok, msg) = await _service.DeleteChuongTrinhAsync(item.MaChuongTrinh);
            if (ok)
            {
                MessageBox.Show(this, msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllDataAsync();
            }
            else
            {
                MessageBox.Show(this, msg, "Không thể xử lý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal static class KhuyenMaiUi
    {
        public static Panel CreateToolbar(
            Button btnPrimaryAction, Button btnEdit, Button btnDelete,
            TextBox txtSearch, ComboBox cboStatus,
            string searchPlaceholder, Button btnExtra = null)
        {
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            toolbar.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1);
            };

            var leftFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(0, 10, 8, 0)
            };
            if (btnPrimaryAction != null) leftFlow.Controls.Add(btnPrimaryAction);
            if (btnEdit != null) leftFlow.Controls.Add(btnEdit);
            if (btnDelete != null) leftFlow.Controls.Add(btnDelete);
            if (btnExtra != null) leftFlow.Controls.Add(btnExtra);

            var rightFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(8, 8, 0, 0)
            };

            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.Clear();
            cboStatus.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang áp dụng", "Chưa diễn ra", "Đã kết thúc" });
            cboStatus.SelectedIndex = 0;
            cboStatus.Visible = false;
            toolbar.Controls.Add(cboStatus);

            var chipStatus = new ComboChip(cboStatus, "Trạng thái")
            {
                Margin = new Padding(8, 0, 0, 0)
            };
            rightFlow.Controls.Add(chipStatus);

            var pillSearch = new PillSearch(txtSearch, searchPlaceholder)
            {
                Width = 270,
                Margin = new Padding(0, 0, 0, 0)
            };
            rightFlow.Controls.Add(pillSearch);

            Action syncSearchWidth = () =>
            {
                if (toolbar.IsDisposed || rightFlow.ClientSize.Width <= 40) return;
                int avail = rightFlow.ClientSize.Width - chipStatus.Width - chipStatus.Margin.Horizontal - rightFlow.Padding.Horizontal - 12;
                int target = Math.Max(180, Math.Min(300, avail));
                if (Math.Abs(pillSearch.Width - target) > 2) pillSearch.Width = target;
            };
            rightFlow.Resize += (s, e) => syncSearchWidth();
            chipStatus.SizeChanged += (s, e) => syncSearchWidth();

            toolbar.Controls.Add(rightFlow);
            toolbar.Controls.Add(leftFlow);
            rightFlow.BringToFront();
            return toolbar;
        }

        public static string FormatLuotDung(VoucherDto v)
        {
            return (v.SoLuongToiDa.HasValue && v.SoLuongToiDa.Value > 0)
                ? $"{v.SoLuongDaDung ?? 0} / {v.SoLuongToiDa.Value} lượt"
                : "Không giới hạn";
        }

        public static Button CreateToolButton(string text, ButtonSkin.Kind kind)
        {
            var btn = new Button { Text = text, Margin = new Padding(0, 0, 8, 0) };
            ButtonSkin.SetKind(btn, kind);
            PageKit.FitButton(btn);
            return btn;
        }

        public static DataGridView CreateStyledGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = ThemeManager.Paper,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                RowTemplate = { Height = 46 },
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 44,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(238, 242, 246)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = ThemeManager.Muted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = ThemeManager.PrimarySoft;
            grid.DefaultCellStyle.SelectionForeColor = ThemeManager.Ink;
            UiStyler.StyleGrid(grid);
            return grid;
        }

        public static void FormatGridCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid == null || e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count) return;

            var row = grid.Rows[e.RowIndex];
            string status = null;
            if (grid.Columns.Contains("TrangThai") && row.Cells["TrangThai"].Value != null)
            {
                status = row.Cells["TrangThai"].Value.ToString();
            }

            bool isEnded = status == "Đã kết thúc";

            if (isEnded)
            {
                e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                e.CellStyle.BackColor = Color.FromArgb(248, 250, 252);
                e.CellStyle.SelectionForeColor = Color.FromArgb(203, 213, 225);
            }

            string colName = grid.Columns[e.ColumnIndex].Name;
            if (colName == "TrangThai" && e.Value != null)
            {
                if (status == "Đang áp dụng")
                {
                    e.CellStyle.ForeColor = ThemeManager.Green;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (isEnded)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
                }
                else if (status == "Chưa diễn ra")
                {
                    e.CellStyle.ForeColor = ThemeManager.Amber;
                }
            }
            else if ((colName == "GiaTriDonToiThieu" || colName == "GiamToiDa") && e.Value != null)
            {
                if (double.TryParse(e.Value.ToString(), out var num))
                {
                    e.Value = num > 0 ? num.ToString("N0") + " đ" : "Không giới hạn";
                }
            }
        }
    }
}
