using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.App.Controls;
using RestaurantCRM.App.Helpers;
using RestaurantCRM.App.Models;
using RestaurantCRM.App.Services;

namespace RestaurantCRM.App.Forms.HoaDon {
    /// <summary>
    /// Chi tiết đơn hàng và lịch sử trạng thái:
    ///   ┌ Đơn hàng #MÃ                                   [● trạng thái] ┐
    ///   │ [Khách hàng]      [Xử lý đơn]      [Thanh toán (nổi bật)]     │
    ///   │ Món ăn trong đơn (n) | Lịch sử chuyển trạng thái              │
    ///   │ bảng                                                          │
    ///   ├ Trạng thái mới · Ghi chú                    [Đóng] [Lưu ...]  ┤
    /// </summary>
    public partial class HoaDonDialog : Form {
        private const int Gutter = 24;
        private const TextFormatFlags TF = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

        private static readonly Color HeaderBg = Color.FromArgb(250, 247, 243);
        private static readonly Color PayFill = ColorTranslator.FromHtml("#FFF6EC");
        private static readonly Color PayBorder = ColorTranslator.FromHtml("#F6DEC4");
        private static readonly Color FooterBg = Color.FromArgb(250, 248, 246);

        private readonly HoaDonService _hoaDonService;
        private readonly string _maHoaDon;
        private HoaDonDetailDto _detail;

        // Khối hiển thị tự vẽ
        private Panel _header;
        private InfoCard _cardKhach, _cardXuLy, _cardThanhToan;
        private TabStrip _tabs;
        private int _totalRowIndex = -1;

        public HoaDonDialog(string maHoaDon) {
            InitializeComponent();
            _hoaDonService = new HoaDonService();
            _maHoaDon = maHoaDon;

            BuildLayout();
            SetupGridColumns();
        }

        // ───────────────────────────── Bố cục ─────────────────────────────

        /// <summary>
        /// Form thiết kế 1000×660 và được Windows phóng to theo tỉ lệ màn hình (125%, 150%...),
        /// nên có thể tràn xuống thanh Taskbar. Thu lại cho vừa vùng làm việc của màn hình và căn giữa.
        /// </summary>
        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            UiStyler.FitToScreen(this);
        }

        private void BuildLayout() {
            SuspendLayout();
            int w = ClientSize.Width;

            // Tiêu đề: "Đơn hàng #MÃ" + thời gian đặt + pill trạng thái
            _header = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Color.White };
            SkinUtil.EnableDoubleBuffer(_header);
            _header.Paint += PaintHeader;

            // Ba thẻ thông tin
            var cards = new Panel { Dock = DockStyle.Top, Size = new Size(w, 178), BackColor = Color.White };
            int gap = 16, cardH = 160;
            _cardKhach = new InfoCard("Khách hàng");
            _cardXuLy = new InfoCard("Xử lý đơn");
            _cardThanhToan = new InfoCard("Thanh toán") { Fill = PayFill, Border = PayBorder, RightAlignValues = true };
            // Chia 3 thẻ theo bề ngang thật (form có thể bị thu lại cho vừa màn hình)
            Action layoutCards = () => {
                int cw = cards.ClientSize.Width;
                int cardW = (cw - Gutter * 2 - gap * 2) / 3;
                _cardKhach.Bounds = new Rectangle(Gutter, 0, cardW, cardH);
                _cardXuLy.Bounds = new Rectangle(Gutter + cardW + gap, 0, cardW, cardH);
                _cardThanhToan.Bounds = new Rectangle(Gutter + (cardW + gap) * 2, 0, cw - Gutter * 2 - (cardW + gap) * 2, cardH);
            };
            layoutCards();
            cards.Resize += (s, e) => layoutCards();
            cards.Controls.Add(_cardKhach);
            cards.Controls.Add(_cardXuLy);
            cards.Controls.Add(_cardThanhToan);

