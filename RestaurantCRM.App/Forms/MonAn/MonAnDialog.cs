using RestaurantCRM.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.App.Config;
using RestaurantCRM.App.Controls;
using RestaurantCRM.App.Helpers;
using RestaurantCRM.App.Models;
using RestaurantCRM.App.Services;

namespace RestaurantCRM.App.Forms.MonAn {
    public partial class MonAnDialog : Form {
        private const int Gutter = 20;
        private const TextFormatFlags TF = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

        private static readonly Color BodyBg = Color.FromArgb(250, 248, 245);
        private static readonly Color CardBorder = Color.FromArgb(234, 226, 216);
        private static readonly Color FieldBorder = Color.FromArgb(222, 225, 234);
        private static readonly Color UnitBoxBg = Color.FromArgb(245, 243, 240);
        private static readonly Color RowSelBg = ColorTranslator.FromHtml("#FFF6EC");
        private static readonly Color StatusGreenFill = Color.FromArgb(238, 251, 243);
        private static readonly Color StatusGreenBorder = Color.FromArgb(187, 247, 208);
        private static readonly Color StatusGreenInk = Color.FromArgb(21, 128, 61);
        private static readonly Color StatusGreenSub = Color.FromArgb(45, 106, 79);

        private readonly MonAnService _monAnService;
        private readonly LoaiMonService _loaiMonService;
        private readonly NguyenLieuService _nguyenLieuService;
        private readonly MonAnDto _monAnCurrent;
        private readonly bool _isEdit = false;

        private readonly BindingList<DinhLuongItemDto> _dinhLuongList = new BindingList<DinhLuongItemDto>();
        private List<NguyenLieuDto> _allNguyenLieu = new List<NguyenLieuDto>();
        private List<MonAnDto> _allMonAn = new List<MonAnDto>();

        // Khối giao diện dựng bằng code theo ảnh mẫu
        private Panel _body;
        private RoundedPanel _cardLeft;
        private RoundedPanel _cardRight;
        private RoundedPanel _inputSubCard;
        private Panel _unitQtyBox;
        private Panel _statusCard;
        private Panel _priceInfoBar;
        private CogsMetricCard _kpiGiaBan;
        private CogsMetricCard _kpiGiaVon;
        private CogsMetricCard _kpiFoodCost;
        private CogsMetricCard _kpiLoiNhuan;

