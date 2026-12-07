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
    /// <summary>
    /// Khung Sub bên phải của màn hình Quản lý Khuyến mãi:
    /// hiển thị thông tin chương trình đang chọn và 3 tab loại khuyến mãi
    /// (Toàn đơn / Theo loại món / Theo món ăn) cho phép Thêm, Sửa, Xóa trực tiếp.
    /// </summary>
    internal sealed class KhuyenMaiSubPanel : UserControl
    {
        private readonly KhuyenMaiService _service;

        private ChuongTrinhDto _chuongTrinh;
        private List<VoucherDto> _vouchers = new List<VoucherDto>();

        private readonly Panel _pnlContent;
        private readonly Panel _pnlEmpty;
        private readonly Label _lblEmpty;

        // Header chương trình
        private readonly Panel _header;
        private readonly Label _lblTitle;
        private readonly Label _lblMeta;
        private readonly FlowLayoutPanel _headerActions;
        private readonly Button _btnAdd;
        private readonly Button _btnExpand;

        // Thanh công cụ dùng chung cho 3 tab voucher
        private readonly Button _btnEdit;
        private readonly Button _btnDelete;
        private readonly TextBox _txtSearch;
        private readonly ComboBox _cboStatus;

        // 3 tab loại khuyến mãi
        private readonly TabControl _tabScope;
        private readonly TabPage _tabDon;
        private readonly TabPage _tabLoai;
        private readonly TabPage _tabMon;

        private readonly DataGridView _dgvDon;
        private readonly DataGridView _dgvLoai;
        private readonly DataGridView _dgvMon;

        private readonly Label _lblFooter;

        public event Action<string> DataChanged;
        public event Action<ChuongTrinhDto> ExpandRequested;

        private bool IsProgramEnded =>
            string.Equals(_chuongTrinh?.TrangThai, "Đã kết thúc", StringComparison.OrdinalIgnoreCase);

        public KhuyenMaiSubPanel(KhuyenMaiService service)
        {
            _service = service ?? new KhuyenMaiService();

            DoubleBuffered = true;
            BackColor = Color.White;
            Font = new Font(ThemeManager.FontFamily, 9.5F);
            Padding = new Padding(10, 0, 0, 0);

            // ── Vùng nội dung chính (khi đã chọn 1 chương trình) ─────────
            _pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Visible = false };
            UiStyler.EnableDoubleBuffered(_pnlContent);

            // 1. Header chương trình
            _header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = ThemeManager.Surface2,
                Padding = new Padding(12, 8, 10, 8)
            };
            _header.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Line))
                {
                    e.Graphics.DrawLine(pen, 0, _header.Height - 1, _header.Width, _header.Height - 1);
                    e.Graphics.DrawLine(pen, 0, 0, _header.Width, 0);
                }
            };

            _headerActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = ThemeManager.Surface2,
                Padding = new Padding(6, 7, 0, 0)
            };

            _btnAdd = new Button { Text = "+ Thêm voucher", Margin = new Padding(6, 0, 0, 0) };
            ButtonSkin.SetKind(_btnAdd, ButtonSkin.Kind.Primary);
            PageKit.FitButton(_btnAdd);
            _btnAdd.Click += (s, e) => OpenTaoVoucherDialog(GetCurrentScope());

            _btnExpand = new Button { Text = "Mở rộng ↗", Margin = new Padding(6, 0, 0, 0) };
            ButtonSkin.SetKind(_btnExpand, ButtonSkin.Kind.Secondary);
            PageKit.FitButton(_btnExpand);
            _btnExpand.Click += (s, e) =>
            {
                if (_chuongTrinh != null) ExpandRequested?.Invoke(_chuongTrinh);
            };
            new ToolTip().SetToolTip(_btnExpand, "Mở cửa sổ quản lý voucher toàn màn hình");

            _headerActions.Controls.Add(_btnAdd);
            _headerActions.Controls.Add(_btnExpand);

            _lblTitle = new Label
            {
                Location = new Point(12, 10),
                Height = 24,
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Font = new Font(ThemeManager.FontFamily, 11.5F, FontStyle.Bold),
                ForeColor = ThemeManager.Ink,
                BackColor = ThemeManager.Surface2
            };
            _lblMeta = new Label
            {
                Location = new Point(12, 36),
                Height = 19,
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Font = new Font(ThemeManager.FontFamily, 8.75F),
                ForeColor = ThemeManager.Muted,
                BackColor = ThemeManager.Surface2
            };

            _header.Controls.Add(_headerActions);
            _header.Controls.Add(_lblTitle);
            _header.Controls.Add(_lblMeta);

            Action fitHeader = () =>
            {
                int maxW = Math.Max(100, _headerActions.Left - 20);
                _lblTitle.Width = maxW;
                _lblMeta.Width = maxW;
            };
            _header.Resize += (s, e) => fitHeader();
            _headerActions.SizeChanged += (s, e) => fitHeader();

            // 2. Thanh công cụ lọc + Sửa / Xóa
            _btnEdit = KhuyenMaiUi.CreateToolButton("Sửa", ButtonSkin.Kind.Secondary);
            _btnEdit.Click += (s, e) => EditSelectedVoucher(GetActiveGrid());

            _btnDelete = KhuyenMaiUi.CreateToolButton("Xóa / Hủy", ButtonSkin.Kind.Danger);
            _btnDelete.Click += async (s, e) => await DeleteSelectedVoucherAsync(GetActiveGrid());

            _txtSearch = new TextBox();
            _cboStatus = new ComboBox();

            var toolbar = BuildCompactToolbar();

            // 3. 3 Tab tương ứng 3 loại khuyến mãi
            _tabScope = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font(ThemeManager.FontFamily, 9.5F)
            };

            _tabDon = new TabPage("Toàn đơn (0)") { BackColor = Color.White, Padding = new Padding(0, 4, 0, 0) };
            _tabLoai = new TabPage("Loại món (0)") { BackColor = Color.White, Padding = new Padding(0, 4, 0, 0) };
            _tabMon = new TabPage("Món ăn (0)") { BackColor = Color.White, Padding = new Padding(0, 4, 0, 0) };

            _dgvDon = BuildVoucherDonGrid();
            _dgvLoai = BuildVoucherLoaiGrid();
            _dgvMon = BuildVoucherMonGrid();

            _tabDon.Controls.Add(_dgvDon);
            _tabLoai.Controls.Add(_dgvLoai);
            _tabMon.Controls.Add(_dgvMon);

            _tabScope.TabPages.Add(_tabDon);
            _tabScope.TabPages.Add(_tabLoai);
            _tabScope.TabPages.Add(_tabMon);
            _tabScope.SelectedIndexChanged += (s, e) => UpdateFooter();
            TabSkin.Attach(_tabScope);

            var tabHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(0, 4, 0, 0) };
            tabHost.Controls.Add(_tabScope);

            // 4. Footer
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 30, BackColor = Color.White };
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };
            _lblFooter = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Font = new Font(ThemeManager.FontFamily, 8.5F),
                ForeColor = ThemeManager.Muted,
                Padding = new Padding(2, 2, 2, 0),
                UseMnemonic = false
            };
            footer.Controls.Add(_lblFooter);

            _pnlContent.Controls.Add(tabHost);
            _pnlContent.Controls.Add(footer);
            _pnlContent.Controls.Add(toolbar);
            _pnlContent.Controls.Add(_header);
            tabHost.BringToFront();

            _txtSearch.TextChanged += (s, e) => Debounce.Run(_txtSearch, RenderAllTabs);
            _cboStatus.SelectedIndexChanged += (s, e) => RenderAllTabs();

            // ── Trạng thái trống (chưa chọn chương trình) ────────────────
            _pnlEmpty = new Panel { Dock = DockStyle.Fill, BackColor = ThemeManager.Surface2 };
            _lblEmpty = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(ThemeManager.FontFamily, 10F),
                ForeColor = ThemeManager.Muted,
                Text = "Chọn một chương trình khuyến mãi ở danh sách bên trái\nđể xem và quản lý 3 loại khuyến mãi (Toàn đơn, Loại món, Món ăn).",
                UseMnemonic = false
            };
            _pnlEmpty.Controls.Add(_lblEmpty);

            Controls.Add(_pnlContent);
            Controls.Add(_pnlEmpty);
            _pnlEmpty.BringToFront();
        }

        private Panel BuildCompactToolbar()
        {
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White };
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
                Padding = new Padding(0, 8, 6, 0)
            };
            leftFlow.Controls.Add(_btnEdit);
            leftFlow.Controls.Add(_btnDelete);

            var rightFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(4, 6, 0, 0)
            };

            _cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboStatus.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang áp dụng", "Chưa diễn ra", "Đã kết thúc" });
            _cboStatus.SelectedIndex = 0;
            _cboStatus.Visible = false;
            toolbar.Controls.Add(_cboStatus);

            var chipStatus = new ComboChip(_cboStatus, "Trạng thái") { Margin = new Padding(6, 0, 0, 0) };
            var pillSearch = new PillSearch(_txtSearch, "Tìm mã voucher, món, mức giảm...")
            {
                Width = 210,
                Margin = new Padding(0)
            };

            rightFlow.Controls.Add(chipStatus);
            rightFlow.Controls.Add(pillSearch);

            Action syncWidth = () =>
            {
                if (toolbar.IsDisposed || rightFlow.ClientSize.Width <= 40) return;
                int avail = rightFlow.ClientSize.Width - chipStatus.Width - chipStatus.Margin.Horizontal - rightFlow.Padding.Horizontal - 10;
                int target = Math.Max(130, Math.Min(240, avail));
                if (Math.Abs(pillSearch.Width - target) > 2) pillSearch.Width = target;
            };
            rightFlow.Resize += (s, e) => syncWidth();
            chipStatus.SizeChanged += (s, e) => syncWidth();

            toolbar.Controls.Add(rightFlow);
            toolbar.Controls.Add(leftFlow);
            rightFlow.BringToFront();
            return toolbar;
        }

        private DataGridView BuildVoucherDonGrid()
        {
            var g = KhuyenMaiUi.CreateStyledGrid();
            g.Columns.Add("MaVoucher", "Mã Voucher");
            g.Columns.Add("HinhThuc", "Mức giảm");
            g.Columns.Add("GiaTriDonToiThieu", "Đơn tối thiểu");
            g.Columns.Add("LuotDung", "Lượt dùng");
            g.Columns.Add("TrangThai", "Trạng thái");

            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.Columns["MaVoucher"].FillWeight = 22; g.Columns["MaVoucher"].MinimumWidth = 95;
            g.Columns["HinhThuc"].FillWeight = 28; g.Columns["HinhThuc"].MinimumWidth = 110;
            g.Columns["GiaTriDonToiThieu"].FillWeight = 18; g.Columns["GiaTriDonToiThieu"].MinimumWidth = 85;
            g.Columns["LuotDung"].FillWeight = 15; g.Columns["LuotDung"].MinimumWidth = 75;
            g.Columns["TrangThai"].FillWeight = 17; g.Columns["TrangThai"].MinimumWidth = 95;

            AttachGridEvents(g);
            return g;
        }

        private DataGridView BuildVoucherLoaiGrid()
        {
            var g = KhuyenMaiUi.CreateStyledGrid();
            g.Columns.Add("MaVoucher", "Mã Voucher");
            g.Columns.Add("TenLoaiMon", "Loại món");
            g.Columns.Add("HinhThuc", "Mức giảm");
            g.Columns.Add("LuotDung", "Lượt dùng");
            g.Columns.Add("TrangThai", "Trạng thái");

            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.Columns["MaVoucher"].FillWeight = 20; g.Columns["MaVoucher"].MinimumWidth = 90;
            g.Columns["TenLoaiMon"].FillWeight = 24; g.Columns["TenLoaiMon"].MinimumWidth = 100;
            g.Columns["HinhThuc"].FillWeight = 24; g.Columns["HinhThuc"].MinimumWidth = 105;
            g.Columns["LuotDung"].FillWeight = 15; g.Columns["LuotDung"].MinimumWidth = 75;
            g.Columns["TrangThai"].FillWeight = 17; g.Columns["TrangThai"].MinimumWidth = 95;

            AttachGridEvents(g);
            return g;
        }

        private DataGridView BuildVoucherMonGrid()
        {
            var g = KhuyenMaiUi.CreateStyledGrid();
            g.Columns.Add("MaVoucher", "Mã Voucher");
            g.Columns.Add("TenMon", "Món ăn");
            g.Columns.Add("HinhThuc", "Mức giảm");
            g.Columns.Add("LuotDung", "Lượt dùng");
            g.Columns.Add("TrangThai", "Trạng thái");

            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.Columns["MaVoucher"].FillWeight = 20; g.Columns["MaVoucher"].MinimumWidth = 90;
            g.Columns["TenMon"].FillWeight = 26; g.Columns["TenMon"].MinimumWidth = 110;
            g.Columns["HinhThuc"].FillWeight = 22; g.Columns["HinhThuc"].MinimumWidth = 100;
            g.Columns["LuotDung"].FillWeight = 15; g.Columns["LuotDung"].MinimumWidth = 75;
            g.Columns["TrangThai"].FillWeight = 17; g.Columns["TrangThai"].MinimumWidth = 95;

            AttachGridEvents(g);
            return g;
        }

        private void AttachGridEvents(DataGridView g)
        {
            g.CellFormatting += KhuyenMaiUi.FormatGridCell;
            g.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) EditSelectedVoucher(g);
            };
            g.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    EditSelectedVoucher(g);
                }
                else if (e.KeyCode == Keys.Delete)
                {
                    e.Handled = true;
                    await DeleteSelectedVoucherAsync(g);
                }
            };
        }

        // ================= PUBLIC API =================
        public void SetProgram(ChuongTrinhDto chuongTrinh, List<VoucherDto> programVouchers, string focusMaKmvoucher = null)
        {
            if (chuongTrinh == null)
            {
                ClearSelection();
                return;
            }

            _chuongTrinh = chuongTrinh;
            _vouchers = programVouchers ?? new List<VoucherDto>();

            _lblTitle.Text = $"[{chuongTrinh.MaChuongTrinh}] {chuongTrinh.TenChuongTrinh}";
            string startText = string.IsNullOrEmpty(chuongTrinh.NgayBatDau) ? "-" : chuongTrinh.NgayBatDau;
            string endText = string.IsNullOrEmpty(chuongTrinh.NgayKetThuc) ? "Vô thời hạn" : chuongTrinh.NgayKetThuc;
            string meta = $"Thời gian: {startText} → {endText}  •  Trạng thái: {chuongTrinh.TrangThai}";
            if (IsProgramEnded) meta += "  (chỉ xem)";
            _lblMeta.Text = meta;
            _lblMeta.ForeColor = IsProgramEnded ? ThemeManager.Red : ThemeManager.Muted;

            _btnAdd.Enabled = !IsProgramEnded;
            _btnEdit.Enabled = !IsProgramEnded;

            int countDon = _vouchers.Count(x => x.PhamViApDung == "TOAN_DON" || string.IsNullOrEmpty(x.PhamViApDung));
            int countLoai = _vouchers.Count(x => x.PhamViApDung == "THEO_LOAI");
            int countMon = _vouchers.Count(x => x.PhamViApDung == "THEO_MON");

            _tabDon.Text = $"Toàn đơn ({countDon})";
            _tabLoai.Text = $"Loại món ({countLoai})";
            _tabMon.Text = $"Món ăn ({countMon})";

            _pnlEmpty.Visible = false;
            _pnlContent.Visible = true;
            _pnlContent.BringToFront();

            RenderAllTabs();

            if (!string.IsNullOrWhiteSpace(focusMaKmvoucher))
            {
                FocusVoucher(focusMaKmvoucher);
            }
            else
            {
                // Nếu tab hiện tại không có dữ liệu nhưng tab khác có, tự chuyển sang tab đầu tiên có dữ liệu
                if (GetActiveGrid().Rows.Count == 0)
                {
                    if (countDon > 0) _tabScope.SelectedTab = _tabDon;
                    else if (countLoai > 0) _tabScope.SelectedTab = _tabLoai;
                    else if (countMon > 0) _tabScope.SelectedTab = _tabMon;
                }
            }

            UpdateFooter();
        }

        public void ClearSelection(string message = null)
        {
            _chuongTrinh = null;
            _vouchers = new List<VoucherDto>();
            _lblEmpty.Text = string.IsNullOrWhiteSpace(message)
                ? "Chọn một chương trình khuyến mãi ở danh sách bên trái\nđể xem và quản lý 3 loại khuyến mãi (Toàn đơn, Loại món, Món ăn)."
                : message;
            _pnlContent.Visible = false;
            _pnlEmpty.Visible = true;
            _pnlEmpty.BringToFront();
        }

        public DataGridView GetActiveGrid()
        {
            if (_tabScope.SelectedTab == _tabLoai) return _dgvLoai;
            if (_tabScope.SelectedTab == _tabMon) return _dgvMon;
            return _dgvDon;
        }

        public string GetActiveTitle()
        {
            if (_chuongTrinh == null) return "Danh sách voucher";
            string loai = _tabScope.SelectedTab == _tabLoai ? "theo loại món"
                : _tabScope.SelectedTab == _tabMon ? "theo món ăn"
                : "toàn đơn";
            return $"Voucher {loai} – {_chuongTrinh.TenChuongTrinh}";
        }

        private string GetCurrentScope()
        {
            if (_tabScope.SelectedTab == _tabLoai) return "THEO_LOAI";
            if (_tabScope.SelectedTab == _tabMon) return "THEO_MON";
            return "TOAN_DON";
        }

        private void SelectTabByScope(string scope)
        {
            if (scope == "THEO_LOAI") _tabScope.SelectedTab = _tabLoai;
            else if (scope == "THEO_MON") _tabScope.SelectedTab = _tabMon;
            else _tabScope.SelectedTab = _tabDon;
        }

        private void FocusVoucher(string maKmvoucher)
        {
            var found = _vouchers.FirstOrDefault(x => string.Equals(x.MaKmvoucher, maKmvoucher, StringComparison.OrdinalIgnoreCase));
            if (found == null) return;

            SelectTabByScope(found.PhamViApDung);
            var g = GetActiveGrid();
            foreach (DataGridViewRow row in g.Rows)
            {
                if (row.Tag is VoucherDto v && string.Equals(v.MaKmvoucher, maKmvoucher, StringComparison.OrdinalIgnoreCase))
                {
                    g.ClearSelection();
                    row.Selected = true;
                    g.CurrentCell = row.Cells[0];
                    g.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        // ================= RENDER =================
        private void RenderAllTabs()
        {
            if (_dgvDon == null || _dgvLoai == null || _dgvMon == null) return;
            string kw = _txtSearch?.Text?.Trim() ?? "";
            string status = _cboStatus?.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            RenderDonGrid(kw, status);
            RenderLoaiGrid(kw, status);
            RenderMonGrid(kw, status);
            UpdateFooter();
        }

        private bool MatchesFilter(VoucherDto v, string kw, string status, params string[] extraFields)
        {
            if (status != "Tất cả trạng thái" && v.TrangThai != status) return false;
            if (kw.Length == 0) return true;
            var all = new List<string> { v.MaVoucher, v.HinhThuc };
            if (extraFields != null) all.AddRange(extraFields);
            return UiStyler.MatchesSearch(kw, all.ToArray());
        }

        private void RenderDonGrid(string kw, string status)
        {
            var list = _vouchers
                .Where(x => (x.PhamViApDung == "TOAN_DON" || string.IsNullOrEmpty(x.PhamViApDung)) && MatchesFilter(x, kw, status))
                .ToList();

            UiStyler.WithRedrawSuspended(_dgvDon, () =>
            {
                _dgvDon.Rows.Clear();
                foreach (var v in list)
                {
                    int idx = _dgvDon.Rows.Add(
                        v.MaVoucher,
                        v.HinhThuc,
                        v.GiaTriDonToiThieu ?? 0,
                        KhuyenMaiUi.FormatLuotDung(v),
                        v.TrangThai
                    );
                    _dgvDon.Rows[idx].Tag = v;
                }
            });
        }

        private void RenderLoaiGrid(string kw, string status)
        {
            var list = _vouchers
                .Where(x => x.PhamViApDung == "THEO_LOAI" && MatchesFilter(x, kw, status, x.TenLoaiMon, x.MaLoaiMon))
                .ToList();

            UiStyler.WithRedrawSuspended(_dgvLoai, () =>
            {
                _dgvLoai.Rows.Clear();
                foreach (var v in list)
                {
                    int idx = _dgvLoai.Rows.Add(
                        v.MaVoucher,
                        string.IsNullOrEmpty(v.TenLoaiMon) ? v.MaLoaiMon : v.TenLoaiMon,
                        v.HinhThuc,
                        KhuyenMaiUi.FormatLuotDung(v),
                        v.TrangThai
                    );
                    _dgvLoai.Rows[idx].Tag = v;
                }
            });
        }

        private void RenderMonGrid(string kw, string status)
        {
            var list = _vouchers
                .Where(x => x.PhamViApDung == "THEO_MON" && MatchesFilter(x, kw, status, x.TenMon, x.MaMon))
                .ToList();

            UiStyler.WithRedrawSuspended(_dgvMon, () =>
            {
                _dgvMon.Rows.Clear();
                foreach (var v in list)
                {
                    int idx = _dgvMon.Rows.Add(
                        v.MaVoucher,
                        string.IsNullOrEmpty(v.TenMon) ? v.MaMon : v.TenMon,
                        v.HinhThuc,
                        KhuyenMaiUi.FormatLuotDung(v),
                        v.TrangThai
                    );
                    _dgvMon.Rows[idx].Tag = v;
                }
            });
        }

        private void UpdateFooter()
        {
            if (_chuongTrinh == null) return;
            var g = GetActiveGrid();
            string loai = _tabScope.SelectedTab == _tabLoai ? "loại món"
                : _tabScope.SelectedTab == _tabMon ? "món ăn"
                : "toàn đơn";
            _lblFooter.Text = $"Hiển thị {g.Rows.Count} mã khuyến mãi {loai}  •  Nhấp đúp dòng để sửa, phím Delete để xóa";
        }

        // ================= CRUD =================
        private static VoucherDto GetSelected(DataGridView g)
        {
            if (g == null || g.SelectedRows.Count == 0) return null;
            return g.SelectedRows[0].Tag as VoucherDto;
        }

        private void OpenTaoVoucherDialog(string scope)
        {
            if (_chuongTrinh == null) return;
            if (IsProgramEnded)
            {
                MessageBox.Show(FindForm(), "Chương trình khuyến mãi này đã kết thúc nên không thể tạo thêm voucher.",
                    "Chương trình đã kết thúc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new TaoVoucherDialog(_service, _chuongTrinh.MaChuongTrinh, scope, null, lockChuongTrinh: true))
            {
                if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(dlg.SelectedScope))
                        SelectTabByScope(dlg.SelectedScope);
                    DataChanged?.Invoke(_chuongTrinh.MaChuongTrinh);
                }
            }
        }

        private void EditSelectedVoucher(DataGridView g)
        {
            if (_chuongTrinh == null) return;
            if (IsProgramEnded)
            {
                MessageBox.Show(FindForm(), "Chương trình khuyến mãi này đã kết thúc nên không thể chỉnh sửa voucher.",
                    "Chương trình đã kết thúc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = GetSelected(g);
            if (item == null)
            {
                MessageBox.Show(FindForm(), "Vui lòng chọn một mã khuyến mãi để chỉnh sửa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(item.MaVoucher) && item.MaVoucher.StartsWith("[DA_HUY]_", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(FindForm(), "Voucher này đã bị hủy nên không thể chỉnh sửa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new TaoVoucherDialog(_service, _chuongTrinh.MaChuongTrinh, item.PhamViApDung, item, lockChuongTrinh: true))
            {
                if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    DataChanged?.Invoke(_chuongTrinh.MaChuongTrinh);
                }
            }
        }

        private async Task DeleteSelectedVoucherAsync(DataGridView g)
        {
            if (_chuongTrinh == null) return;
            var item = GetSelected(g);
            if (item == null)
            {
                MessageBox.Show(FindForm(), "Vui lòng chọn một mã khuyến mãi cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(FindForm(),
                $"Bạn có chắc chắn muốn xóa / hủy Voucher '{item.MaVoucher}' không?\n\n(Lưu ý: Nếu voucher đã từng được áp dụng trong đơn hàng, hệ thống sẽ ẨN voucher và kết thúc hiệu lực để bảo toàn dữ liệu hóa đơn)",
                "Xác nhận xóa / ẩn Voucher", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var (ok, msg) = await _service.DeleteVoucherAsync(item.MaKmvoucher);
            if (ok)
            {
                MessageBox.Show(FindForm(), msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DataChanged?.Invoke(_chuongTrinh.MaChuongTrinh);
            }
            else
            {
                MessageBox.Show(FindForm(), msg, "Không thể xử lý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