            // Thân: thanh tab + khung bảng
            var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(Gutter, 0, Gutter, 18) };
            _tabs = new TabStrip { Dock = DockStyle.Top, Height = 42 };
            _tabs.Items.Add(new TabStrip.Item { Text = "Món ăn trong đơn" });
            _tabs.Items.Add(new TabStrip.Item { Text = "Lịch sử chuyển trạng thái" });
            _tabs.SelectedChanged += (s, e) => {
                dgvChiTiet.Visible = _tabs.SelectedIndex == 0;
                dgvLichSu.Visible = _tabs.SelectedIndex == 1;
            };

            var gridBox = new RoundedPanel {
                Dock = DockStyle.Fill, Radius = 10, FillColor = Color.White, BorderColor = ThemeManager.Line,
                Padding = new Padding(1, 1, 1, 8)
            };
            foreach (var g in new[] { dgvChiTiet, dgvLichSu }) {
                g.Dock = DockStyle.Fill;
                gridBox.Controls.Add(g);
            }
            dgvLichSu.Visible = false;
            body.Controls.Add(_tabs);
            body.Controls.Add(gridBox);
            gridBox.BringToFront();

            // Chân: đổi trạng thái + ghi chú + nút (chỉ chữ, không icon)
            var footer = new Panel { Dock = DockStyle.Bottom, Size = new Size(w, 84), BackColor = FooterBg };
            footer.Paint += (s, e) => { using (var p = new Pen(ThemeManager.Line)) e.Graphics.DrawLine(p, 0, 0, footer.Width, 0); };

            int fieldY = 38, btnH = 36, btnY = fieldY - 6;
            int btnSaveW = 124, btnCloseW = 80;
            int btnSaveX = w - Gutter - btnSaveW, btnCloseX = btnSaveX - 10 - btnCloseW;
            int btnPdfW = 104, btnPdfX = btnCloseX - 10 - btnPdfW;
            int noteX = Gutter + 186 + 16;

            footer.Controls.Add(FooterLabel("Trạng thái mới", Gutter, 12));
            cboCapNhatTrangThai.Font = new Font(ThemeManager.FontFamily, 9.5F);
            cboCapNhatTrangThai.SetBounds(Gutter, fieldY, 186, 25);
            footer.Controls.Add(cboCapNhatTrangThai);

            footer.Controls.Add(FooterLabel("Ghi chú", noteX, 12));
            txtGhiChu.Font = new Font(ThemeManager.FontFamily, 9.5F);
            txtGhiChu.SetBounds(noteX, fieldY, btnPdfX - 14 - noteX, 25);
            txtGhiChu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            UiStyler.SetPlaceholder(txtGhiChu, "Nhập ghi chú khi đổi trạng thái...");
            footer.Controls.Add(txtGhiChu);

            // Xuất hóa đơn A4 dạng PDF (file do API tạo)
            var btnPdf = new Button { Text = "Xuất PDF" };
            btnPdf.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
            ButtonSkin.SetKind(btnPdf, ButtonSkin.Kind.Secondary);
            btnPdf.SetBounds(btnPdfX, btnY, btnPdfW, btnH);
            btnPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPdf.Click += async (s, e) => {
                var sv = new XuatNhapService();
                await ExportActions.TaiVaLuuAsync(btnPdf, () => sv.HoaDonPdfAsync(_maHoaDon), ExportActions.FilterPdf);
            };
            footer.Controls.Add(btnPdf);

            btnDong.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
            ButtonSkin.SetKind(btnDong, ButtonSkin.Kind.Secondary);
            btnDong.SetBounds(btnCloseX, btnY, btnCloseW, btnH);
            btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            footer.Controls.Add(btnDong);

            btnCapNhat.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
            ButtonSkin.SetKind(btnCapNhat, ButtonSkin.Kind.Primary);
            ButtonSkin.HideIcon(btnCapNhat);
            btnCapNhat.SetBounds(btnSaveX, btnY, btnSaveW, btnH);
            btnCapNhat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            footer.Controls.Add(btnCapNhat);

            CancelButton = btnDong;

            // Thứ tự Dock: Fill thêm trước rồi đưa lên đầu để chiếm phần còn lại
            Controls.Add(body);
            Controls.Add(footer);
            Controls.Add(cards);
            Controls.Add(_header);
            body.BringToFront();
            ResumeLayout(true);
        }

        private static Label FooterLabel(string text, int x, int y) {
            return new Label {
                Text = text, AutoSize = true, Location = new Point(x, y), UseMnemonic = false,
                Font = new Font(ThemeManager.FontFamily, 8.5F, FontStyle.Bold),
                ForeColor = ThemeManager.Ink2, BackColor = Color.Transparent
            };
        }

        private void PaintHeader(object sender, PaintEventArgs e) {
            var g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            string code = "#" + (_detail?.MaHoaDon ?? _maHoaDon);

            using (var fTitle = new Font(ThemeManager.FontFamily, 17F, FontStyle.Bold))
            using (var fSub = new Font(ThemeManager.FontFamily, 9F)) {
                const string prefix = "Đơn hàng ";
                var szPrefix = TextRenderer.MeasureText(g, prefix, fTitle, Size.Empty, TF);
                TextRenderer.DrawText(g, prefix, fTitle, new Point(Gutter, 22), ThemeManager.Ink, TF);
                TextRenderer.DrawText(g, code, fTitle, new Point(Gutter + szPrefix.Width, 22), ThemeManager.Primary, TF);

                string sub = _detail?.NgayDat != null
                    ? "Đặt lúc " + _detail.NgayDat.Value.ToString("HH:mm") + " · " + _detail.NgayDat.Value.ToString("dd/MM/yyyy")
                    : (_detail == null ? "Đang tải..." : "Chưa có thời gian đặt");
                TextRenderer.DrawText(g, sub, fSub, new Point(Gutter + 1, 22 + szPrefix.Height + 4), ThemeManager.Muted, TF);
            }

            // Pill trạng thái có chấm màu
            if (_detail == null || string.IsNullOrWhiteSpace(_detail.TrangThai)) return;
            string text = ThemeManager.CleanStatus(_detail.TrangThai);
            Color fore, back;
            if (!ThemeManager.TryStatusColors(_detail.TrangThai, out fore, out back)) { fore = ThemeManager.Ink2; back = ThemeManager.Surface2; }
            using (var f = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold)) {
                var ts = TextRenderer.MeasureText(g, text, f, Size.Empty, TF);
                int h = 28, pw = ts.Width + 40;
                var r = new Rectangle(_header.Width - Gutter - pw, 26, pw, h);
                using (var path = SkinUtil.Round(r, h / 2f))
                using (var br = new SolidBrush(back)) g.FillPath(br, path);
                using (var br = new SolidBrush(fore)) g.FillEllipse(br, r.X + 13, r.Y + h / 2 - 4, 8, 8);
                TextRenderer.DrawText(g, text, f, new Rectangle(r.X + 27, r.Y, ts.Width + 4, h), fore, TF | TextFormatFlags.VerticalCenter);
            }
        }

        // ───────────────────────────── Bảng ─────────────────────────────

        private void SetupGridColumns() {
            // Bảng món ăn: điền dòng thủ công để có dòng "Tổng cộng" cuối bảng
            dgvChiTiet.Columns.Clear();
            dgvChiTiet.Columns.Add(Col("STT", "#", 6, DataGridViewContentAlignment.MiddleCenter));
            dgvChiTiet.Columns.Add(Col("MaMon", "Mã món", 14, DataGridViewContentAlignment.MiddleLeft));
            dgvChiTiet.Columns.Add(Col("TenMon", "Tên món ăn", 27, DataGridViewContentAlignment.MiddleLeft));
            dgvChiTiet.Columns.Add(Col("SoLuong", "Số lượng", 11, DataGridViewContentAlignment.MiddleCenter));
            dgvChiTiet.Columns.Add(Col("DonGia", "Đơn giá (gốc)", 15, DataGridViewContentAlignment.MiddleRight));
            dgvChiTiet.Columns.Add(Col("ChietKhau", "Chiết khấu", 22, DataGridViewContentAlignment.MiddleRight));
            dgvChiTiet.Columns.Add(Col("ThanhTien", "Thành tiền", 16, DataGridViewContentAlignment.MiddleRight));
            dgvChiTiet.Columns["STT"].DefaultCellStyle.ForeColor = ThemeManager.Muted;
            dgvChiTiet.Columns["TenMon"].DefaultCellStyle.ForeColor = ThemeManager.Ink;
            dgvChiTiet.Columns["ChietKhau"].DefaultCellStyle.ForeColor = ThemeManager.Red;
            dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Padding = new Padding(12, 0, 18, 0);
            dgvChiTiet.Columns["ThanhTien"].HeaderCell.Style.Padding = new Padding(12, 0, 4, 0);

            // Bảng lịch sử
            dgvLichSu.AutoGenerateColumns = false;
            dgvLichSu.Columns.Clear();
            dgvLichSu.Columns.Add(Col("ThoiGian", "Thời gian ghi nhận", 22, DataGridViewContentAlignment.MiddleLeft, "ThoiGianHienThi"));
            dgvLichSu.Columns.Add(Col("TrangThai", "Trạng thái", 18, DataGridViewContentAlignment.MiddleLeft, "TrangThai"));
            dgvLichSu.Columns.Add(Col("GhiChu", "Ghi chú và chi tiết xử lý", 60, DataGridViewContentAlignment.MiddleLeft, "GhiChu"));

            SetupGrid(dgvChiTiet, true);
            SetupGrid(dgvLichSu, false);
        }

        private static DataGridViewTextBoxColumn Col(string name, string header, float weight, DataGridViewContentAlignment align, string prop = null) {
            var c = new DataGridViewTextBoxColumn {
                Name = name, HeaderText = header, FillWeight = weight, MinimumWidth = 40,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (prop != null) c.DataPropertyName = prop;
            c.DefaultCellStyle.Alignment = align;
            c.HeaderCell.Style.Alignment = align;
            return c;
        }

        private void SetupGrid(DataGridView g, bool isItems) {
            g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false; g.AllowUserToResizeColumns = false;
            g.ReadOnly = true; g.MultiSelect = false; g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ScrollBars = ScrollBars.Vertical;
            g.BorderStyle = BorderStyle.None;
            g.RowTemplate.Height = 40;
            g.ShowCellToolTips = true;

            // Gắn trước bộ style chung để vẽ header nền xám nhạt + các ô đặc biệt
            g.CellPainting += (s, e) => {
                if (e.RowIndex == -1 && e.ColumnIndex >= 0) PaintHeaderCell(e);
                else if (isItems && e.RowIndex >= 0 && e.ColumnIndex >= 0) PaintItemCell(g, e);
            };
            UiStyler.StyleGrid(g);
            g.ColumnHeadersHeight = 38;

            // Bảng chỉ để xem: không tô dòng chọn
            g.DefaultCellStyle.SelectionBackColor = Color.White;
            g.DefaultCellStyle.SelectionForeColor = ThemeManager.Ink2;
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = ThemeManager.Ink2;
            g.SelectionChanged += (s, e) => { if (g.SelectedCells.Count > 0) g.ClearSelection(); };
            g.DataBindingComplete += (s, e) => { g.ClearSelection(); g.CurrentCell = null; };
        }

        private static void PaintHeaderCell(DataGridViewCellPaintingEventArgs e) {
            var r = e.CellBounds;
            using (var br = new SolidBrush(HeaderBg)) e.Graphics.FillRectangle(br, r);
            using (var pen = new Pen(ThemeManager.Line)) e.Graphics.DrawLine(pen, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
            string text = Convert.ToString(e.FormattedValue ?? "").ToUpper();
            var pad = e.CellStyle.Padding;
            var tr = new Rectangle(r.X + pad.Left, r.Y, Math.Max(0, r.Width - pad.Left - Math.Max(pad.Right, 6)), r.Height);
            var flags = TF | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | Align(e.CellStyle.Alignment);
            using (var f = new Font(ThemeManager.FontFamily, 7.5F, FontStyle.Bold))
                TextRenderer.DrawText(e.Graphics, text, f, tr, ThemeManager.Muted, flags);
            e.Handled = true;
        }

        private void PaintItemCell(DataGridView g, DataGridViewCellPaintingEventArgs e) {
            string col = g.Columns[e.ColumnIndex].Name;
            bool total = e.RowIndex == _totalRowIndex;
            bool code = col == "MaMon" && !total;
            bool money = col == "ThanhTien";
            if (!total && !code && !money) return;

            var r = e.CellBounds;
            if (total) {
                using (var br = new SolidBrush(HeaderBg)) e.Graphics.FillRectangle(br, r);
            } else {
                e.PaintBackground(r, false);
            }

            string text = Convert.ToString(e.FormattedValue ?? "");
            var pad = e.CellStyle.Padding;
            var tr = new Rectangle(r.X + pad.Left, r.Y, Math.Max(0, r.Width - pad.Left - pad.Right), r.Height);

            if (code && text.Length > 0) {
                // Mã món dạng nhãn nhỏ
                using (var f = new Font("Consolas", 8.5F)) {
                    var ts = TextRenderer.MeasureText(e.Graphics, text, f, Size.Empty, TF);
                    var box = new Rectangle(tr.X, r.Y + (r.Height - 22) / 2, Math.Min(tr.Width, ts.Width + 14), 22);
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var path = SkinUtil.Round(box, 5))
                    using (var br = new SolidBrush(Color.FromArgb(243, 240, 236))) e.Graphics.FillPath(br, path);
                    TextRenderer.DrawText(e.Graphics, text, f, box, ThemeManager.Ink2, TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            } else {
                Color fc = e.CellStyle.ForeColor;
                if (money) fc = total ? ThemeManager.Primary : ThemeManager.Ink;
                else if (total && col != "ChietKhau") fc = ThemeManager.Ink;
                using (var f = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold))
                    TextRenderer.DrawText(e.Graphics, text, f, tr, fc, TF | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | Align(e.CellStyle.Alignment));
            }
            using (var pen = new Pen(ThemeManager.Line)) e.Graphics.DrawLine(pen, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
            e.Handled = true;
        }

        private static TextFormatFlags Align(DataGridViewContentAlignment a) {
            if (a == DataGridViewContentAlignment.MiddleRight || a == DataGridViewContentAlignment.TopRight || a == DataGridViewContentAlignment.BottomRight)
                return TextFormatFlags.Right;
            if (a == DataGridViewContentAlignment.MiddleCenter || a == DataGridViewContentAlignment.TopCenter || a == DataGridViewContentAlignment.BottomCenter)
                return TextFormatFlags.HorizontalCenter;
            return TextFormatFlags.Left;
        }

        // ───────────────────────────── Dữ liệu ─────────────────────────────

        private async void HoaDonDialog_Load(object sender, EventArgs e) {
            await LoadData();
        }

        private static readonly Dictionary<string, string> StatusWhitelist = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            ["Pending"] = "Pending",         ["Chờ xử lý"] = "Pending",
            ["Confirmed"] = "Confirmed",     ["Đã xác nhận"] = "Confirmed",
            ["Preparing"] = "Preparing",     ["Đang chuẩn bị"] = "Preparing",
            ["Delivering"] = "Delivering",   ["Đang giao"] = "Delivering",
            ["Completed"] = "Completed",     ["Hoàn thành"] = "Completed",
            ["Cancelled"] = "Cancelled",     ["Đã hủy"] = "Cancelled"
        };

        private static string NormalizeStatus(string status) {
            if (!string.IsNullOrWhiteSpace(status) && StatusWhitelist.TryGetValue(status.Trim(), out var mapped))
                return mapped;
            return "Pending";
        }

        private static string Money(double v) { return v.ToString("N0") + " đ"; }

        private async Task LoadData() {
            try {
                _detail = await _hoaDonService.GetByIdAsync(_maHoaDon);
                if (_detail == null) {
                    MessageBox.Show("Không tìm thấy thông tin đơn hàng này trên máy chủ.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                    return;
                }
                _header.Invalidate();

                // Thẻ khách hàng
                var khTen = _detail.KhachHang?.HoTen ?? "Khách vãng lai";
                var khSdt = _detail.KhachHang?.SoDienThoai;
                _cardKhach.SetRows(new[] {
                    new InfoCard.Row("Khách hàng", string.IsNullOrEmpty(khSdt) ? khTen : $"{khTen} ({khSdt})"),
                    new InfoCard.Row("Địa chỉ giao", string.IsNullOrWhiteSpace(_detail.DiaChiGiao) ? "Dùng tại nhà hàng" : _detail.DiaChiGiao),
                    new InfoCard.Row("Thời gian đặt", _detail.NgayDat?.ToString("dd/MM/yyyy HH:mm") ?? "—")
                });

                // Thẻ xử lý đơn
                var pttt = _detail.ThanhToan?.FirstOrDefault()?.PhuongThuc;
                if (string.IsNullOrWhiteSpace(pttt)) pttt = "Tiền mặt (tại quầy)";
                bool coKm = !string.IsNullOrEmpty(_detail.KhuyenMai);
                bool coNv = !string.IsNullOrEmpty(_detail.NhanVienPhuTrach);
                _cardXuLy.SetRows(new[] {
                    new InfoCard.Row("Nhân viên", coNv ? _detail.NhanVienPhuTrach : "Chưa phân công", coNv ? (Color?)null : ThemeManager.Muted),
                    new InfoCard.Row("Thanh toán", pttt),
                    new InfoCard.Row("Khuyến mãi", coKm ? _detail.KhuyenMai : "Không áp dụng", coKm ? (Color?)null : ThemeManager.Muted)
                });

                // Thẻ thanh toán
                var items = _detail.ChiTiet ?? new List<ChiTietHoaDonDto>();
                double tongChietKhauMon = items.Sum(c => c.ChietKhauTinhToan);
                double tongTienGoc = items.Count > 0
                    ? items.Sum(c => DonGiaGoc(c) * c.SoLuong)
                    : (_detail.TongTienHang ?? 0);
                double giamVoucher = _detail.TienGiamVoucher ?? 0;
                _cardThanhToan.SetRows(new[] {
                    new InfoCard.Row("Tiền món", Money(tongTienGoc)),
                    new InfoCard.Row(HoaDonDiscountLabel.TongNhan(items), "−" + Money(tongChietKhauMon), ThemeManager.Red),
                    new InfoCard.Row("Giảm voucher", "−" + Money(giamVoucher), ThemeManager.Red)
                }, "Tổng thanh toán", Money(_detail.TongThanhToan ?? 0));

                // Bảng món ăn + dòng tổng
                FillItems(items);
                _tabs.Items[0].Count = items.Count;

                // Lịch sử trạng thái
                var lichSuList = await _hoaDonService.GetLichSuTrangThaiAsync(_maHoaDon);
                dgvLichSu.DataSource = lichSuList;
                _tabs.Items[1].Count = lichSuList?.Count ?? 0;
                _tabs.Invalidate();

                // Danh sách trạng thái cập nhật 1 chiều
                SetupOneWayStatusOptions(_detail.TrangThai);

            } catch (Exception ex) {
                MessageBox.Show("Lỗi khi tải chi tiết đơn hàng: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static double DonGiaGoc(ChiTietHoaDonDto c) {
            return (c.DonGiaGoc.HasValue && c.DonGiaGoc.Value > 0) ? c.DonGiaGoc.Value : (c.DonGiaSauGiam ?? 0);
        }

        private void FillItems(List<ChiTietHoaDonDto> items) {
            dgvChiTiet.Rows.Clear();
            _totalRowIndex = -1;
            int stt = 1;
            foreach (var c in items) {
                int rIdx = dgvChiTiet.Rows.Add(stt++, c.MaMon, c.TenMon, c.SoLuong, c.DonGiaHienThi, c.ChietKhauHienThi, c.ThanhTienHienThi);
                if (!string.IsNullOrEmpty(c.ChietKhauTooltip)) {
                    dgvChiTiet.Rows[rIdx].Cells["ChietKhau"].ToolTipText = c.ChietKhauTooltip;
                }
            }
            if (items.Count > 0) {
                double tongCk = items.Sum(c => c.ChietKhauTinhToan);
                _totalRowIndex = dgvChiTiet.Rows.Add(
                    "", "Tổng cộng", "",
                    items.Sum(c => c.SoLuong),
                    Money(items.Sum(c => DonGiaGoc(c) * c.SoLuong)),
                    tongCk > 0 ? "−" + Money(tongCk) : "—",
                    Money(items.Sum(c => c.ThanhTien ?? 0)));
            }
            dgvChiTiet.ClearSelection();
            dgvChiTiet.CurrentCell = null;
        }

        /// <summary>Mục trạng thái trong combo: hiển thị tiếng Việt, giữ giá trị gửi API.</summary>
        private class StatusOption {
            public readonly string Value;
            public StatusOption(string value) { Value = value; }
            public override string ToString() { return ThemeManager.CleanStatus(Value); }
        }

        private void SetupOneWayStatusOptions(string currentStatus) {
            var norm = NormalizeStatus(currentStatus);
            cboCapNhatTrangThai.Items.Clear();

            // Đơn đã kết thúc (Completed hoặc Cancelled): khóa cập nhật
            if (norm == "Completed" || norm == "Cancelled") {
                cboCapNhatTrangThai.Items.Add(new StatusOption(norm));
                cboCapNhatTrangThai.SelectedIndex = 0;
                cboCapNhatTrangThai.Enabled = false;
                btnCapNhat.Enabled = false;
                txtGhiChu.Enabled = false;
                return;
            }

            cboCapNhatTrangThai.Enabled = true;
            btnCapNhat.Enabled = true;
            txtGhiChu.Enabled = true;

            // Quy trình 1 chiều: Pending -> Confirmed -> Preparing -> Delivering -> Completed (+ Cancelled)
            var flow = new[] { "Pending", "Confirmed", "Preparing", "Delivering", "Completed" };
            int idx = Array.IndexOf(flow, norm);
            for (int i = idx + 1; i < flow.Length; i++) cboCapNhatTrangThai.Items.Add(new StatusOption(flow[i]));
            cboCapNhatTrangThai.Items.Add(new StatusOption("Cancelled"));

            if (cboCapNhatTrangThai.Items.Count > 0) {
                cboCapNhatTrangThai.SelectedIndex = 0;
            }
        }

        private async void btnCapNhat_Click(object sender, EventArgs e) {
            var option = cboCapNhatTrangThai.SelectedItem as StatusOption;
            if (option == null) {
                MessageBox.Show("Vui lòng chọn trạng thái mới cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newStatus = option.Value;
            var newStatusText = option.ToString();
            var note = txtGhiChu.Text.Trim();

            var confirm = MessageBox.Show($"Bạn có chắc chắn muốn chuyển trạng thái đơn hàng #{_maHoaDon} sang '{newStatusText}' không?",
                "Xác nhận thay đổi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            // Hủy đơn đã vào bếp / đang giao: nguyên liệu có thể đã dùng, người hủy quyết định có hoàn kho không.
            // (Đơn Pending / Confirmed: API luôn hoàn kho, không cần hỏi.)
            bool? hoanKho = null;
            string curNorm = NormalizeStatus(_detail?.TrangThai);
            if (NormalizeStatus(newStatus) == "Cancelled" && (curNorm == "Preparing" || curNorm == "Delivering")) {
                var tl = MessageBox.Show(
                    "Đơn hàng đang ở trạng thái '" + (curNorm == "Preparing" ? "Đang chuẩn bị" : "Đang giao") + "'.\n\n" +
                    "Nguyên liệu của đơn này CHƯA được sử dụng và có thể hoàn lại kho không?\n\n" +
                    "•  Có: hoàn nguyên liệu về kho (món chưa nấu).\n" +
                    "•  Không: không hoàn kho, ghi nhận hao hụt (món đã chế biến).\n" +
                    "•  Hủy bỏ: quay lại, chưa hủy đơn.",
                    "Hoàn nguyên liệu về kho?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (tl == DialogResult.Cancel) return;
                hoanKho = tl == DialogResult.Yes;
            }

            btnCapNhat.Enabled = false;
            try {
                string staffId = UserSession.CurrentUserId ?? UserSession.CurrentUsername;
                var (success, message) = await _hoaDonService.UpdateTrangThaiAsync(_maHoaDon, newStatus, note, staffId, hoanKho);
                if (success) {
                    MessageBox.Show("Cập nhật trạng thái đơn hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                } else {
                    MessageBox.Show(message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } finally {
                btnCapNhat.Enabled = true;
            }
        }

        private void btnDong_Click(object sender, EventArgs e) {
            this.Close();
        }

        // ───────────────────────────── Control tự vẽ ─────────────────────────────

        /// <summary>Thẻ thông tin bo góc: tiêu đề chữ hoa nhỏ + các dòng "nhãn — giá trị" (+ dòng tổng tùy chọn).</summary>
        private class InfoCard : Control {
            public class Row {
                public readonly string Label, Value;
                public readonly Color? ValueColor;
                public Row(string label, string value, Color? valueColor = null) { Label = label; Value = value; ValueColor = valueColor; }
            }

            private readonly string _caption;
            private Row[] _rows = new Row[0];
            private string _totalCaption, _totalValue;

            public Color Fill = Color.White;
            public Color Border = ThemeManager.Line;
            public bool RightAlignValues;

            public InfoCard(string caption) {
                _caption = caption;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            public void SetRows(Row[] rows, string totalCaption = null, string totalValue = null) {
                _rows = rows ?? new Row[0];
                _totalCaption = totalCaption;
                _totalValue = totalValue;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e) {
                var g = e.Graphics;
                g.Clear(Parent?.BackColor ?? Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rc = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                using (var path = SkinUtil.Round(rc, 10)) {
                    using (var br = new SolidBrush(Fill)) g.FillPath(br, path);
                    using (var pen = new Pen(Border)) g.DrawPath(pen, path);
                }

                const int pad = 18;
                int w = Width - pad * 2;
                using (var fCap = new Font(ThemeManager.FontFamily, 7.5F, FontStyle.Bold))
                    TextRenderer.DrawText(g, _caption.ToUpper(), fCap, new Point(pad, 18), ThemeManager.Muted, TF);

                int y = 44;
                using (var fLabel = new Font(ThemeManager.FontFamily, 9F))
                using (var fValue = new Font("Segoe UI Semibold", 9F)) {
                    foreach (var row in _rows) {
                        var rr = new Rectangle(pad, y, w, 22);
                        TextRenderer.DrawText(g, row.Label, fLabel, rr, ThemeManager.Muted, TF | TextFormatFlags.VerticalCenter);
                        Color vc = row.ValueColor ?? ThemeManager.Ink;
                        var vf = row.ValueColor == ThemeManager.Muted ? fLabel : fValue;
                        if (RightAlignValues)
                            TextRenderer.DrawText(g, row.Value, vf, rr, vc, TF | TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
                        else
                            TextRenderer.DrawText(g, row.Value, vf, new Rectangle(pad + 94, y, Math.Max(10, w - 94), 22), vc,
                                TF | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                        y += 24;
                    }
                }

                if (_totalValue == null) return;
                y += 6;
                using (var pen = new Pen(Border) { DashStyle = DashStyle.Dash }) g.DrawLine(pen, pad, y, Width - pad, y);
                y += 6;
                var tr = new Rectangle(pad, y, w, 34);
                using (var fCap = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold))
                    TextRenderer.DrawText(g, _totalCaption, fCap, tr, ThemeManager.Ink, TF | TextFormatFlags.VerticalCenter);
                using (var fVal = new Font(ThemeManager.FontFamily, 15F, FontStyle.Bold))
                    TextRenderer.DrawText(g, _totalValue, fVal, tr, ThemeManager.Primary, TF | TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
            }
        }

        /// <summary>Thanh tab gạch chân, kèm số đếm dạng nhãn tròn.</summary>
        private class TabStrip : Control {
            public class Item { public string Text; public int Count; }

            public readonly List<Item> Items = new List<Item>();
            private readonly List<Rectangle> _rects = new List<Rectangle>();
            private int _selected, _hover = -1;
            public event EventHandler SelectedChanged;

            public int SelectedIndex {
                get { return _selected; }
                set {
                    if (value == _selected || value < 0 || value >= Items.Count) return;
                    _selected = value;
                    Invalidate();
                    SelectedChanged?.Invoke(this, EventArgs.Empty);
                }
            }

            public TabStrip() {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                Cursor = Cursors.Hand;
            }

            protected override void OnMouseMove(MouseEventArgs e) {
                int h = _rects.FindIndex(r => r.Contains(e.Location));
                if (h != _hover) { _hover = h; Invalidate(); }
                base.OnMouseMove(e);
            }

            protected override void OnMouseLeave(EventArgs e) { _hover = -1; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnMouseClick(MouseEventArgs e) {
                int i = _rects.FindIndex(r => r.Contains(e.Location));
                if (i >= 0) SelectedIndex = i;
                base.OnMouseClick(e);
            }

            protected override void OnPaint(PaintEventArgs e) {
                var g = e.Graphics;
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                _rects.Clear();
                int x = 0;
                using (var fSel = new Font("Segoe UI Semibold", 9.5F))
                using (var fNorm = new Font(ThemeManager.FontFamily, 9.5F))
                using (var fBadge = new Font(ThemeManager.FontFamily, 7.5F, FontStyle.Bold)) {
                    for (int i = 0; i < Items.Count; i++) {
                        bool sel = i == _selected;
                        var f = sel ? fSel : fNorm;
                        string text = Items[i].Text;
                        var ts = TextRenderer.MeasureText(g, text, f, Size.Empty, TF);
                        string badge = Items[i].Count > 0 ? Items[i].Count.ToString() : null;
                        var bs = badge != null ? TextRenderer.MeasureText(g, badge, fBadge, Size.Empty, TF) : Size.Empty;
                        int badgeW = badge != null ? Math.Max(20, bs.Width + 12) : 0;
                        int w = 14 + ts.Width + (badge != null ? 8 + badgeW : 0) + 14;
                        var r = new Rectangle(x, 0, w, Height);
                        _rects.Add(r);

                        Color fc = sel ? ThemeManager.Primary : (_hover == i ? ThemeManager.Ink : ThemeManager.Ink2);
                        int ty = (Height - ts.Height) / 2;
                        TextRenderer.DrawText(g, text, f, new Point(x + 14, ty), fc, TF);
                        if (badge != null) {
                            var br = new Rectangle(x + 14 + ts.Width + 8, (Height - 18) / 2, badgeW, 18);
                            using (var path = SkinUtil.Round(br, 9))
                            using (var b = new SolidBrush(sel ? ThemeManager.PrimarySoft : ThemeManager.Surface2)) g.FillPath(b, path);
                            TextRenderer.DrawText(g, badge, fBadge, br, sel ? ThemeManager.Primary : ThemeManager.Muted,
                                TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                        }
                        if (sel) using (var b = new SolidBrush(ThemeManager.Primary)) g.FillRectangle(b, x, Height - 2, w, 2);
                        x += w;
                    }
                }
            }
        }
    }
}