        public MonAnDialog(MonAnDto monAn = null) {
            InitializeComponent();

            var httpClient = ApiHttp.Create();
            _monAnService = new MonAnService(httpClient);
            _loaiMonService = new LoaiMonService(httpClient);
            _nguyenLieuService = new NguyenLieuService(httpClient);

            _monAnCurrent = monAn;
            _isEdit = monAn != null;

            DoubleBuffered = true;
            BuildLayout();
            SetupDinhLuongGrid();

            UiStyler.EnableAutoComplete(cboLoaiMon);
            UiStyler.EnableAutoComplete(cboNguyenLieu);

            numGia.ValueChanged += (s, e) => RecalculateCogs();
            numGia.TextChanged += (s, e) => RecalculateCogs();
            numSoLuongCan.ValueChanged += (s, e) => _priceInfoBar?.Invalidate();
            numSoLuongCan.TextChanged += (s, e) => _priceInfoBar?.Invalidate();
            EnableSelectAllOnFocus(numGia);
            EnableSelectAllOnFocus(numSoLuongCan);
            numSoLuongCan.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter) {
                    btnThemNL_Click(s, e);
                    e.SuppressKeyPress = true;
                }
            };
        }

        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            var wa = Screen.FromControl(Owner ?? (Control)this).WorkingArea;
            int maxH = wa.Height - 16, maxW = wa.Width - 16;
            if (Height > maxH || Width > maxW) {
                if (_body != null) _body.AutoScroll = true;
                Size = new Size(Math.Min(Width, maxW), Math.Min(Height, maxH));
                Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
            }
        }

        // ───────────────────────────── Bố cục giao diện ─────────────────────────────

        private void BuildLayout() {
            SuspendLayout();
            Controls.Clear();

            int w = ClientSize.Width;

            // 1. Header trên cùng
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 76;
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Clear();
            SkinUtil.EnableDoubleBuffer(pnlHeader);
            pnlHeader.Paint += (s, e) => {
                var g = e.Graphics;
                g.Clear(Color.White);
                using (var fTitle = new Font(ThemeManager.FontFamily, 14.5F, FontStyle.Bold))
                using (var fSub = new Font(ThemeManager.FontFamily, 9F)) {
                    TextRenderer.DrawText(g, lblFormTitle.Text ?? "", fTitle, new Point(Gutter, 14), ThemeManager.Ink, TF);
                    TextRenderer.DrawText(g, lblFormSub.Text ?? "", fSub, new Point(Gutter + 1, 44), ThemeManager.Muted, TF);
                }
                using (var p = new Pen(ThemeManager.Line))
                    g.DrawLine(p, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };
            lblFormTitle.TextChanged += (s, e) => pnlHeader.Invalidate();
            lblFormSub.TextChanged += (s, e) => pnlHeader.Invalidate();

            // 2. Footer dưới cùng
            var footer = new Panel {
                Dock = DockStyle.Bottom,
                Width = w, // đặt đúng bề rộng trước khi thêm nút neo phải, tránh nút bị đẩy ra ngoài
                Height = 62,
                BackColor = Color.White,
                Tag = UiStyler.NoStyleTag
            };
            SkinUtil.EnableDoubleBuffer(footer);
            footer.Paint += (s, e) => {
                var g = e.Graphics;
                g.Clear(Color.White);
                using (var p = new Pen(ThemeManager.Line))
                    g.DrawLine(p, 0, 0, footer.Width, 0);

                using (var f = new Font(ThemeManager.FontFamily, 8.5F)) {
                    var szStar = TextRenderer.MeasureText(g, "*", f, Size.Empty, TF);
                    int ty = (footer.Height - szStar.Height) / 2;
                    TextRenderer.DrawText(g, "*", f, new Point(Gutter, ty), ThemeManager.Red, TF);
                    TextRenderer.DrawText(g, " Trường bắt buộc", f, new Point(Gutter + szStar.Width, ty), ThemeManager.Muted, TF);
                }
            };

            int btnH = 36, btnY = (footer.Height - btnH) / 2;
            int btnSaveW = 118, btnCloseW = 84;
            int btnSaveX = w - Gutter - btnSaveW;
            int btnCloseX = btnSaveX - 10 - btnCloseW;

            btnHuy.Font = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold);
            ButtonSkin.SetKind(btnHuy, ButtonSkin.Kind.Secondary);
            ButtonSkin.HideIcon(btnHuy);
            btnHuy.SetBounds(btnCloseX, btnY, btnCloseW, btnH);
            btnHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            footer.Controls.Add(btnHuy);

            btnLuu.Font = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold);
            ButtonSkin.SetKind(btnLuu, ButtonSkin.Kind.Primary);
            ButtonSkin.HideIcon(btnLuu);
            btnLuu.SetBounds(btnSaveX, btnY, btnSaveW, btnH);
            btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            footer.Controls.Add(btnLuu);

            CancelButton = btnHuy;

            // 3. Vùng thân chứa 2 thẻ bo góc
            _body = new Panel {
                Dock = DockStyle.Fill,
                BackColor = BodyBg,
                Tag = UiStyler.NoStyleTag
            };

            int cardY = 14;
            int cardH = ClientSize.Height - pnlHeader.Height - footer.Height - cardY * 2; // 538
            int leftW = 382;
            int gap = 16;
            int rightX = Gutter + leftW + gap;
            int rightW = w - rightX - Gutter;

            _cardLeft = new RoundedPanel {
                Bounds = new Rectangle(Gutter, cardY, leftW, cardH),
                Radius = 12,
                FillColor = Color.White,
                BorderColor = CardBorder
            };
            _cardRight = new RoundedPanel {
                Bounds = new Rectangle(rightX, cardY, rightW, cardH),
                Radius = 12,
                FillColor = Color.White,
                BorderColor = CardBorder
            };

            BuildLeftCard(leftW, cardH);
            BuildRightCard(rightW, cardH);

            _body.Controls.Add(_cardLeft);
            _body.Controls.Add(_cardRight);

            Controls.Add(_body);
            Controls.Add(footer);
            Controls.Add(pnlHeader);
            _body.BringToFront();

            // Áp FieldSkin cho các ô nhập trong 2 thẻ
            FieldSkin.ApplyAll(_cardLeft);
            FieldSkin.ApplyAll(_inputSubCard);

            ResumeLayout(true);
        }

        private void BuildLeftCard(int cardW, int cardH) {
            const int pad = 18;
            int innerW = cardW - pad * 2; // 346

            // Tiêu đề mục 1
            AddSectionHeader(_cardLeft, "1", "Thông tin món ăn & giá bán", pad, 16);

            // Tên món *
            AddFieldLabel(_cardLeft, "Tên món", true, pad, 52);
            txtTenMon.Font = new Font(ThemeManager.FontFamily, 9.5F);
            txtTenMon.SetBounds(pad, 80, innerW, 24);
            UiStyler.SetPlaceholder(txtTenMon, "Ví dụ: Combo lẩu bò Mỹ 2 người");
            _cardLeft.Controls.Add(txtTenMon);

            // Loại món * & Giá bán (VNĐ) *
            int colLoaiW = 100;
            int btnLoaiW = 82;
            int colGiaX = pad + colLoaiW + 8 + btnLoaiW + 12; // 18 + 100 + 8 + 82 + 12 = 220
            int colGiaW = pad + innerW - colGiaX;             // 364 - 220 = 144

            AddFieldLabel(_cardLeft, "Loại món", true, pad, 118);
            cboLoaiMon.Font = new Font(ThemeManager.FontFamily, 9.5F);
            cboLoaiMon.SetBounds(pad, 146, colLoaiW, 24);
            _cardLeft.Controls.Add(cboLoaiMon);

            btnThemLoaiMon.Text = "Thêm loại";
            btnThemLoaiMon.Font = new Font(ThemeManager.FontFamily, 8.75F, FontStyle.Bold);
            ButtonSkin.SetKind(btnThemLoaiMon, ButtonSkin.Kind.Soft);
            ButtonSkin.HideIcon(btnThemLoaiMon);
            btnThemLoaiMon.SetBounds(pad + colLoaiW + 8, 140, btnLoaiW, 35);
            _cardLeft.Controls.Add(btnThemLoaiMon);

            AddFieldLabel(_cardLeft, "Giá bán (VNĐ)", true, colGiaX, 118);
            numGia.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
            numGia.ForeColor = ThemeManager.Ink;
            numGia.SetBounds(colGiaX, 146, colGiaW, 24);
            HideUpDownSpinner(numGia);
            _cardLeft.Controls.Add(numGia);

            // Thẻ trạng thái kinh doanh
            _statusCard = new Panel {
                Bounds = new Rectangle(pad, 188, innerW, 54),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Tag = UiStyler.NoStyleTag
            };
            SkinUtil.EnableDoubleBuffer(_statusCard);
            _statusCard.Paint += PaintStatusCard;
            _statusCard.Click += (s, e) => {
                chkTrangThai.Checked = !chkTrangThai.Checked;
                _statusCard.Invalidate();
            };
            chkTrangThai.CheckedChanged += (s, e) => _statusCard.Invalidate();
            _cardLeft.Controls.Add(_statusCard);

            // Mô tả ngắn
            AddFieldLabel(_cardLeft, "Mô tả ngắn", false, pad, 254);
            txtMoTa.Font = new Font(ThemeManager.FontFamily, 9F);
            txtMoTa.SetBounds(pad, 280, innerW, 52);
            MultilinePlaceholder.Attach(txtMoTa, "Ví dụ: Ba chỉ bò Mỹ, tôm sú, nấm và rau tươi, nước lẩu Thái chua cay");
            _cardLeft.Controls.Add(txtMoTa);

            // Link hình ảnh (URL)
            AddFieldLabel(_cardLeft, "Link hình ảnh (URL)", false, pad, 346);
            txtHinhAnhUrl.Font = new Font(ThemeManager.FontFamily, 9F);
            txtHinhAnhUrl.SetBounds(pad, 374, innerW, 24);
            UiStyler.SetPlaceholder(txtHinhAnhUrl, "https://...");
            _cardLeft.Controls.Add(txtHinhAnhUrl);

            // Khung xem trước ảnh nét đứt
            int picY = 412;
            int picH = cardH - picY - 16;
            picHinhAnh.Tag = UiStyler.NoStyleTag;
            picHinhAnh.BorderStyle = BorderStyle.None;
            picHinhAnh.BackColor = Color.FromArgb(249, 250, 252);
            picHinhAnh.SetBounds(pad, picY, innerW, picH);
            picHinhAnh.Paint += picHinhAnh_Paint;
            picHinhAnh.LoadCompleted += (s, ev) => {
                if (ev.Error != null) {
                    picHinhAnh.ImageLocation = null;
                    picHinhAnh.Image = null;
                }
                picHinhAnh.Invalidate();
            };
            _cardLeft.Controls.Add(picHinhAnh);
        }

        private void BuildRightCard(int cardW, int cardH) {
            const int pad = 18;
            int innerW = cardW - pad * 2; // 606

            // Tiêu đề mục 2
            AddSectionHeader(_cardRight, "2", "Công thức định lượng nguyên vật liệu", pad, 16);

            // Khung chọn nguyên liệu và định lượng
            _inputSubCard = new RoundedPanel {
                Bounds = new Rectangle(pad, 50, innerW, 78),
                Radius = 10,
                FillColor = ThemeManager.Surface2,
                BorderColor = CardBorder
            };
            _cardRight.Controls.Add(_inputSubCard);

            int btnW = 148;
            int btnX = innerW - 14 - btnW;
            int qtyW = 122;
            int qtyX = btnX - 10 - qtyW;
            int cboX = 14;
            int cboW = qtyX - 12 - cboX;

            AddFieldLabel(_inputSubCard, "Nguyên liệu", true, cboX, 11);
            cboNguyenLieu.Font = new Font(ThemeManager.FontFamily, 9.5F);
            cboNguyenLieu.SetBounds(cboX, 39, cboW, 24);
            _inputSubCard.Controls.Add(cboNguyenLieu);

            AddFieldLabel(_inputSubCard, "Định lượng", true, qtyX, 11);
            _unitQtyBox = CreateUnitQuantityBox(qtyX, 33, qtyW, 35);
            _inputSubCard.Controls.Add(_unitQtyBox);

            btnThemNL.Text = "Thêm vào công thức";
            btnThemNL.Font = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold);
            ButtonSkin.SetKind(btnThemNL, ButtonSkin.Kind.Primary);
            ButtonSkin.HideIcon(btnThemNL);
            btnThemNL.SetBounds(btnX, 33, btnW, 35);
            _inputSubCard.Controls.Add(btnThemNL);

            // Dòng thông tin giá nhập hiện tại & thành tiền dự kiến
            _priceInfoBar = new Panel {
                Bounds = new Rectangle(pad + 2, 134, innerW - 4, 20),
                BackColor = Color.White,
                Tag = UiStyler.NoStyleTag
            };
            SkinUtil.EnableDoubleBuffer(_priceInfoBar);
            _priceInfoBar.Paint += PaintPriceInfoBar;
            _cardRight.Controls.Add(_priceInfoBar);

            // Bảng định lượng
            int kpiH = 84;
            int kpiY = cardH - 16 - kpiH;
            int gridY = 160;
            int gridH = kpiY - 12 - gridY;

            var gridBox = new RoundedPanel {
                Bounds = new Rectangle(pad, gridY, innerW, gridH),
                Radius = 10,
                FillColor = Color.White,
                BorderColor = CardBorder,
                Padding = new Padding(1, 1, 1, 4)
            };
            dgvDinhLuong.Dock = DockStyle.Fill;
            gridBox.Controls.Add(dgvDinhLuong);
            _cardRight.Controls.Add(gridBox);

            // 4 thẻ chỉ số cuối bảng
            int kpiGap = 10;
            int kpiW = (innerW - kpiGap * 3) / 4;
            _kpiGiaBan = new CogsMetricCard("GIÁ BÁN") {
                Bounds = new Rectangle(pad, kpiY, kpiW, kpiH)
            };
            _kpiGiaVon = new CogsMetricCard("GIÁ VỐN (COGS)") {
                Bounds = new Rectangle(pad + (kpiW + kpiGap), kpiY, kpiW, kpiH)
            };
            _kpiFoodCost = new CogsMetricCard("TỶ LỆ FOOD COST") {
                Bounds = new Rectangle(pad + (kpiW + kpiGap) * 2, kpiY, kpiW, kpiH),
                ShowProgressBar = true
            };
            _kpiLoiNhuan = new CogsMetricCard("LỢI NHUẬN GỘP") {
                Bounds = new Rectangle(pad + (kpiW + kpiGap) * 3, kpiY, innerW - (kpiW + kpiGap) * 3, kpiH)
            };
            _cardRight.Controls.AddRange(new Control[] { _kpiGiaBan, _kpiGiaVon, _kpiFoodCost, _kpiLoiNhuan });
        }

        private Panel CreateUnitQuantityBox(int x, int y, int w, int h) {
            int unitW = 38;
            var box = new Panel {
                Bounds = new Rectangle(x, y, w, h),
                BackColor = Color.Transparent,
                Cursor = Cursors.IBeam,
                Tag = UiStyler.NoStyleTag
            };
            SkinUtil.EnableDoubleBuffer(box);

            numSoLuongCan.Tag = UiStyler.NoStyleTag;
            numSoLuongCan.BorderStyle = BorderStyle.None;
            numSoLuongCan.BackColor = Color.White;
            numSoLuongCan.ForeColor = ThemeManager.Ink;
            numSoLuongCan.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
            HideUpDownSpinner(numSoLuongCan);
            int numH = numSoLuongCan.PreferredHeight;
            numSoLuongCan.SetBounds(8, (h - numH) / 2 + 1, w - unitW - 14, numH);
            box.Controls.Add(numSoLuongCan);

            numSoLuongCan.Enter += (s, e) => box.Invalidate();
            numSoLuongCan.Leave += (s, e) => box.Invalidate();
            lblDvtInfo.TextChanged += (s, e) => box.Invalidate();
            box.Click += (s, e) => numSoLuongCan.Focus();

            box.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rc = new RectangleF(0.5f, 0.5f, box.Width - 1.5f, box.Height - 1.5f);
                float radius = Math.Min(9f, rc.Height / 2f);

                using (var path = SkinUtil.Round(rc, radius)) {
                    using (var br = new SolidBrush(Color.White))
                        g.FillPath(br, path);

                    // Nền xám nhạt cho ô ĐVT bên phải
                    var oldClip = g.Clip;
                    g.SetClip(path, CombineMode.Intersect);
                    var unitRect = new Rectangle(box.Width - unitW, 0, unitW, box.Height);
                    using (var brUnit = new SolidBrush(UnitBoxBg))
                        g.FillRectangle(brUnit, unitRect);
                    g.Clip = oldClip;

                    using (var penDiv = new Pen(FieldBorder, 1f))
                        g.DrawLine(penDiv, box.Width - unitW, 1, box.Width - unitW, box.Height - 2);

                    bool focused = numSoLuongCan.Focused;
                    using (var pen = new Pen(focused ? ThemeManager.Primary : FieldBorder, focused ? 1.6f : 1f))
                        g.DrawPath(pen, path);
                }

                string unit = string.IsNullOrWhiteSpace(lblDvtInfo.Text) ? "đv" : lblDvtInfo.Text.Trim();
                var unitTextRect = new Rectangle(box.Width - unitW + 2, 0, unitW - 4, box.Height);
                using (var fUnit = new Font(ThemeManager.FontFamily, 8.5F))
                    TextRenderer.DrawText(g, unit, fUnit, unitTextRect, ThemeManager.Ink2,
                        TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            };

            return box;
        }

        private static void HideUpDownSpinner(NumericUpDown num) {
            if (num.Controls.Count > 0) {
                num.Controls[0].Visible = false;
            }
            Action fit = () => {
                if (num.Controls.Count > 1) {
                    num.Controls[1].Width = Math.Max(10, num.Width - 4);
                }
            };
            num.Resize += (s, e) => fit();
            num.Layout += (s, e) => fit();
            fit();
        }

        /// <summary>
        /// Đọc giá trị số đang hiển thị trên NumericUpDown từ Text thay vì .Value
        /// để tránh WinForms gọi ValidateEditText() làm nhảy con trỏ khi người dùng đang gõ.
        /// </summary>
        private static decimal GetDisplayedDecimal(NumericUpDown num) {
            if (num == null) return 0m;
            string raw = num.Text?.Trim();
            if (string.IsNullOrEmpty(raw)) return 0m;

            decimal val;
            bool parsed;
            if (num.DecimalPlaces == 0) {
                const NumberStyles intStyle = NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign;
                parsed = decimal.TryParse(raw, intStyle, CultureInfo.CurrentCulture, out val)
                      || decimal.TryParse(raw, intStyle, CultureInfo.InvariantCulture, out val);
            } else {
                parsed = decimal.TryParse(raw, NumberStyles.Number, CultureInfo.CurrentCulture, out val)
                      || decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out val);
            }

            if (!parsed) return 0m;
            if (val < num.Minimum) return num.Minimum;
            if (val > num.Maximum) return num.Maximum;
            return val;
        }

        /// <summary>Tự động bôi đen toàn bộ giá trị khi focus (Tab hoặc click lần đầu) để gõ đè nhanh.</summary>
        private static void EnableSelectAllOnFocus(NumericUpDown num) {
            if (num == null) return;
            bool selectAllOnMouseUp = false;
            num.Enter += (s, e) => {
                num.Select(0, num.Text.Length);
                selectAllOnMouseUp = Control.MouseButtons == MouseButtons.Left;
            };
            num.Leave += (s, e) => selectAllOnMouseUp = false;
            if (num.Controls.Count > 1) {
                num.Controls[1].MouseUp += (s, e) => {
                    if (selectAllOnMouseUp) {
                        selectAllOnMouseUp = false;
                        if (num.Controls[1] is TextBoxBase tb && tb.SelectionLength == 0) {
                            num.Select(0, num.Text.Length);
                        }
                    }
                };
            }
        }

        private static void AddSectionHeader(Control parent, string stepNumber, string title, int x, int y) {
            var p = new Panel {
                Bounds = new Rectangle(x, y, parent.Width - x * 2, 26),
                BackColor = Color.Transparent,
                Tag = UiStyler.NoStyleTag
            };
            SkinUtil.EnableDoubleBuffer(p);
            p.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var badgeRect = new Rectangle(0, 2, 22, 22);
                using (var br = new SolidBrush(ThemeManager.Primary))
                    g.FillEllipse(br, badgeRect);
                using (var fNum = new Font(ThemeManager.FontFamily, 8.5F, FontStyle.Bold))
                    TextRenderer.DrawText(g, stepNumber, fNum, badgeRect, Color.White,
                        TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                using (var fTitle = new Font(ThemeManager.FontFamily, 10.5F, FontStyle.Bold))
                    TextRenderer.DrawText(g, title, fTitle, new Point(30, 2), ThemeManager.Ink, TF);
            };
            parent.Controls.Add(p);
        }

        private static void AddFieldLabel(Control parent, string text, bool required, int x, int y) {
            var p = new Panel {
                Location = new Point(x, y),
                Size = new Size(200, 18),
                BackColor = Color.Transparent,
                Tag = UiStyler.NoStyleTag
            };
            p.Paint += (s, e) => {
                using (var f = new Font(ThemeManager.FontFamily, 8.5F, FontStyle.Bold)) {
                    var sz = TextRenderer.MeasureText(e.Graphics, text, f, Size.Empty, TF);
                    TextRenderer.DrawText(e.Graphics, text, f, new Point(0, 0), ThemeManager.Ink2, TF);
                    if (required) {
                        TextRenderer.DrawText(e.Graphics, " *", f, new Point(sz.Width, 0), ThemeManager.Red, TF);
                    }
                }
            };
            parent.Controls.Add(p);
        }

        private void PaintStatusCard(object sender, PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool active = chkTrangThai.Checked;

            Color fill = active ? StatusGreenFill : ThemeManager.Surface2;
            Color border = active ? StatusGreenBorder : CardBorder;
            Color titleColor = active ? StatusGreenInk : ThemeManager.Ink2;
            Color subColor = active ? StatusGreenSub : ThemeManager.Muted;

            var rc = new RectangleF(0.5f, 0.5f, _statusCard.Width - 1.5f, _statusCard.Height - 1.5f);
            using (var path = SkinUtil.Round(rc, 10f)) {
                using (var br = new SolidBrush(fill)) g.FillPath(br, path);
                using (var pen = new Pen(border, 1f)) g.DrawPath(pen, path);
            }

            // Ô checkbox bo góc bên trái
            var chkRect = new Rectangle(14, (_statusCard.Height - 18) / 2, 18, 18);
            using (var chkPath = SkinUtil.Round(chkRect, 4f)) {
                if (active) {
                    using (var br = new SolidBrush(ThemeManager.Green)) g.FillPath(br, chkPath);
                    using (var pen = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) {
                        g.DrawLines(pen, new[] {
                            new PointF(chkRect.X + 4.2f, chkRect.Y + 9.2f),
                            new PointF(chkRect.X + 7.8f, chkRect.Y + 12.8f),
                            new PointF(chkRect.X + 13.8f, chkRect.Y + 5.8f)
                        });
                    }
                } else {
                    using (var br = new SolidBrush(Color.White)) g.FillPath(br, chkPath);
                    using (var pen = new Pen(FieldBorder, 1.2f)) g.DrawPath(pen, chkPath);
                }
            }

            string line1 = active ? "Đang kinh doanh trên menu" : "Ngừng kinh doanh trên menu";
            string line2 = active ? "Bỏ chọn để ẩn món khỏi màn hình bán hàng" : "Đánh dấu chọn để mở bán lại trên màn hình bán hàng";

            using (var f1 = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold))
            using (var f2 = new Font(ThemeManager.FontFamily, 8F)) {
                TextRenderer.DrawText(g, line1, f1, new Point(42, 9), titleColor, TF);
                TextRenderer.DrawText(g, line2, f2, new Point(42, 28), subColor, TF);
            }
        }

        private void PaintPriceInfoBar(object sender, PaintEventArgs e) {
            var g = e.Graphics;
            g.Clear(Color.White);

            var nl = cboNguyenLieu.SelectedItem as NguyenLieuDto;
            string dvt = nl?.DonViTinh ?? "kg";
            decimal giaNhap = nl?.GiaNhapGanNhat ?? 0m;
            decimal thanhTien = Math.Round(GetDisplayedDecimal(numSoLuongCan) * giaNhap, 0);

            string p1 = "Giá nhập hiện tại: ";
            string v1 = $"{giaNhap:N0} đ/{dvt}";
            string p2 = "  ·  Thành tiền dự kiến: ";
            string v2 = $"{thanhTien:N0} đ";

            using (var fReg = new Font(ThemeManager.FontFamily, 8.5F, FontStyle.Regular))
            using (var fBold = new Font(ThemeManager.FontFamily, 8.5F, FontStyle.Bold)) {
                int x = 0;
                int y = 2;
                TextRenderer.DrawText(g, p1, fReg, new Point(x, y), ThemeManager.Muted, TF);
                x += TextRenderer.MeasureText(g, p1, fReg, Size.Empty, TF).Width;

                TextRenderer.DrawText(g, v1, fBold, new Point(x, y), ThemeManager.Ink, TF);
                x += TextRenderer.MeasureText(g, v1, fBold, Size.Empty, TF).Width;

                TextRenderer.DrawText(g, p2, fReg, new Point(x, y), ThemeManager.Muted, TF);
                x += TextRenderer.MeasureText(g, p2, fReg, Size.Empty, TF).Width;

                TextRenderer.DrawText(g, v2, fBold, new Point(x, y), ThemeManager.Ink, TF);
            }
        }

        // ───────────────────────────── Bảng định lượng (BOM) ─────────────────────────────

        private void SetupDinhLuongGrid() {
            UiStyler.EnableDoubleBuffered(dgvDinhLuong);

            dgvDinhLuong.AutoGenerateColumns = false;
            dgvDinhLuong.Columns.Clear();
            dgvDinhLuong.AllowUserToAddRows = false;
            dgvDinhLuong.AllowUserToDeleteRows = false;
            dgvDinhLuong.AllowUserToResizeRows = false;
            dgvDinhLuong.AllowUserToResizeColumns = false;
            dgvDinhLuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDinhLuong.BackgroundColor = Color.White;
            dgvDinhLuong.BorderStyle = BorderStyle.None;
            dgvDinhLuong.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDinhLuong.GridColor = ThemeManager.Line;
            dgvDinhLuong.RowHeadersVisible = false;
            dgvDinhLuong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDinhLuong.MultiSelect = false;
            dgvDinhLuong.EditMode = DataGridViewEditMode.EditOnEnter;

            dgvDinhLuong.CellPainting += OnDinhLuongCellPainting;
            UiStyler.StyleGrid(dgvDinhLuong);
            dgvDinhLuong.ColumnHeadersHeight = 36;
            dgvDinhLuong.RowTemplate.Height = 46;
            dgvDinhLuong.DefaultCellStyle.SelectionBackColor = RowSelBg;
            dgvDinhLuong.DefaultCellStyle.SelectionForeColor = ThemeManager.Ink;
            dgvDinhLuong.AlternatingRowsDefaultCellStyle.SelectionBackColor = RowSelBg;
            dgvDinhLuong.AlternatingRowsDefaultCellStyle.SelectionForeColor = ThemeManager.Ink;

            var left = DataGridViewContentAlignment.MiddleLeft;
            var center = DataGridViewContentAlignment.MiddleCenter;
            var right = DataGridViewContentAlignment.MiddleRight;

            dgvDinhLuong.Columns.Add(CreateCol("colStt", "#", 7, center, true));
            dgvDinhLuong.Columns.Add(CreateCol("colTenNL", "NGUYÊN LIỆU", 33, left, true, "TenNguyenLieu"));
            dgvDinhLuong.Columns.Add(CreateCol("colSoLuong", "ĐỊNH LƯỢNG", 17, right, false, "SoLuongCan", "0.00"));
            dgvDinhLuong.Columns.Add(CreateCol("colDvt", "ĐVT", 10, center, true, "DonViTinh"));
            dgvDinhLuong.Columns.Add(CreateCol("colGiaNhap", "GIÁ NHẬP", 18, right, true, "GiaNhapGanNhat", "N0"));
            dgvDinhLuong.Columns.Add(CreateCol("colThanhTien", "THÀNH TIỀN", 18, right, true, "ThanhTienGiaVon", "N0"));
            dgvDinhLuong.Columns.Add(CreateCol("colXoa", "", 9, center, true));

            dgvDinhLuong.DataSource = _dinhLuongList;
            dgvDinhLuong.CellClick += dgvDinhLuong_CellClick;
            dgvDinhLuong.CellMouseMove += (s, e) => {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvDinhLuong.Columns[e.ColumnIndex].Name == "colXoa")
                    dgvDinhLuong.Cursor = Cursors.Hand;
                else
                    dgvDinhLuong.Cursor = Cursors.Default;
            };
            dgvDinhLuong.MouseLeave += (s, e) => dgvDinhLuong.Cursor = Cursors.Default;

            dgvDinhLuong.CellValidating += (s, e) => {
                if (e.RowIndex < 0 || !dgvDinhLuong.IsCurrentCellInEditMode) return;
                if (dgvDinhLuong.Columns[e.ColumnIndex].Name != "colSoLuong") return;
                string raw = Convert.ToString(e.FormattedValue)?.Trim();
                if (!TryParseSoLuong(raw, out _)) {
                    MessageBox.Show("Định lượng nguyên liệu phải là số lớn hơn 0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            };
            dgvDinhLuong.CellParsing += (s, e) => {
                if (e.RowIndex < 0 || dgvDinhLuong.Columns[e.ColumnIndex].Name != "colSoLuong") return;
                string raw = Convert.ToString(e.Value)?.Trim();
                if (TryParseSoLuong(raw, out var val)) {
                    e.Value = val;
                    e.ParsingApplied = true;
                }
            };
            // Ô định lượng: số tròn hiện số nguyên (15), có phần lẻ thì 2 chữ số thập phân (0,50)
            dgvDinhLuong.CellFormatting += (s, e) => {
                if (e.RowIndex < 0 || !(e.Value is decimal v) || dgvDinhLuong.Columns[e.ColumnIndex].Name != "colSoLuong") return;
                e.Value = DonViTinhHelper.HienThi(v);
                e.FormattingApplied = true;
            };
            dgvDinhLuong.EditingControlShowing += (s, e) => {
                if (e.Control is TextBox tb) {
                    tb.BackColor = Color.White;
                    tb.ForeColor = ThemeManager.Ink;
                    tb.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
                    var cell = dgvDinhLuong.CurrentCell;
                    if (cell != null && cell.RowIndex >= 0 && cell.RowIndex < _dinhLuongList.Count &&
                        dgvDinhLuong.Columns[cell.ColumnIndex].Name == "colSoLuong") {
                        tb.Text = _dinhLuongList[cell.RowIndex].SoLuongCan.ToString("0.##", CultureInfo.CurrentCulture);
                        tb.SelectAll();
                    }
                }
            };
            dgvDinhLuong.CellEndEdit += (s, e) => {
                if (e.RowIndex >= 0 && e.RowIndex < _dinhLuongList.Count) {
                    var item = _dinhLuongList[e.RowIndex];
                    if (item.SoLuongCan <= 0) item.SoLuongCan = 0.01m;
                    item.ThanhTienGiaVon = item.SoLuongCan * item.GiaNhapGanNhat;
                    dgvDinhLuong.InvalidateRow(e.RowIndex);
                    RecalculateCogs();
                }
            };
            dgvDinhLuong.DataError += (s, e) => {
                e.ThrowException = false;
                MessageBox.Show("Định lượng nguyên liệu phải là số lớn hơn 0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            dgvDinhLuong.Paint += (s, e) => {
                if (_dinhLuongList.Count == 0) {
                    var rc = new Rectangle(0, dgvDinhLuong.ColumnHeadersHeight, dgvDinhLuong.Width, Math.Max(40, dgvDinhLuong.Height - dgvDinhLuong.ColumnHeadersHeight));
                    using (var f = new Font(ThemeManager.FontFamily, 9F))
                        TextRenderer.DrawText(e.Graphics, "Chưa có nguyên vật liệu nào trong công thức. Chọn nguyên liệu ở trên và nhấn \"Thêm vào công thức\".",
                            f, rc, ThemeManager.Muted, TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            };

            _dinhLuongList.ListChanged += (s, e) => {
                dgvDinhLuong.Invalidate();
                RecalculateCogs();
            };
        }

        private static DataGridViewTextBoxColumn CreateCol(string name, string header, float weight, DataGridViewContentAlignment align, bool readOnly, string prop = null, string format = null) {
            var c = new DataGridViewTextBoxColumn {
                Name = name,
                HeaderText = header,
                FillWeight = weight,
                ReadOnly = readOnly,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                MinimumWidth = 32
            };
            if (prop != null) c.DataPropertyName = prop;
            if (format != null) c.DefaultCellStyle.Format = format;
            c.DefaultCellStyle.Alignment = align;
            c.HeaderCell.Style.Alignment = align;
            return c;
        }

        private void OnDinhLuongCellPainting(object sender, DataGridViewCellPaintingEventArgs e) {
            if (e.ColumnIndex < 0) return;
            string col = dgvDinhLuong.Columns[e.ColumnIndex].Name;
            // DrawInputBox bật AntiAlias trên Graphics dùng chung → các ô vẽ sau bị viền mờ/vệt tối ở mép.
            e.Graphics.SmoothingMode = SmoothingMode.None;

            // Header
            if (e.RowIndex == -1) {
                var r = e.CellBounds;
                using (var br = new SolidBrush(ThemeManager.Surface2))
                    e.Graphics.FillRectangle(br, r);
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);

                var al = dgvDinhLuong.Columns[e.ColumnIndex].HeaderCell.Style.Alignment;
                var tr = new Rectangle(r.X + 8, r.Y, Math.Max(0, r.Width - 16), r.Height);
                string title = (dgvDinhLuong.Columns[e.ColumnIndex].HeaderText ?? "").ToUpper();
                using (var f = new Font(ThemeManager.FontFamily, 7.5F, FontStyle.Bold))
                    TextRenderer.DrawText(e.Graphics, title, f, tr, ThemeManager.Muted, TF | AlignFlag(al) | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                e.Handled = true;
                return;
            }

            if (e.RowIndex < 0 || e.RowIndex >= _dinhLuongList.Count) return;
            var item = _dinhLuongList[e.RowIndex];
            if (item == null) return;

            var b = e.CellBounds;
            bool sel = (e.State & DataGridViewElementStates.Selected) != 0;
            Color bg = sel ? RowSelBg : Color.White;
            using (var br = new SolidBrush(bg)) e.Graphics.FillRectangle(br, b);
            using (var pen = new Pen(ThemeManager.Line)) e.Graphics.DrawLine(pen, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            var padRect = new Rectangle(b.X + 8, b.Y, Math.Max(0, b.Width - 16), b.Height);

            if (col == "colStt") {
                using (var f = new Font(ThemeManager.FontFamily, 9F))
                    TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), f, b, ThemeManager.Muted,
                        TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            } else if (col == "colTenNL") {
                using (var f = new Font("Segoe UI Semibold", 9.25F))
                    TextRenderer.DrawText(e.Graphics, item.TenNguyenLieu ?? "", f, padRect, ThemeManager.Ink,
                        TF | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            } else if (col == "colSoLuong") {
                int boxW = Math.Min(76, Math.Max(40, b.Width - 12));
                int boxH = 30;
                var box = new Rectangle(b.Right - boxW - 6, b.Y + (b.Height - boxH) / 2, boxW, boxH);
                DrawInputBox(e.Graphics, box, sel);
                var inner = new Rectangle(box.X + 6, box.Y, Math.Max(0, box.Width - 14), box.Height);
                using (var f = new Font(ThemeManager.FontFamily, 9.25F, FontStyle.Bold))
                    TextRenderer.DrawText(e.Graphics, DonViTinhHelper.HienThi(item.SoLuongCan), f, inner, ThemeManager.Ink,
                        TF | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            } else if (col == "colDvt") {
                using (var f = new Font(ThemeManager.FontFamily, 9F))
                    TextRenderer.DrawText(e.Graphics, item.DonViTinh ?? "", f, b, ThemeManager.Ink2,
                        TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            } else if (col == "colGiaNhap") {
                using (var f = new Font(ThemeManager.FontFamily, 9F))
                    TextRenderer.DrawText(e.Graphics, $"{item.GiaNhapGanNhat:N0} đ", f, padRect, ThemeManager.Ink2,
                        TF | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            } else if (col == "colThanhTien") {
                using (var f = new Font(ThemeManager.FontFamily, 9.25F, FontStyle.Bold))
                    TextRenderer.DrawText(e.Graphics, $"{item.ThanhTienGiaVon:N0} đ", f, padRect, ThemeManager.Ink,
                        TF | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            } else if (col == "colXoa") {
                using (var f = new Font(ThemeManager.FontFamily, 8.75F, FontStyle.Bold))
                    TextRenderer.DrawText(e.Graphics, "Xóa", f, b, ThemeManager.Red,
                        TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            e.Handled = true;
        }

        private static void DrawInputBox(Graphics g, Rectangle r, bool activeRow) {
            var oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = SkinUtil.Round(new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1f, r.Height - 1f), 6f)) {
                using (var br = new SolidBrush(Color.White)) g.FillPath(br, path);
                using (var pen = new Pen(activeRow ? Color.FromArgb(228, 212, 196) : FieldBorder)) g.DrawPath(pen, path);
            }
            g.SmoothingMode = oldMode;
        }

        private static TextFormatFlags AlignFlag(DataGridViewContentAlignment a) {
            if (a == DataGridViewContentAlignment.MiddleRight || a == DataGridViewContentAlignment.TopRight || a == DataGridViewContentAlignment.BottomRight)
                return TextFormatFlags.Right;
            if (a == DataGridViewContentAlignment.MiddleCenter || a == DataGridViewContentAlignment.TopCenter || a == DataGridViewContentAlignment.BottomCenter)
                return TextFormatFlags.HorizontalCenter;
            return TextFormatFlags.Left;
        }

        // ───────────────────────────── Nghiệp vụ & Sự kiện ─────────────────────────────

        private async Task LoadLoaiMonDropdown(string selectedMa = null) {
            try {
                var loaiMonList = await _loaiMonService.GetAllAsync() ?? new List<LoaiMonDto>();
                cboLoaiMon.DataSource = null;
                cboLoaiMon.DisplayMember = "TenLoaiMon";
                cboLoaiMon.ValueMember = "MaLoaiMon";
                cboLoaiMon.DataSource = loaiMonList;

                if (!string.IsNullOrEmpty(selectedMa)) {
                    cboLoaiMon.SelectedValue = selectedMa;
                } else if (_isEdit && _monAnCurrent != null) {
                    cboLoaiMon.SelectedValue = _monAnCurrent.MaLoaiMon;
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi khi tải danh mục loại món: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnThemLoaiMon_Click(object sender, EventArgs e) {
            using (var form = new LoaiMonForm()) {
                form.ShowDialog(this);
                string current = cboLoaiMon.SelectedValue?.ToString();
                await LoadLoaiMonDropdown(current);
            }
        }

        private async void MonAnDialog_Load(object sender, EventArgs e) {
            try {
                // 1. Tải danh mục loại món
                await LoadLoaiMonDropdown();

                // Tải danh sách tất cả món ăn để kiểm tra trùng tên và trùng công thức
                _allMonAn = await _monAnService.GetAllAsync() ?? new List<MonAnDto>();

                // 2. Tải danh sách nguyên vật liệu kho (chỉ lấy các nguyên liệu Active)
                _allNguyenLieu = await _nguyenLieuService.GetAllAsync("Active") ?? new List<NguyenLieuDto>();
                cboNguyenLieu.DataSource = _allNguyenLieu;
                cboNguyenLieu.DisplayMember = "TenNguyenLieu";
                cboNguyenLieu.ValueMember = "MaNguyenLieu";
                cboNguyenLieu.SelectedIndexChanged += cboNguyenLieu_SelectedIndexChanged;

                if (_allNguyenLieu.Any()) {
                    UpdateNguyenLieuInfo(_allNguyenLieu[0]);
                }

                // 3. Nếu là chế độ chỉnh sửa: Tải chi tiết món ăn và danh sách định lượng (BOM)
                if (_isEdit) {
                    Text = $"Cập nhật món ăn: {_monAnCurrent.TenMonAn} ({_monAnCurrent.MaMonAn})";
                    lblFormTitle.Text = $"Cập nhật món ăn & công thức định lượng";
                    lblFormSub.Text = $"Mã món: {_monAnCurrent.MaMonAn} — Khai báo thông tin món ăn, giá bán và định mức nguyên vật liệu trừ kho mỗi khi bán.";
                    txtTenMon.Text = _monAnCurrent.TenMonAn;
                    numGia.Value = Math.Min(numGia.Maximum, Math.Max(numGia.Minimum, _monAnCurrent.Gia));
                    cboLoaiMon.SelectedValue = _monAnCurrent.MaLoaiMon;
                    chkTrangThai.Checked = _monAnCurrent.TrangThai;
                    txtMoTa.Text = _monAnCurrent.MoTa ?? "";
                    txtHinhAnhUrl.Text = _monAnCurrent.HinhAnhUrl ?? "";

                    var detail = await _monAnService.GetByIdAsync(_monAnCurrent.MaMonAn);
                    if (detail != null && detail.DinhLuong != null && detail.DinhLuong.Any()) {
                        _dinhLuongList.Clear();
                        foreach (var dl in detail.DinhLuong) {
                            dl.ThanhTienGiaVon = dl.SoLuongCan * dl.GiaNhapGanNhat;
                            _dinhLuongList.Add(dl);
                        }
                    }
                } else {
                    Text = "Thêm món ăn mới & thiết lập công thức định lượng (BOM)";
                    lblFormTitle.Text = "Thiết lập món ăn mới & công thức định lượng";
                    lblFormSub.Text = "Khai báo thông tin món ăn, giá bán và định mức nguyên vật liệu trừ kho mỗi khi bán.";
                }

                RecalculateCogs();
            } catch (Exception ex) {
                MessageBox.Show("Lỗi khởi tạo form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboNguyenLieu_SelectedIndexChanged(object sender, EventArgs e) {
            if (cboNguyenLieu.SelectedItem is NguyenLieuDto selectedNl) {
                UpdateNguyenLieuInfo(selectedNl);
            }
        }

        private void UpdateNguyenLieuInfo(NguyenLieuDto nl) {
            if (nl == null) return;
            lblDvtInfo.Text = nl.DonViTinh ?? "đv";
            _unitQtyBox?.Invalidate();
            _priceInfoBar?.Invalidate();
        }

        private void btnThemNL_Click(object sender, EventArgs e) {
            var selectedNl = cboNguyenLieu.SelectedItem as NguyenLieuDto;
            if (selectedNl == null) {
                MessageBox.Show("Vui lòng chọn một nguyên liệu hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numSoLuongCan.Value <= 0) {
                MessageBox.Show("Số lượng định lượng tiêu hao phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = _dinhLuongList.FirstOrDefault(x => x.MaNguyenLieu == selectedNl.MaNguyenLieu);
            if (existing != null) {
                existing.SoLuongCan += numSoLuongCan.Value;
                existing.ThanhTienGiaVon = existing.SoLuongCan * existing.GiaNhapGanNhat;
                _dinhLuongList.ResetBindings();
            } else {
                var newItem = new DinhLuongItemDto {
                    MaNguyenLieu = selectedNl.MaNguyenLieu,
                    TenNguyenLieu = selectedNl.TenNguyenLieu,
                    DonViTinh = selectedNl.DonViTinh,
                    SoLuongCan = numSoLuongCan.Value,
                    GiaNhapGanNhat = selectedNl.GiaNhapGanNhat,
                    ThanhTienGiaVon = numSoLuongCan.Value * selectedNl.GiaNhapGanNhat
                };
                _dinhLuongList.Add(newItem);
            }

            RecalculateCogs();
        }

        private static bool TryParseSoLuong(string raw, out decimal result) {
            result = 0m;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            string s = raw.Trim().Replace(" ", "");
            int lastDot = s.LastIndexOf('.');
            int lastComma = s.LastIndexOf(',');

            if (lastDot >= 0 && lastComma >= 0) {
                char decSep = lastDot > lastComma ? '.' : ',';
                char grpSep = decSep == '.' ? ',' : '.';
                s = s.Replace(grpSep.ToString(), "");
                if (decSep == ',') s = s.Replace(',', '.');
            } else if (lastComma >= 0) {
                s = s.IndexOf(',') == lastComma ? s.Replace(',', '.') : s.Replace(",", "");
            } else if (lastDot >= 0) {
                if (s.IndexOf('.') != lastDot) s = s.Replace(".", "");
            }

            if (!decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var val)) {
                return false;
            }

            val = Math.Round(val, 2, MidpointRounding.AwayFromZero);
            if (val <= 0m) return false;

            result = val;
            return true;
        }

        private void dgvDinhLuong_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string colName = dgvDinhLuong.Columns[e.ColumnIndex].Name;
            if (colName == "colSoLuong") {
                if (!dgvDinhLuong.IsCurrentCellInEditMode) {
                    dgvDinhLuong.CurrentCell = dgvDinhLuong.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    dgvDinhLuong.BeginEdit(true);
                }
                return;
            }
            if (colName == "colXoa") {
                if (e.RowIndex < _dinhLuongList.Count) {
                    var item = _dinhLuongList[e.RowIndex];
                    if (MessageBox.Show($"Bạn có muốn xóa nguyên liệu '{item.TenNguyenLieu}' khỏi công thức định lượng?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                        _dinhLuongList.RemoveAt(e.RowIndex);
                        RecalculateCogs();
                    }
                }
            }
        }

        private void RecalculateCogs() {
            decimal tongGiaVon = _dinhLuongList.Sum(x => x.ThanhTienGiaVon);
            decimal giaBan = GetDisplayedDecimal(numGia);
            decimal loiNhuanGop = giaBan - tongGiaVon;
            decimal tiLeLoiNhuan = giaBan > 0 ? (loiNhuanGop / giaBan) * 100m : 0m;
            decimal tiLeFoodCost = giaBan > 0 ? (tongGiaVon / giaBan) * 100m : 0m;

            // Cập nhật 4 thẻ KPI theo ảnh mẫu
            _kpiGiaBan?.SetData(
                $"{giaBan:N0} đ",
                "Theo thông tin món",
                ThemeManager.Ink,
                ThemeManager.Muted,
                Color.White,
                CardBorder);

            _kpiGiaVon?.SetData(
                $"{tongGiaVon:N0} đ",
                $"{_dinhLuongList.Count} nguyên liệu",
                Color.FromArgb(198, 60, 40),
                ThemeManager.Muted,
                Color.White,
                CardBorder);

            double ratio = giaBan > 0 ? (double)(tongGiaVon / giaBan) : 0.0;
            _kpiFoodCost?.SetData(
                $"{tiLeFoodCost:0.0}%",
                "",
                tiLeFoodCost > 100m ? ThemeManager.Red : ThemeManager.Ink,
                ThemeManager.Muted,
                Color.White,
                CardBorder,
                ratio,
                tiLeFoodCost > 100m ? ThemeManager.Red : ThemeManager.Amber);

            bool isLoss = giaBan > 0 && loiNhuanGop < 0;
            if (isLoss) {
                _kpiLoiNhuan?.SetData(
                    $"{loiNhuanGop:N0} đ",
                    $"Tỷ suất {tiLeLoiNhuan:0.0}% (Cảnh báo lỗ)",
                    ThemeManager.Red,
                    ThemeManager.Red,
                    ThemeManager.RedSoft,
                    Color.FromArgb(245, 198, 203),
                    0,
                    ThemeManager.Red,
                    ThemeManager.Red);
            } else {
                _kpiLoiNhuan?.SetData(
                    $"{loiNhuanGop:N0} đ",
                    $"Tỷ suất {tiLeLoiNhuan:0.0}%",
                    StatusGreenInk,
                    Color.FromArgb(22, 163, 74),
                    StatusGreenFill,
                    StatusGreenBorder,
                    0,
                    ThemeManager.Green,
                    StatusGreenSub);
            }
        }

        private void picHinhAnh_Paint(object sender, PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(1f, 1f, picHinhAnh.Width - 2.5f, picHinhAnh.Height - 2.5f);

            using (var outer = new GraphicsPath()) {
                outer.AddRectangle(new RectangleF(-1, -1, picHinhAnh.Width + 2, picHinhAnh.Height + 2));
                using (var inner = SkinUtil.Round(r, 10f)) outer.AddPath(inner, false);
                using (var br = new SolidBrush(Color.White)) g.FillPath(br, outer);
            }

            using (var path = SkinUtil.Round(r, 10f))
            using (var pen = new Pen(Color.FromArgb(208, 215, 226), 1.2f) { DashStyle = DashStyle.Dash }) {
                g.DrawPath(pen, path);
            }

            if (picHinhAnh.Image == null) {
                bool emptyUrl = string.IsNullOrWhiteSpace(txtHinhAnhUrl.Text);
                string title = emptyUrl ? "Chưa có hình ảnh" : "Không tải được hình ảnh";
                string sub = emptyUrl
                    ? "Dán đường dẫn ảnh vào ô phía trên để xem trước"
                    : "Vui lòng kiểm tra lại đường dẫn ảnh (URL)";

                int midY = picHinhAnh.Height / 2;
                var r1 = new Rectangle(12, midY - 20, picHinhAnh.Width - 24, 20);
                var r2 = new Rectangle(12, midY + 1, picHinhAnh.Width - 24, 18);

                using (var fTitle = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold))
                using (var fSub = new Font(ThemeManager.FontFamily, 8.25F, FontStyle.Regular)) {
                    TextRenderer.DrawText(g, title, fTitle, r1, ThemeManager.Ink2,
                        TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, sub, fSub, r2, ThemeManager.Muted,
                        TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }

        private void txtHinhAnhUrl_TextChanged(object sender, EventArgs e) {
            LoadImagePreview(txtHinhAnhUrl.Text.Trim());
        }

        private void LoadImagePreview(string url) {
            if (string.IsNullOrWhiteSpace(url)) {
                picHinhAnh.ImageLocation = null;
                picHinhAnh.Image = null;
                picHinhAnh.Invalidate();
                return;
            }

            try {
                if (Uri.TryCreate(url, UriKind.Absolute, out var uriResult) &&
                    (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps)) {
                    picHinhAnh.WaitOnLoad = false;
                    picHinhAnh.ImageLocation = url;
                } else if (File.Exists(url)) {
                    picHinhAnh.Image = Image.FromFile(url);
                } else {
                    picHinhAnh.ImageLocation = null;
                    picHinhAnh.Image = null;
                    picHinhAnh.Invalidate();
                }
            } catch {
                picHinhAnh.ImageLocation = null;
                picHinhAnh.Image = null;
                picHinhAnh.Invalidate();
            }
        }

        private async void btnLuu_Click(object sender, EventArgs e) {
            dgvDinhLuong.EndEdit();

            // 1. Kiểm tra thông tin cơ bản
            if (string.IsNullOrWhiteSpace(txtTenMon.Text)) {
                MessageBox.Show("Vui lòng nhập tên món ăn.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return;
            }

            if (cboLoaiMon.SelectedValue == null) {
                MessageBox.Show("Vui lòng chọn loại món ăn.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLoaiMon.Focus();
                return;
            }

            if (numGia.Value <= 0) {
                MessageBox.Show("Đơn giá món ăn phải lớn hơn 0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numGia.Focus();
                return;
            }

            // 2. RÀNG BUỘC NGHIỆP VỤ BẮT BUỘC: Món ăn phải có ít nhất 1 nguyên liệu định lượng
            if (_dinhLuongList.Count == 0) {
                MessageBox.Show("Món ăn bắt buộc phải có ít nhất 1 nguyên vật liệu trong công thức định lượng (BOM)!\nVui lòng chọn nguyên liệu và nhấn 'Thêm vào công thức'.", "Thiếu định lượng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNguyenLieu.Focus();
                return;
            }

            // Cập nhật danh sách món ăn mới nhất từ máy chủ
            try {
                var freshList = await _monAnService.GetAllAsync();
                if (freshList != null && freshList.Any()) {
                    _allMonAn = freshList;
                }
            } catch { }

            // Kiểm tra trùng tên món ăn
            string tenMonMoi = txtTenMon.Text.Trim();
            bool isDuplicateName = _allMonAn.Any(m =>
                (!_isEdit || !string.Equals(m.MaMonAn, _monAnCurrent.MaMonAn, StringComparison.OrdinalIgnoreCase)) &&
                string.Equals(m.TenMonAn?.Trim(), tenMonMoi, StringComparison.OrdinalIgnoreCase));

            if (isDuplicateName) {
                MessageBox.Show("món đã có, vui lòng nhập tên mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return;
            }

            // Kiểm tra trùng công thức định lượng
            var currentRecipe = _dinhLuongList
                .GroupBy(d => d.MaNguyenLieu.Trim())
                .Select(g => new { MaNguyenLieu = g.Key, SoLuongCan = g.Sum(x => x.SoLuongCan) })
                .ToList();

            bool isDuplicateRecipe = _allMonAn.Any(m => {
                if (_isEdit && string.Equals(m.MaMonAn, _monAnCurrent.MaMonAn, StringComparison.OrdinalIgnoreCase)) return false;
                if (m.DinhLuong == null || !m.DinhLuong.Any()) return false;

                var otherRecipe = m.DinhLuong
                    .GroupBy(d => d.MaNguyenLieu.Trim())
                    .Select(g => new { MaNguyenLieu = g.Key, SoLuongCan = g.Sum(x => x.SoLuongCan) })
                    .ToList();

                if (otherRecipe.Count != currentRecipe.Count) return false;

                return currentRecipe.All(cur => otherRecipe.Any(oth =>
                    string.Equals(oth.MaNguyenLieu, cur.MaNguyenLieu, StringComparison.OrdinalIgnoreCase) &&
                    oth.SoLuongCan == cur.SoLuongCan));
            });

            if (isDuplicateRecipe) {
                MessageBox.Show("công thức đã tồn tại trong món khác, vui lòng chọn công thức khác", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra lợi nhuận gộp âm
            decimal tongGiaVon = _dinhLuongList.Sum(x => x.ThanhTienGiaVon);
            decimal giaBan = numGia.Value;
            decimal loiNhuanGop = giaBan - tongGiaVon;

            if (loiNhuanGop < 0) {
                var confirmResult = MessageBox.Show(
                    "Món ăn được sửa/thêm sẽ gây thu lỗ cho quán",
                    "Cảnh báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult != DialogResult.Yes) {
                    return;
                }
            }

            var monAnSave = new MonAnDto {
                TenMonAn = txtTenMon.Text.Trim(),
                Gia = numGia.Value,
                MaLoaiMon = cboLoaiMon.SelectedValue?.ToString(),
                MoTa = txtMoTa.Text.Trim(),
                TrangThaiRaw = chkTrangThai.Checked ? "InStock" : "Discontinued",
                HinhAnhUrl = txtHinhAnhUrl.Text.Trim(),
                DinhLuong = _dinhLuongList.ToList()
            };

            btnLuu.Enabled = false;
            btnLuu.Text = "Đang lưu...";

            try {
                (bool Success, string Message) result;
                if (_isEdit) {
                    monAnSave.MaMonAn = _monAnCurrent.MaMonAn;
                    result = await _monAnService.UpdateAsync(monAnSave.MaMonAn, monAnSave);
                } else {
                    result = await _monAnService.CreateAsync(monAnSave);
                }

                if (result.Success) {
                    MessageBox.Show(result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                } else {
                    MessageBox.Show(result.Message, "Lỗi từ máy chủ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } finally {
                btnLuu.Enabled = true;
                btnLuu.Text = "Lưu món ăn";
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // ───────────────────────────── Control phụ trợ ─────────────────────────────

        /// <summary>Thẻ chỉ số COGS ở chân cột phải (Giá bán, Giá vốn, Tỷ lệ Food Cost, Lợi nhuận gộp).</summary>
        private class CogsMetricCard : Control {
            private readonly string _caption;
            private string _valueText = "0 đ";
            private string _subText = "";
            private Color _captionColor = ThemeManager.Muted;
            private Color _valueColor = ThemeManager.Ink;
            private Color _subColor = ThemeManager.Muted;
            private Color _fill = Color.White;
            private Color _border = CardBorder;
            private double _ratio;
            private Color _barColor = ThemeManager.Amber;

            public bool ShowProgressBar { get; set; }

            public CogsMetricCard(string caption) {
                _caption = caption;
                Tag = UiStyler.NoStyleTag;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            public void SetData(string valueText, string subText, Color valueColor, Color subColor, Color fill, Color border,
                                double ratio = 0, Color? barColor = null, Color? captionColor = null) {
                _valueText = valueText ?? "";
                _subText = subText ?? "";
                _valueColor = valueColor;
                _subColor = subColor;
                _fill = fill;
                _border = border;
                _ratio = ratio;
                if (barColor.HasValue) _barColor = barColor.Value;
                _captionColor = captionColor ?? ThemeManager.Muted;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e) {
                var g = e.Graphics;
                g.Clear(Parent?.BackColor ?? Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                var rc = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                using (var path = SkinUtil.Round(rc, 10f)) {
                    using (var br = new SolidBrush(_fill)) g.FillPath(br, path);
                    using (var pen = new Pen(_border, 1f)) g.DrawPath(pen, path);
                }

                const int pad = 12;
                int w = Math.Max(10, Width - pad * 2);

                using (var fCap = new Font(ThemeManager.FontFamily, 7.5F, FontStyle.Bold))
                    TextRenderer.DrawText(g, _caption, fCap, new Rectangle(pad, 10, w, 14), _captionColor, TF | TextFormatFlags.EndEllipsis);

                using (var fVal = new Font(ThemeManager.FontFamily, 13.5F, FontStyle.Bold))
                    TextRenderer.DrawText(g, _valueText, fVal, new Rectangle(pad, 27, w, 28), _valueColor, TF | TextFormatFlags.EndEllipsis);

                if (ShowProgressBar) {
                    var barRect = new Rectangle(pad, 62, w, 6);
                    CrmPaint.Bar(g, barRect, _ratio, _barColor, Color.FromArgb(238, 234, 228));
                } else if (!string.IsNullOrEmpty(_subText)) {
                    using (var fSub = new Font(ThemeManager.FontFamily, 8F, FontStyle.Regular))
                        TextRenderer.DrawText(g, _subText, fSub, new Rectangle(pad, 58, w, 16), _subColor, TF | TextFormatFlags.EndEllipsis);
                }
            }
        }

        /// <summary>Vẽ placeholder nhiều dòng cho TextBox Multiline (do Win32 EM_SETCUEBANNER không hỗ trợ Multiline).</summary>
        private class MultilinePlaceholder : NativeWindow {
            private const int WM_PAINT = 0x000F;
            private readonly TextBox _tb;
            private readonly string _placeholder;

            public static void Attach(TextBox tb, string placeholder) {
                if (tb == null) return;
                new MultilinePlaceholder(tb, placeholder);
            }

            private MultilinePlaceholder(TextBox tb, string placeholder) {
                _tb = tb;
                _placeholder = placeholder;
                if (tb.IsHandleCreated) AssignHandle(tb.Handle);
                tb.HandleCreated += (s, e) => { try { AssignHandle(tb.Handle); } catch { } };
                tb.HandleDestroyed += (s, e) => ReleaseHandle();
                tb.Enter += (s, e) => tb.Invalidate();
                tb.Leave += (s, e) => tb.Invalidate();
                tb.TextChanged += (s, e) => tb.Invalidate();
            }

            protected override void WndProc(ref Message m) {
                base.WndProc(ref m);
                if (m.Msg != WM_PAINT || _tb.IsDisposed) return;
                if (_tb.Focused || !string.IsNullOrEmpty(_tb.Text)) return;
                try {
                    using (var g = Graphics.FromHwnd(Handle)) {
                        var rc = new Rectangle(1, 2, Math.Max(10, _tb.ClientSize.Width - 2), Math.Max(10, _tb.ClientSize.Height - 4));
                        TextRenderer.DrawText(g, _placeholder, _tb.Font, rc, ThemeManager.Muted,
                            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                    }
                } catch { }
            }
        }
    }
}
