using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace RestaurantCRM.App.Controls.BaoCao
{
    // ═══════════════════════════════════════════════════════════════════════
    //  BỘ CONTROL TỰ VẼ CHO TRANG "BÁO CÁO DOANH THU"
    //  Cỡ chữ theo pixel giúp ổn định ở mọi mức DPI (100% – 150%),
    //  hỗ trợ tooltip khi rê chuột vào ô bị cắt chữ hoặc cột biểu đồ.
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>Bảng màu, font và các hàm định dạng dùng chung cho trang báo cáo.</summary>
    public static class BcTheme
    {
        public static readonly Color Brand = Hex("#C2410C");
        public static readonly Color Brand2 = Hex("#EA7A3B");
        public static readonly Color BrandSoft = Hex("#FDEEE4");
        public static readonly Color BrandBorder = Hex("#F7C9AA");
        public static readonly Color Amber = Hex("#E59E2B");
        public static readonly Color AmberSoft = Hex("#FCF1DE");
        public static readonly Color AmberText = Hex("#A16207");
        public static readonly Color Bg = Hex("#FAF6F2");
        public static readonly Color Card = Color.White;
        public static readonly Color Line = Hex("#F0E6DD");
        public static readonly Color Line2 = Hex("#F6EFE9");
        public static readonly Color Text = Hex("#2A1C13");
        public static readonly Color Text2 = Hex("#5C4A3D");
        public static readonly Color Muted = Hex("#9A8677");
        public static readonly Color Axis = Hex("#A8968A");
        public static readonly Color Faded = Hex("#B9A99C");
        public static readonly Color Zero = Hex("#C4B5A9");
        public static readonly Color Green = Hex("#15803D");
        public static readonly Color GreenSoft = Hex("#E7F6EC");
        public static readonly Color Red = Hex("#DC2626");
        public static readonly Color RedSoft = Hex("#FDECEC");
        public static readonly Color HeaderBg = Hex("#FCF9F6");
        public static readonly Color TotalBg = Hex("#FCF6F1");
        public static readonly Color HoverBg = Hex("#FFFAF6");
        public static readonly Color Grid = Hex("#F1E9E2");
        public static readonly Color TagBg = Hex("#F4EEE9");
        public static readonly Color SegBg = Hex("#FBF8F5");
        public static readonly Color MiniBg = Hex("#FAF7F4");
        public static readonly Color Rank3 = Hex("#F5C39F");
        public static readonly Color Rank3Text = Hex("#7C2D12");

        /// <summary>5 sắc độ cam đất cho biểu đồ cột Top 5 (từ đậm nhất ở hạng 1 đến sáng dần ở hạng 5).</summary>
        public static readonly Color[] Top5Colors =
        {
            Hex("#B93A0A"),
            Hex("#CE4C14"),
            Hex("#E06324"),
            Hex("#EC8344"),
            Hex("#F4A26B")
        };

        public static readonly string[] QuarterNames = { "Quý 1", "Quý 2", "Quý 3", "Quý 4" };

        public static readonly CultureInfo Num = CultureInfo.InvariantCulture;
        public const string Minus = "\u2212";
        public const string EnDash = "\u2013";

        private static Color Hex(string h) { return ColorTranslator.FromHtml(h); }

        // ---------- Font (GraphicsUnit.Pixel để kích thước chữ cố định ở mọi mức DPI) ----------
        private static string _family;
        public static string Family
        {
            get
            {
                if (_family != null) return _family;
                _family = "Segoe UI";
                try
                {
                    using (var fc = new InstalledFontCollection())
                    {
                        foreach (var name in new[] { "Be Vietnam Pro", "Inter" })
                        {
                            if (fc.Families.Any(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase)))
                            {
                                _family = name;
                                break;
                            }
                        }
                    }
                }
                catch { }
                return _family;
            }
        }

        private static readonly Dictionary<string, Font> _fonts = new Dictionary<string, Font>();
        public static Font F(float size, FontStyle style = FontStyle.Regular)
        {
            float px = (float)Math.Round(size * 1.22f, 1);
            string key = px.ToString(Num) + "|" + (int)style;
            Font f;
            if (!_fonts.TryGetValue(key, out f))
            {
                f = new Font(Family, px, style, GraphicsUnit.Pixel);
                _fonts[key] = f;
            }
            return f;
        }

        // ---------- Định dạng ----------
        public static string Money(double v) { return Math.Round(v).ToString("#,##0", Num) + " đ"; }
        public static string SignedMoney(double v) { return (v >= 0 ? "+" : Minus) + Money(Math.Abs(v)); }
        public static string Pct(double v) { return v.ToString("0.0", Num) + "%"; }
        public static string SignedPct(double v) { return (v >= 0 ? "+" : Minus) + Pct(Math.Abs(v)); }

        /// <summary>Định dạng triệu đồng gọn cho nhãn lợi nhuận: 4.3 tr, 25 tr.</summary>
        public static string Tr(double v) { return (v / 1e6).ToString("0.##", Num) + " tr"; }

        /// <summary>Định dạng gọn trên đầu cột biểu đồ: 4.26 tr, 806k, 500 đ.</summary>
        public static string MoneyCompact(double v)
        {
            if (Math.Abs(v) < 0.5) return "0";
            if (Math.Abs(v) >= 1e6) return (v / 1e6).ToString("0.00", Num) + " tr";
            if (Math.Abs(v) >= 1e3) return Math.Round(v / 1e3).ToString("0", Num) + "k";
            return Math.Round(v).ToString("0", Num) + " đ";
        }

        /// <summary>Định dạng trục Y cho biểu đồ doanh thu.</summary>
        public static string MoneyAxis(double v, double step = 0)
        {
            if (Math.Abs(v) < 0.5) return "0";
            if (Math.Abs(v) >= 1e6 || step >= 1e6)
            {
                bool needTwoDecimals = step > 0 && Math.Abs((step / 1e6) - Math.Round(step / 1e6)) > 0.001;
                return (v / 1e6).ToString(needTwoDecimals ? "0.00" : "0.##", Num) + " tr";
            }
            if (Math.Abs(v) >= 1e3) return (v / 1e3).ToString("0.#", Num) + "k";
            return Math.Round(v).ToString("0", Num);
        }

        /// <summary>Bỏ emoji / ký hiệu icon dư trong chuỗi lấy từ API.</summary>
        public static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return s ?? "";
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
            {
                if (char.IsSurrogate(c) || c == '\uFE0F' || c == '\u200D') continue;
                if (char.GetUnicodeCategory(c) == UnicodeCategory.OtherSymbol) continue;
                sb.Append(c);
            }
            return sb.ToString().Trim();
        }

        /// <summary>Viết hoa chữ cái đầu: "bán hàng" → "Bán hàng".</summary>
        public static string Cap(string s)
        {
            s = Clean(s);
            if (s.Length == 0) return s;
            return char.ToUpper(s[0], new CultureInfo("vi-VN")) + s.Substring(1);
        }

        /// <summary>Bước chia trục "đẹp" (1, 1.25, 2, 2.5, 5 × 10^k).</summary>
        public static double NiceStep(double max, int ticks)
        {
            if (max <= 0 || double.IsNaN(max)) return 1;
            double raw = max / Math.Max(1, ticks);
            double mag = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            double n = raw / mag;
            double s = n <= 1 ? 1 : n <= 1.25 ? 1.25 : n <= 2 ? 2 : n <= 2.5 ? 2.5 : n <= 5 ? 5 : 10;
            return s * mag;
        }

        // ---------- Vẽ ----------
        public const TextFormatFlags BaseFlags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

        public static GraphicsPath Round(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            float d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
            if (d <= 0.5f) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Hình chữ nhật bo tròn mạnh ở 2 góc trên, bo nhẹ ở 2 góc dưới (cho cột đứng).</summary>
        public static GraphicsPath RoundTop(RectangleF r, float topRad, float botRad = 2f)
        {
            var p = new GraphicsPath();
            float dt = Math.Min(topRad * 2, Math.Min(r.Width, r.Height));
            float db = Math.Min(botRad * 2, Math.Min(r.Width, r.Height));
            if (dt <= 0.5f) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, dt, dt, 180, 90);
            p.AddArc(r.Right - dt, r.Y, dt, dt, 270, 90);
            if (db > 0.5f && r.Height > dt)
            {
                p.AddArc(r.Right - db, r.Bottom - db, db, db, 0, 90);
                p.AddArc(r.X, r.Bottom - db, db, db, 90, 90);
            }
            else
            {
                p.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            }
            p.CloseFigure();
            return p;
        }

        public static void FillRound(Graphics g, RectangleF r, float rad, Color fill, Color? border = null, float borderWidth = 1f)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            using (var path = Round(r, rad))
            {
                using (var br = new SolidBrush(fill)) g.FillPath(br, path);
                if (border.HasValue)
                    using (var pen = new Pen(border.Value, borderWidth)) g.DrawPath(pen, path);
            }
        }

        /// <summary>Bóng đổ mềm rất nhẹ cho tooltip.</summary>
        public static void SoftShadow(Graphics g, RectangleF r, float rad)
        {
            for (int k = 6; k >= 1; k--)
            {
                var rr = new RectangleF(r.X - k, r.Y - k + 4, r.Width + k * 2, r.Height + k * 2);
                using (var path = Round(rr, rad + k))
                using (var br = new SolidBrush(Color.FromArgb(6, 90, 42, 10)))
                    g.FillPath(br, path);
            }
        }

        public static void DrawText(Graphics g, string s, Font f, Rectangle r, Color c, TextFormatFlags extra = TextFormatFlags.Default)
        {
            TextRenderer.DrawText(g, s ?? "", f, r, c, BaseFlags | TextFormatFlags.VerticalCenter | extra);
        }

        public static int Measure(string s, Font f)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            return TextRenderer.MeasureText(s, f, new Size(int.MaxValue, int.MaxValue), BaseFlags).Width;
        }

        /// <summary>Màu nền thực của control cha (bỏ qua nền trong suốt).</summary>
        public static Color BackOf(Control c)
        {
            for (var p = c.Parent; p != null; p = p.Parent)
            {
                var rp = p as RoundedPanel;
                if (rp != null) return rp.FillColor;
                if (p.BackColor.A == 255) return p.BackColor;
            }
            return Bg;
        }
    }

    /// <summary>Control tự vẽ, có double-buffer.</summary>
    public abstract class BcControl : Control
    {
        protected BcControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
            Font = BcTheme.F(9F);
        }

        protected Color Backdrop { get { return BcTheme.BackOf(this); } }

        protected Graphics Prepare(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Backdrop);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            return g;
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  KHUNG (CARD): nền trắng, bo 16px, viền 1px, tiêu đề + dòng phụ
    // ───────────────────────────────────────────────────────────────────────
    public class BcCard : RoundedPanel
    {
        private string _title, _subtitle;
        /// <summary>Khoảng chừa bên phải tiêu đề (để không đè lên badge/segmented góc phải).</summary>
        public int HeaderRightReserve { get; set; }

        public BcCard()
        {
            Radius = 16;
            Shadow = 0;
            FillColor = BcTheme.Card;
            BorderColor = BcTheme.Line;
        }

        public string Title { get { return _title; } set { if (_title == value) return; _title = value; Invalidate(); } }
        public string Subtitle { get { return _subtitle; } set { if (_subtitle == value) return; _subtitle = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (string.IsNullOrEmpty(_title)) return;
            var g = e.Graphics;
            int availW = Math.Max(40, Width - 44 - HeaderRightReserve);
            BcTheme.DrawText(g, _title, BcTheme.F(12F, FontStyle.Bold), new Rectangle(22, 16, availW, 24), BcTheme.Text, TextFormatFlags.EndEllipsis);
            if (!string.IsNullOrEmpty(_subtitle))
                BcTheme.DrawText(g, _subtitle, BcTheme.F(8.75F), new Rectangle(22, 41, availW, 18), BcTheme.Muted, TextFormatFlags.EndEllipsis);
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  NHÃN ĐẾM (PILL BADGE): "24 món", "11 nhân viên"
    // ───────────────────────────────────────────────────────────────────────
    public class BcPillBadge : BcControl
    {
        private string _text = "";

        public BcPillBadge(string text = "")
        {
            Height = 26;
            BadgeText = text;
        }

        public string BadgeText
        {
            get { return _text; }
            set
            {
                _text = value ?? "";
                Width = Math.Max(52, BcTheme.Measure(_text, BcTheme.F(8.5F, FontStyle.Bold)) + 22);
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            BcTheme.FillRound(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), (Height - 1) / 2f, BcTheme.BrandSoft);
            BcTheme.DrawText(g, _text, BcTheme.F(8.5F, FontStyle.Bold), ClientRectangle, BcTheme.Brand, TextFormatFlags.HorizontalCenter);
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  THANH TAB: tab đang chọn nền brand, chữ trắng
    // ───────────────────────────────────────────────────────────────────────
    public class BcTabBar : BcControl
    {
        private string[] _items = new string[0];
        private Rectangle[] _rects = new Rectangle[0];
        private int _sel, _hover = -1;

        public event EventHandler SelectedIndexChanged;

        public BcTabBar() { Height = 50; Cursor = Cursors.Hand; }

        public string[] Items { get { return _items; } set { _items = value ?? new string[0]; Invalidate(); } }

        public int SelectedIndex
        {
            get { return _sel; }
            set
            {
                if (value == _sel || value < 0 || value >= _items.Length) return;
                _sel = value;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void Calc()
        {
            var f = BcTheme.F(10F, FontStyle.Bold);
            _rects = new Rectangle[_items.Length];
            int x = 6;
            for (int i = 0; i < _items.Length; i++)
            {
                int w = BcTheme.Measure(_items[i], f) + 40;
                _rects[i] = new Rectangle(x, 6, w, Height - 12);
                x += w + 4;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            BcTheme.FillRound(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 14, BcTheme.Card, BcTheme.Line);
            Calc();
            var f = BcTheme.F(10F, FontStyle.Bold);
            for (int i = 0; i < _items.Length; i++)
            {
                var r = _rects[i];
                Color fc = BcTheme.Text2;
                if (i == _sel) { BcTheme.FillRound(g, r, 10, BcTheme.Brand); fc = Color.White; }
                else if (i == _hover) BcTheme.FillRound(g, r, 10, BcTheme.SegBg);
                BcTheme.DrawText(g, _items[i], f, r, fc, TextFormatFlags.HorizontalCenter);
            }
        }

        private int Hit(Point p) { for (int i = 0; i < _rects.Length; i++) if (_rects[i].Contains(p)) return i; return -1; }
        protected override void OnMouseMove(MouseEventArgs e) { int h = Hit(e.Location); if (h != _hover) { _hover = h; Invalidate(); } base.OnMouseMove(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = -1; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseClick(MouseEventArgs e) { int h = Hit(e.Location); if (h >= 0) SelectedIndex = h; base.OnMouseClick(e); }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  NÚT CHUYỂN (SEGMENTED): "Quý 1 | Quý 2 | Quý 3 | Quý 4"
    // ───────────────────────────────────────────────────────────────────────
    public class BcSegmented : BcControl
    {
        private string[] _items = new string[0];
        private Rectangle[] _rects = new Rectangle[0];
        private int _sel, _hover = -1;

        public event EventHandler SelectedIndexChanged;

        public BcSegmented(params string[] items)
        {
            Height = 36;
            Cursor = Cursors.Hand;
            Items = items;
        }

        public string[] Items
        {
            get { return _items; }
            set { _items = value ?? new string[0]; Calc(); Invalidate(); }
        }

        public int SelectedIndex
        {
            get { return _sel; }
            set
            {
                if (value == _sel || value < 0 || value >= _items.Length) return;
                _sel = value;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Đặt chỉ số mà không phát sự kiện.</summary>
        public void SetSelectedIndexSilent(int index)
        {
            if (index < 0 || index >= _items.Length) return;
            _sel = index;
            Invalidate();
        }

        private void Calc()
        {
            var f = BcTheme.F(9F, FontStyle.Bold);
            _rects = new Rectangle[_items.Length];
            int x = 4;
            for (int i = 0; i < _items.Length; i++)
            {
                int w = BcTheme.Measure(_items[i], f) + 22;
                _rects[i] = new Rectangle(x, 4, w, Height - 8);
                x += w;
            }
            Width = x + 4;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            BcTheme.FillRound(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 11, BcTheme.SegBg, BcTheme.Line2);
            var f = BcTheme.F(9F, FontStyle.Bold);
            for (int i = 0; i < _items.Length; i++)
            {
                var r = _rects[i];
                Color fc = i == _hover ? BcTheme.Text : BcTheme.Text2;
                if (i == _sel)
                {
                    BcTheme.FillRound(g, new RectangleF(r.X, r.Y + 1, r.Width, r.Height), 8, Color.FromArgb(20, 80, 40, 10));
                    BcTheme.FillRound(g, r, 8, Color.White, BcTheme.Line2);
                    fc = BcTheme.Brand;
                }
                BcTheme.DrawText(g, _items[i], f, r, fc, TextFormatFlags.HorizontalCenter);
            }
        }

        private int Hit(Point p) { for (int i = 0; i < _rects.Length; i++) if (_rects[i].Contains(p)) return i; return -1; }
        protected override void OnMouseMove(MouseEventArgs e) { int h = Hit(e.Location); if (h != _hover) { _hover = h; Invalidate(); } base.OnMouseMove(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = -1; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseClick(MouseEventArgs e) { int h = Hit(e.Location); if (h >= 0) SelectedIndex = h; base.OnMouseClick(e); }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  Ô CHỌN (SELECT): "2026 ▾", "Chức vụ: Tất cả ▾"
    // ───────────────────────────────────────────────────────────────────────
    public class BcSelect : BcControl
    {
        private List<string> _items = new List<string>();
        private int _sel = -1;
        private bool _hover;
        private readonly string _caption;

        public event EventHandler SelectedIndexChanged;

        /// <summary>true: giá trị in đậm màu chữ chính (ô chọn năm); false: chữ phụ (bộ lọc).</summary>
        public bool BoldValue { get; set; }

        public BcSelect(string caption = null)
        {
            _caption = caption;
            Height = 36;
            Cursor = Cursors.Hand;
            Refit();
        }

        public string SelectedItem { get { return _sel >= 0 && _sel < _items.Count ? _items[_sel] : null; } }
        public IList<string> Items { get { return _items.AsReadOnly(); } }

        public int SelectedIndex
        {
            get { return _sel; }
            set
            {
                if (value == _sel || value < 0 || value >= _items.Count) return;
                _sel = value;
                Refit();
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Nạp danh sách mà không phát sự kiện.</summary>
        public void SetItems(IEnumerable<string> items, int selected)
        {
            _items = (items ?? Enumerable.Empty<string>()).ToList();
            _sel = _items.Count == 0 ? -1 : Math.Max(0, Math.Min(selected, _items.Count - 1));
            Refit();
            Invalidate();
        }

        private string CaptionText { get { return string.IsNullOrEmpty(_caption) ? "" : _caption + ": "; } }
        private Font ValueFont { get { return BoldValue ? BcTheme.F(9.5F, FontStyle.Bold) : BcTheme.F(9F); } }

        public void Refit()
        {
            int w = 12 + 30;
            if (CaptionText.Length > 0) w += BcTheme.Measure(CaptionText, BcTheme.F(9F));
            w += BcTheme.Measure(SelectedItem ?? "", ValueFont);
            Width = Math.Max(78, w);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            BcTheme.FillRound(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 10, _hover ? BcTheme.SegBg : Color.White, BcTheme.Line);
            int x = 12;
            if (CaptionText.Length > 0)
            {
                var fc = BcTheme.F(9F);
                BcTheme.DrawText(g, CaptionText, fc, new Rectangle(x, 0, Width, Height), BcTheme.Text2);
                x += BcTheme.Measure(CaptionText, fc);
            }
            BcTheme.DrawText(g, SelectedItem ?? "", ValueFont, new Rectangle(x, 0, Math.Max(10, Width - x - 26), Height),
                BoldValue ? BcTheme.Text : BcTheme.Text2, TextFormatFlags.EndEllipsis);

            float cx = Width - 16, cy = Height / 2f;
            using (var pen = new Pen(BcTheme.Text2, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(pen, new[] { new PointF(cx - 4, cy - 2), new PointF(cx, cy + 2), new PointF(cx + 4, cy - 2) });
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (_items.Count == 0) return;
            var menu = new ContextMenuStrip { ShowImageMargin = false, ShowCheckMargin = false, Font = BcTheme.F(9.25F), BackColor = Color.White };
            for (int i = 0; i < _items.Count; i++)
            {
                int idx = i;
                var it = new ToolStripMenuItem(_items[i])
                {
                    ForeColor = idx == _sel ? BcTheme.Brand : BcTheme.Text2,
                    Font = idx == _sel ? BcTheme.F(9.25F, FontStyle.Bold) : BcTheme.F(9.25F),
                    Padding = new Padding(4, 3, 4, 3)
                };
                it.Click += (s, ev) => SelectedIndex = idx;
                menu.Items.Add(it);
            }
            menu.Closed += (s, ev) => BeginInvoke((Action)(() => menu.Dispose()));
            menu.Show(this, new Point(0, Height + 4));
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  NÚT VIỀN: "Làm mới"
    // ───────────────────────────────────────────────────────────────────────
    public class BcButton : BcControl
    {
        private bool _hover, _down;

        public BcButton(string text)
        {
            Text = text;
            Height = 36;
            Cursor = Cursors.Hand;
            Width = BcTheme.Measure(text, BcTheme.F(9.25F, FontStyle.Bold)) + 30;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            Color fill = !Enabled ? BcTheme.SegBg : _down ? BcTheme.BrandSoft : _hover ? BcTheme.SegBg : Color.White;
            BcTheme.FillRound(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 10, fill, _hover && Enabled ? BcTheme.BrandBorder : BcTheme.Line);
            BcTheme.DrawText(g, Text, BcTheme.F(9.25F, FontStyle.Bold), ClientRectangle,
                Enabled ? (_hover ? BcTheme.Brand : BcTheme.Text2) : BcTheme.Faded, TextFormatFlags.HorizontalCenter);
        }

        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  Ô TÌM KIẾM: có kính lúp vector, chữ gợi ý và nút xóa nhanh khi có chữ
    // ───────────────────────────────────────────────────────────────────────
    public class BcSearchBox : BcControl
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        private readonly string _placeholder;
        public readonly TextBox Box;
        private bool _hoverClear;

        public event EventHandler SearchChanged;

        public BcSearchBox(string placeholder)
        {
            _placeholder = placeholder;
            Cursor = Cursors.IBeam;
            Box = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = BcTheme.F(9.25F),
                ForeColor = BcTheme.Text,
                BackColor = Color.White
            };
            Box.HandleCreated += (s, e) => SendMessage(Box.Handle, EM_SETCUEBANNER, (IntPtr)1, _placeholder);
            Box.TextChanged += (s, e) =>
            {
                Invalidate();
                SearchChanged?.Invoke(this, EventArgs.Empty);
            };
            Box.GotFocus += (s, e) => Invalidate();
            Box.LostFocus += (s, e) => Invalidate();
            Controls.Add(Box);
            Height = 36;
        }

        public string Value { get { return Box.Text; } set { Box.Text = value ?? ""; } }

        private Rectangle ClearRect { get { return new Rectangle(Width - 28, (Height - 20) / 2, 20, 20); } }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (Box == null) return;
            int h = Box.PreferredHeight;
            Box.SetBounds(34, (Height - h) / 2, Math.Max(20, Width - 64), h);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool hc = !string.IsNullOrEmpty(Box.Text) && ClearRect.Contains(e.Location);
            Cursor = hc ? Cursors.Hand : Cursors.IBeam;
            if (hc != _hoverClear) { _hoverClear = hc; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (_hoverClear) { _hoverClear = false; Invalidate(); }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (!string.IsNullOrEmpty(Box.Text) && ClearRect.Contains(e.Location))
            {
                Box.Text = "";
                Box.Focus();
                return;
            }
            Box?.Focus();
            base.OnMouseClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            BcTheme.FillRound(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 10, Color.White,
                Box != null && Box.Focused ? BcTheme.BrandBorder : BcTheme.Line);

            // Biểu tượng kính lúp bên trái
            float cy = Height / 2f;
            using (var pen = new Pen(BcTheme.Axis, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawEllipse(pen, 13f, cy - 5.5f, 9f, 9f);
                g.DrawLine(pen, 20.8f, cy + 2.3f, 24.2f, cy + 5.7f);
            }

            // Nút xóa nhanh (×) khi có nội dung tìm kiếm
            if (!string.IsNullOrEmpty(Box.Text))
            {
                var cr = ClearRect;
                if (_hoverClear) BcTheme.FillRound(g, cr, 10, BcTheme.TagBg);
                float cx = cr.X + cr.Width / 2f, mcy = cr.Y + cr.Height / 2f;
                using (var pen = new Pen(_hoverClear ? BcTheme.Text : BcTheme.Muted, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawLine(pen, cx - 3.5f, mcy - 3.5f, cx + 3.5f, mcy + 3.5f);
                    g.DrawLine(pen, cx + 3.5f, mcy - 3.5f, cx - 3.5f, mcy + 3.5f);
                }
            }
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  CHÚ THÍCH (LEGEND) – dùng cho biểu đồ tài chính theo quý
    // ───────────────────────────────────────────────────────────────────────
    public class BcLegend : BcControl
    {
        private string[] _labels = new string[0];
        private Color[] _colors = new Color[0];

        public BcLegend() { Height = 20; }

        public void SetItems(string[] labels, Color[] colors)
        {
            _labels = labels ?? new string[0];
            _colors = colors ?? new Color[0];
            var f = BcTheme.F(8.75F);
            int w = 0;
            foreach (var l in _labels) w += 14 + BcTheme.Measure(l, f) + 14;
            Width = Math.Max(10, w - 14 + 2);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            var f = BcTheme.F(8.75F);
            int x = 0;
            for (int i = 0; i < _labels.Length; i++)
            {
                Color c = i < _colors.Length ? _colors[i] : BcTheme.Brand;
                BcTheme.FillRound(g, new RectangleF(x, Height / 2f - 4.5f, 9, 9), 2.5f, c);
                x += 14;
                int tw = BcTheme.Measure(_labels[i], f);
                BcTheme.DrawText(g, _labels[i], f, new Rectangle(x, 0, tw + 2, Height), BcTheme.Text2);
                x += tw + 14;
            }
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  Ô TÓM TẮT NHỎ: 3 thẻ mini tóm tắt trong từng tab
    // ───────────────────────────────────────────────────────────────────────
    public class BcMiniStat : BcControl
    {
        private static readonly ToolTip s_tip = new ToolTip { InitialDelay = 120, ReshowDelay = 80 };
        private string _label = "", _value = "";
        private Color _valueColor = BcTheme.Text;

        public BcMiniStat() { Height = 62; }

        public void SetValue(string label, string value, Color? color = null)
        {
            _label = label ?? "";
            _value = value ?? "";
            _valueColor = color ?? BcTheme.Text;
            s_tip.SetToolTip(this, string.IsNullOrEmpty(_label) ? _value : (_label + ": " + _value));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            BcTheme.FillRound(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 12, BcTheme.MiniBg, BcTheme.Line2);
            int innerW = Math.Max(10, Width - 26);
            BcTheme.DrawText(g, _label, BcTheme.F(8.25F), new Rectangle(13, 9, innerW, 17), BcTheme.Muted, TextFormatFlags.EndEllipsis);

            float size = 11.25F;
            while (size > 8.75F && BcTheme.Measure(_value, BcTheme.F(size, FontStyle.Bold)) > innerW) size -= 0.5F;
            BcTheme.DrawText(g, _value, BcTheme.F(size, FontStyle.Bold), new Rectangle(13, 29, innerW, 24), _valueColor, TextFormatFlags.EndEllipsis);
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  BẢNG TỰ VẼ: hỗ trợ chọn dòng (nền đào nhạt + thanh nhấn trái),
    //  ưu tiên không cắt cột số tiền, hiện tooltip khi bị cắt chữ.
    // ───────────────────────────────────────────────────────────────────────
    public class BcColumn
    {
        public string Header;
        public bool Right;
        public float Weight;
        /// <summary>Cho phép thu hẹp cột này trước khi màn hình hẹp (cột tên món / họ tên).</summary>
        public bool Shrinkable;
        public BcColumn(string header, bool right = false, float weight = 1f, bool shrinkable = false)
        {
            Header = header;
            Right = right;
            Weight = weight;
            Shrinkable = shrinkable;
        }
    }

    public enum BcCellKind { Text, Rank, Tag }

    public class BcCell
    {
        public string Text;
        public BcCellKind Kind;
        public Color? Fore;
        public Color Back;
        public bool Bold;
        public bool IsMoney;
        public string Sub;                 // dòng phụ nhỏ dưới chữ chính (tùy chọn)
        public string TipLabel, TipText;   // tooltip riêng khi rê chuột (tùy chọn)

        /// <summary>Ô doanh thu quý: số gọn trên bảng, rê chuột xem số tiền đủ + số phần bán.</summary>
        public static BcCell Q(double revenue, int qty, string quarterName)
        {
            bool zero = Math.Abs(revenue) < 0.5;
            return new BcCell
            {
                Text = zero ? "—" : BcTheme.MoneyCompact(revenue),
                Fore = zero ? BcTheme.Zero : (Color?)null,
                IsMoney = true,
                TipLabel = quarterName + " · " + qty.ToString(BcTheme.Num) + " phần",
                TipText = zero ? "0 đ" : BcTheme.Money(revenue)
            };
        }

        public static BcCell T(string text, Color? fore = null, bool bold = false)
        {
            return new BcCell { Text = text, Fore = fore, Bold = bold };
        }

        public static BcCell M(double v, bool bold = false)
        {
            return new BcCell
            {
                Text = v == 0 ? "0 đ" : BcTheme.Money(v),
                Fore = v == 0 ? BcTheme.Zero : (Color?)null,
                Bold = bold,
                IsMoney = true
            };
        }

        public static BcCell Rank(int rank)
        {
            Color back = BcTheme.TagBg, fore = BcTheme.Text2;
            if (rank == 1) { back = BcTheme.Brand; fore = Color.White; }
            else if (rank == 2) { back = BcTheme.Brand2; fore = Color.White; }
            else if (rank == 3) { back = BcTheme.Rank3; fore = BcTheme.Rank3Text; }
            return new BcCell { Kind = BcCellKind.Rank, Text = rank.ToString(BcTheme.Num), Back = back, Fore = fore };
        }

        public static BcCell Tag(string text, Color back, Color fore)
        {
            return new BcCell { Kind = BcCellKind.Tag, Text = text, Back = back, Fore = fore };
        }
    }

    public class BcRow
    {
        public BcCell[] Cells;
        public bool Total;
    }

    public class BcTable : BcControl
    {
        private List<BcColumn> _cols = new List<BcColumn>();
        private List<BcRow> _rows = new List<BcRow>();
        private int[] _widths = new int[0];
        private int _hoverRow = -2; // -2: không hover, -1: header, >=0: dòng dữ liệu
        private int _hoverCol = -1;
        private Point _mouse;

        public int RowHeight = 40;
        public int HeaderHeight = 36;
        public string EmptyText = "Không có dữ liệu phù hợp";

        private static Font CellFont { get { return BcTheme.F(8.75F); } }
        private static Font CellBold { get { return BcTheme.F(8.75F, FontStyle.Bold); } }
        private static Font HeadFont { get { return BcTheme.F(8.25F, FontStyle.Bold); } }
        private static Font TagFont { get { return BcTheme.F(8F, FontStyle.Bold); } }
        private const int CellPad = 8;

        public BcTable() { Height = HeaderHeight + 60 + 1; }

        public void SetData(List<BcColumn> cols, List<BcRow> rows)
        {
            _cols = cols ?? new List<BcColumn>();
            _rows = rows ?? new List<BcRow>();
            _hoverRow = -2;
            _hoverCol = -1;
            Height = HeaderHeight + (_rows.Count == 0 ? 60 : _rows.Count * RowHeight) + 1;
            ComputeWidths();
            Invalidate();
        }

        private int ContentNeedWidth(int c)
        {
            int w = BcTheme.Measure(_cols[c].Header, HeadFont) + 4;
            foreach (var r in _rows)
            {
                if (r.Cells == null || c >= r.Cells.Length || r.Cells[c] == null) continue;
                var cell = r.Cells[c];
                int cw;
                switch (cell.Kind)
                {
                    case BcCellKind.Rank: cw = 26; break;
                    case BcCellKind.Tag: cw = BcTheme.Measure(cell.Text, TagFont) + 18; break;
                    default: cw = BcTheme.Measure(cell.Text, (cell.Bold || r.Total) ? CellBold : CellFont) + 4; break;
                }
                if (cw > w) w = cw;
            }
            return w + CellPad * 2;
        }

        private void ComputeWidths()
        {
            int n = _cols.Count;
            _widths = new int[n];
            if (n == 0) return;
            int avail = Math.Max(n * 20, Width - 2);
            var nat = new int[n];
            int sum = 0;
            for (int i = 0; i < n; i++) { nat[i] = ContentNeedWidth(i); sum += nat[i]; }

            if (sum <= avail)
            {
                float totalW = _cols.Sum(c => Math.Max(0.01f, c.Weight));
                int extra = avail - sum, used = 0;
                for (int i = 0; i < n; i++)
                {
                    int add = (int)(extra * Math.Max(0.01f, _cols[i].Weight) / totalW);
                    _widths[i] = nat[i] + add;
                    used += _widths[i];
                }
                _widths[n - 1] += avail - used;
            }
            else
            {
                Array.Copy(nat, _widths, n);
                int deficit = sum - avail;
                int shrinkableRoom = 0;
                for (int i = 0; i < n; i++)
                {
                    if (_cols[i].Shrinkable && _widths[i] > 76)
                        shrinkableRoom += _widths[i] - 76;
                }

                if (shrinkableRoom > 0)
                {
                    int takeTotal = Math.Min(deficit, shrinkableRoom);
                    int taken = 0;
                    for (int i = 0; i < n; i++)
                    {
                        if (_cols[i].Shrinkable && _widths[i] > 76)
                        {
                            int room = _widths[i] - 76;
                            int cut = (int)((long)takeTotal * room / shrinkableRoom);
                            _widths[i] -= cut;
                            taken += cut;
                        }
                    }
                    deficit -= taken;
                }

                if (deficit > 0)
                {
                    int curSum = _widths.Sum();
                    int used = 0;
                    for (int i = 0; i < n; i++)
                    {
                        _widths[i] = Math.Max(24, (int)((long)_widths[i] * avail / Math.Max(1, curSum)));
                        used += _widths[i];
                    }
                    _widths[n - 1] = Math.Max(24, _widths[n - 1] + (avail - used));
                }
                else
                {
                    int used = _widths.Sum();
                    _widths[n - 1] += avail - used;
                }
            }
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); ComputeWidths(); }

        private bool IsTruncated(int rowIdx, int colIdx, out string label, out string fullText)
        {
            label = "";
            fullText = "";
            if (colIdx < 0 || colIdx >= _cols.Count || colIdx >= _widths.Length) return false;
            int innerW = Math.Max(4, _widths[colIdx] - CellPad * 2);

            if (rowIdx == -1)
            {
                string h = _cols[colIdx].Header ?? "";
                if (BcTheme.Measure(h, HeadFont) > innerW)
                {
                    label = "Cột";
                    fullText = h;
                    return true;
                }
                return false;
            }

            if (rowIdx < 0 || rowIdx >= _rows.Count) return false;
            var row = _rows[rowIdx];
            if (row.Cells == null || colIdx >= row.Cells.Length || row.Cells[colIdx] == null) return false;
            var cell = row.Cells[colIdx];
            fullText = cell.Text ?? "";
            if (string.IsNullOrEmpty(fullText)) return false;

            string rowName = "";
            for (int k = 0; k < row.Cells.Length; k++)
            {
                if (row.Cells[k] != null && row.Cells[k].Kind == BcCellKind.Text && row.Cells[k].Bold && !row.Cells[k].IsMoney)
                {
                    rowName = row.Cells[k].Text;
                    break;
                }
            }
            label = string.IsNullOrEmpty(rowName) || rowName == fullText
                ? _cols[colIdx].Header
                : (rowName + " · " + _cols[colIdx].Header);

            // Ô có tooltip riêng (vd. ô doanh thu quý): luôn hiện khi rê chuột
            if (!string.IsNullOrEmpty(cell.TipText))
            {
                string tl = cell.TipLabel ?? _cols[colIdx].Header;
                label = string.IsNullOrEmpty(rowName) || rowName == fullText ? tl : rowName + " · " + tl;
                fullText = cell.TipText;
                return true;
            }

            switch (cell.Kind)
            {
                case BcCellKind.Rank:
                    return false;
                case BcCellKind.Tag:
                    return BcTheme.Measure(fullText, TagFont) + 16 > innerW;
                default:
                    return BcTheme.Measure(fullText, (cell.Bold || row.Total) ? CellBold : CellFont) > innerW;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            var outer = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = BcTheme.Round(outer, 12))
            {
                using (var br = new SolidBrush(Color.White)) g.FillPath(br, path);
                g.SetClip(path);

                using (var br = new SolidBrush(BcTheme.HeaderBg)) g.FillRectangle(br, 0, 0, Width, HeaderHeight);
                using (var pen = new Pen(BcTheme.Line)) g.DrawLine(pen, 0, HeaderHeight - 1, Width, HeaderHeight - 1);

                int x = 1;
                for (int c = 0; c < _cols.Count; c++)
                {
                    var r = new Rectangle(x + CellPad, 0, Math.Max(4, _widths[c] - CellPad * 2), HeaderHeight);
                    BcTheme.DrawText(g, _cols[c].Header, HeadFont, r, BcTheme.Muted,
                        (_cols[c].Right ? TextFormatFlags.Right : TextFormatFlags.Left) | TextFormatFlags.EndEllipsis);
                    x += _widths[c];
                }

                if (_rows.Count == 0)
                {
                    BcTheme.DrawText(g, EmptyText, BcTheme.F(9F), new Rectangle(0, HeaderHeight, Width, Height - HeaderHeight), BcTheme.Muted, TextFormatFlags.HorizontalCenter);
                }

                for (int i = 0; i < _rows.Count; i++)
                {
                    var row = _rows[i];
                    int y = HeaderHeight + i * RowHeight;
                    if (row.Total)
                    {
                        using (var br = new SolidBrush(BcTheme.TotalBg)) g.FillRectangle(br, 0, y, Width, RowHeight);
                        using (var pen = new Pen(BcTheme.Line)) g.DrawLine(pen, 0, y, Width, y);
                    }
                    else if (i == _hoverRow)
                    {
                        using (var br = new SolidBrush(BcTheme.HoverBg)) g.FillRectangle(br, 0, y, Width, RowHeight);
                    }
                    if (i < _rows.Count - 1 && !_rows[i + 1].Total)
                        using (var pen = new Pen(BcTheme.Line2)) g.DrawLine(pen, 0, y + RowHeight - 1, Width, y + RowHeight - 1);

                    x = 1;
                    for (int c = 0; c < _cols.Count; c++)
                    {
                        if (row.Cells != null && c < row.Cells.Length && row.Cells[c] != null)
                            PaintCell(g, row.Cells[c], new Rectangle(x + CellPad, y, Math.Max(4, _widths[c] - CellPad * 2), RowHeight), _cols[c].Right, row.Total);
                        x += _widths[c];
                    }
                }
                g.ResetClip();
                using (var pen = new Pen(BcTheme.Line)) g.DrawPath(pen, path);
            }

            string tipLabel, tipValue;
            if (_hoverCol >= 0 && IsTruncated(_hoverRow, _hoverCol, out tipLabel, out tipValue))
                DrawCellTooltip(g, tipLabel, tipValue);
        }

        private void DrawCellTooltip(Graphics g, string label, string value)
        {
            var f1 = BcTheme.F(8F);
            var f2 = BcTheme.F(9.5F, FontStyle.Bold);
            int w = Math.Max(BcTheme.Measure(label, f1), BcTheme.Measure(value, f2)) + 26;
            w = Math.Max(110, Math.Min(Width - 12, w));
            int h = string.IsNullOrEmpty(label) ? 30 : 46;

            int x = _mouse.X - w / 2;
            x = Math.Max(6, Math.Min(x, Width - w - 6));
            int y = _mouse.Y - h - 10;
            if (y < 4) y = Math.Min(Height - h - 4, _mouse.Y + 18);

            var box = new RectangleF(x, y, w, h);
            BcTheme.SoftShadow(g, box, 9);
            BcTheme.FillRound(g, box, 9, Color.White, BcTheme.BrandBorder);

            if (string.IsNullOrEmpty(label))
            {
                BcTheme.DrawText(g, value, f2, new Rectangle(x + 12, y, w - 24, h), BcTheme.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            }
            else
            {
                BcTheme.DrawText(g, label, f1, new Rectangle(x + 12, y + 5, w - 24, 16), BcTheme.Muted, TextFormatFlags.EndEllipsis);
                BcTheme.DrawText(g, value, f2, new Rectangle(x + 12, y + 21, w - 24, 20), BcTheme.Brand, TextFormatFlags.EndEllipsis);
            }
        }

        private void PaintCell(Graphics g, BcCell cell, Rectangle r, bool right, bool total)
        {
            switch (cell.Kind)
            {
                case BcCellKind.Rank:
                {
                    var box = new RectangleF(r.X + 2, r.Y + (r.Height - 24) / 2f, 24, 24);
                    BcTheme.FillRound(g, box, 6.5f, cell.Back);
                    BcTheme.DrawText(g, cell.Text, BcTheme.F(8.5F, FontStyle.Bold), Rectangle.Round(box), cell.Fore ?? BcTheme.Text2, TextFormatFlags.HorizontalCenter);
                    break;
                }
                case BcCellKind.Tag:
                {
                    int tw = Math.Min(r.Width, BcTheme.Measure(cell.Text, TagFont) + 16);
                    var pill = new RectangleF(right ? r.Right - tw : r.X, r.Y + (r.Height - 22) / 2f, tw, 22);
                    BcTheme.FillRound(g, pill, 11f, cell.Back);
                    BcTheme.DrawText(g, cell.Text, TagFont, new Rectangle((int)pill.X + 6, (int)pill.Y, Math.Max(4, (int)pill.Width - 12), (int)pill.Height),
                        cell.Fore ?? BcTheme.Text2, TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
                    break;
                }
                default:
                    if (!string.IsNullOrEmpty(cell.Sub))
                    {
                        // 2 dòng: chữ chính + dòng phụ nhỏ (vd. tên món + mã món)
                        var fMain = (cell.Bold || total) ? CellBold : CellFont;
                        var fSub = BcTheme.F(7.5F);
                        int hMain = fMain.Height, hSub = fSub.Height;
                        int top = r.Y + (r.Height - hMain - hSub) / 2;
                        var align = (right ? TextFormatFlags.Right : TextFormatFlags.Left) | TextFormatFlags.EndEllipsis | TextFormatFlags.Top;
                        BcTheme.DrawText(g, cell.Text, fMain, new Rectangle(r.X, top, r.Width, hMain), cell.Fore ?? BcTheme.Text, align);
                        BcTheme.DrawText(g, cell.Sub, fSub, new Rectangle(r.X, top + hMain, r.Width, hSub), BcTheme.Muted, align);
                        break;
                    }
                    BcTheme.DrawText(g, cell.Text, (cell.Bold || total) ? CellBold : CellFont, r, cell.Fore ?? BcTheme.Text,
                        (right ? TextFormatFlags.Right : TextFormatFlags.Left) | TextFormatFlags.EndEllipsis);
                    break;
            }
        }

        private void HitCell(Point p, out int rowIdx, out int colIdx)
        {
            colIdx = -1;
            int x = 1;
            for (int c = 0; c < _widths.Length; c++)
            {
                if (p.X >= x && p.X < x + _widths[c]) { colIdx = c; break; }
                x += _widths[c];
            }
            if (p.Y < HeaderHeight)
            {
                rowIdx = -1;
                return;
            }
            int i = (p.Y - HeaderHeight) / RowHeight;
            rowIdx = (i >= 0 && i < _rows.Count) ? i : -2;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            _mouse = e.Location;
            int r, c;
            HitCell(e.Location, out r, out c);
            if (r != _hoverRow || c != _hoverCol)
            {
                _hoverRow = r;
                _hoverCol = c;
            }
            Invalidate();
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hoverRow = -2;
            _hoverCol = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  PHÂN TRANG: "Hiển thị 1–10 trên 24 món"   ‹ 1 2 3 ›
    // ───────────────────────────────────────────────────────────────────────
    public class BcPager : BcControl
    {
        private readonly List<KeyValuePair<Rectangle, int>> _btns = new List<KeyValuePair<Rectangle, int>>();
        private int _hoverTarget = -1;

        public int Total { get; private set; }
        public int Page { get; private set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Unit { get; set; } = "dòng";

        public event EventHandler PageChanged;

        public BcPager() { Height = 46; }

        public int PageCount { get { return Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize)); } }

        public void SetState(int total, int page)
        {
            Total = Math.Max(0, total);
            Page = Math.Max(1, Math.Min(page, PageCount));
            Invalidate();
        }

        private List<int> Tokens()
        {
            int pc = PageCount;
            var list = new List<int>();
            if (pc <= 7) { for (int i = 1; i <= pc; i++) list.Add(i); return list; }
            list.Add(1);
            int a = Math.Max(2, Page - 1), b = Math.Min(pc - 1, Page + 1);
            if (a > 2) list.Add(0);
            for (int i = a; i <= b; i++) list.Add(i);
            if (b < pc - 1) list.Add(0);
            list.Add(pc);
            return list;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            int from = Total == 0 ? 0 : (Page - 1) * PageSize + 1;
            int to = Math.Min(Total, Page * PageSize);
            string info = Total == 0 ? "Không có " + Unit + " phù hợp" : "Hiển thị " + from + BcTheme.EnDash + to + " trên " + Total + " " + Unit;

            var tokens = new List<int> { -1 };
            tokens.AddRange(Tokens());
            tokens.Add(-2);
            const int bw = 30, gap = 6;
            int btnsW = tokens.Count * bw + (tokens.Count - 1) * gap;
            int infoW = Math.Max(80, Width - btnsW - 12);
            BcTheme.DrawText(g, info, BcTheme.F(8.75F), new Rectangle(2, 12, infoW, 30), BcTheme.Muted, TextFormatFlags.EndEllipsis);

            int x = Width - 1 - btnsW;
            _btns.Clear();
            var f = BcTheme.F(9F, FontStyle.Bold);
            foreach (var t in tokens)
            {
                var r = new Rectangle(x, 12, bw, 30);
                int target = t == -1 ? Page - 1 : t == -2 ? Page + 1 : t;
                bool valid = t != 0 && target >= 1 && target <= PageCount && target != Page;
                bool on = t > 0 && t == Page;
                string label = t == -1 ? "\u2039" : t == -2 ? "\u203A" : t == 0 ? "\u2026" : t.ToString(BcTheme.Num);
                if (t != 0)
                {
                    Color fill = on ? BcTheme.Brand : (valid && _hoverTarget == target ? BcTheme.SegBg : Color.White);
                    BcTheme.FillRound(g, new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1, r.Height - 1), 8, fill, on ? BcTheme.Brand : BcTheme.Line);
                }
                Color fc = on ? Color.White : (t == 0 || valid ? BcTheme.Text2 : BcTheme.Zero);
                BcTheme.DrawText(g, label, t < 0 ? BcTheme.F(10.5F, FontStyle.Bold) : f, r, fc, TextFormatFlags.HorizontalCenter);
                if (valid) _btns.Add(new KeyValuePair<Rectangle, int>(r, target));
                x += bw + gap;
            }
        }

        private int Hit(Point p) { foreach (var b in _btns) if (b.Key.Contains(p)) return b.Value; return -1; }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int h = Hit(e.Location);
            Cursor = h > 0 ? Cursors.Hand : Cursors.Default;
            if (h != _hoverTarget) { _hoverTarget = h; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { _hoverTarget = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            int h = Hit(e.Location);
            if (h > 0 && h != Page)
            {
                Page = h;
                Invalidate();
                PageChanged?.Invoke(this, EventArgs.Empty);
            }
            base.OnMouseClick(e);
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  BIỂU ĐỒ ĐƯỜNG CONG (MONOTONE CUBIC): Thu – Chi – Lợi nhuận theo quý
    // ───────────────────────────────────────────────────────────────────────
    public class BcQuarterChart : BcControl
    {
        private double[] _thu = new double[4], _chi = new double[4], _ln = new double[4];
        private int _year;
        private int _hover = -1;
        private const int L = 56, R = 16, T = 12, B = 70;

        public void SetData(double[] thu, double[] chi, double[] ln, int year)
        {
            _thu = thu ?? new double[4];
            _chi = chi ?? new double[4];
            _ln = ln ?? new double[4];
            _year = year;
            Invalidate();
        }

        private Rectangle Plot { get { return new Rectangle(L, T, Math.Max(1, Width - L - R), Math.Max(1, Height - T - B)); } }

        private static GraphicsPath MonoPath(PointF[] p)
        {
            var path = new GraphicsPath();
            int n = p.Length;
            if (n < 2) return path;
            var dx = new float[n - 1]; var m = new float[n - 1]; var t = new float[n];
            for (int i = 0; i < n - 1; i++)
            {
                dx[i] = p[i + 1].X - p[i].X;
                m[i] = dx[i] == 0 ? 0 : (p[i + 1].Y - p[i].Y) / dx[i];
            }
            t[0] = m[0];
            t[n - 1] = m[n - 2];
            for (int i = 1; i < n - 1; i++) t[i] = m[i - 1] * m[i] <= 0 ? 0 : (m[i - 1] + m[i]) / 2;
            for (int i = 0; i < n - 1; i++)
            {
                if (m[i] == 0) { t[i] = 0; t[i + 1] = 0; continue; }
                float a = t[i] / m[i], b = t[i + 1] / m[i], s = a * a + b * b;
                if (s > 9) { float k = 3 / (float)Math.Sqrt(s); t[i] = k * a * m[i]; t[i + 1] = k * b * m[i]; }
            }
            for (int i = 0; i < n - 1; i++)
            {
                float h = dx[i] / 3;
                path.AddBezier(p[i], new PointF(p[i].X + h, p[i].Y + t[i] * h), new PointF(p[i + 1].X - h, p[i + 1].Y - t[i + 1] * h), p[i + 1]);
            }
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            var plot = Plot;
            if (plot.Width < 60 || plot.Height < 40) return;
            int n = 4;
            double max = Math.Max(_thu.Max(), _chi.Max());
            double step = BcTheme.NiceStep(max > 0 ? max : 5e6, 4);
            double top = Math.Ceiling(max / step) * step;
            if (top <= 0) top = step * 4;
            float baseY = plot.Bottom;
            Func<int, float> X = i => plot.X + plot.Width * (i + 0.5f) / n;
            Func<double, float> Y = v => plot.Y + (float)(plot.Height * (1 - v / top));

            var fAxis = BcTheme.F(8.25F);
            using (var pen = new Pen(BcTheme.Grid))
            {
                for (double v = 0; v <= top + step / 2; v += step)
                {
                    float y = Y(v);
                    g.DrawLine(pen, plot.X, y, plot.Right, y);
                    BcTheme.DrawText(g, BcTheme.MoneyAxis(v, step), fAxis, new Rectangle(0, (int)y - 9, L - 8, 18), BcTheme.Axis, TextFormatFlags.Right);
                }
            }

            if (_hover >= 0)
                using (var pen = new Pen(Color.FromArgb(0xE7, 0xB9, 0xA0), 1.2f) { DashPattern = new float[] { 3, 4 } })
                    g.DrawLine(pen, X(_hover), plot.Y, X(_hover), baseY);

            var thu = Enumerable.Range(0, n).Select(i => new PointF(X(i), Y(_thu[i]))).ToArray();
            var chi = Enumerable.Range(0, n).Select(i => new PointF(X(i), Y(_chi[i]))).ToArray();

            FillArea(g, chi, baseY, plot.Y, BcTheme.Amber, 36);
            FillArea(g, thu, baseY, plot.Y, BcTheme.Brand, 46);

            using (var path = MonoPath(chi))
            using (var pen = new Pen(BcTheme.Amber, 2.5f) { DashPattern = new float[] { 2.4f, 2f }, DashCap = DashCap.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawPath(pen, path);
            using (var path = MonoPath(thu))
            using (var pen = new Pen(BcTheme.Brand, 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawPath(pen, path);

            float slot = plot.Width / (float)n;
            for (int i = 0; i < n; i++)
            {
                bool hv = i == _hover;
                DrawDot(g, chi[i], hv ? 5f : 3.5f, BcTheme.Amber, 2f);
                DrawDot(g, thu[i], hv ? 6f : 4f, BcTheme.Brand, hv ? 3f : 2f);

                int cx = (int)X(i);
                BcTheme.DrawText(g, BcTheme.QuarterNames[i], hv ? BcTheme.F(9F, FontStyle.Bold) : BcTheme.F(9F),
                    new Rectangle(cx - 46, (int)baseY + 8, 92, 20), hv ? BcTheme.Brand : Color.FromArgb(0x8A, 0x77, 0x68), TextFormatFlags.HorizontalCenter);

                double ln = _ln[i];
                bool pos = ln >= 0;
                string lbl = "LN " + (ln == 0 ? "0" : (pos ? "+" : BcTheme.Minus) + BcTheme.Tr(Math.Abs(ln)));
                float pw = Math.Min(86, slot - 6);
                var pill = new RectangleF(cx - pw / 2, baseY + 32, pw, 22);
                BcTheme.FillRound(g, pill, 11, pos ? BcTheme.GreenSoft : BcTheme.RedSoft);
                BcTheme.DrawText(g, lbl, BcTheme.F(8.25F, FontStyle.Bold), Rectangle.Round(pill), pos ? BcTheme.Green : BcTheme.Red, TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            }

            if (_hover >= 0) DrawTooltip(g, _hover, X(_hover), plot);
        }

        private static void FillArea(Graphics g, PointF[] pts, float baseY, float topY, Color c, int alpha)
        {
            using (var path = MonoPath(pts))
            {
                path.AddLine(pts[pts.Length - 1].X, pts[pts.Length - 1].Y, pts[pts.Length - 1].X, baseY);
                path.AddLine(pts[pts.Length - 1].X, baseY, pts[0].X, baseY);
                path.CloseFigure();
                var rect = new RectangleF(0, topY - 1, 10, Math.Max(2, baseY - topY + 2));
                using (var br = new LinearGradientBrush(rect, Color.FromArgb(alpha, c), Color.FromArgb(0, c), LinearGradientMode.Vertical))
                {
                    br.WrapMode = WrapMode.TileFlipXY;
                    g.FillPath(br, path);
                }
            }
        }

        private static void DrawDot(Graphics g, PointF p, float r, Color c, float w)
        {
            var rc = new RectangleF(p.X - r, p.Y - r, r * 2, r * 2);
            using (var br = new SolidBrush(Color.White)) g.FillEllipse(br, rc);
            using (var pen = new Pen(c, w)) g.DrawEllipse(pen, rc);
        }

        private void DrawTooltip(Graphics g, int i, float px, Rectangle plot)
        {
            const int w = 248, h = 92;
            float bx = px - w - 14;
            if (bx < 4) bx = px + 14;
            if (bx + w > Width - 4) bx = Width - 4 - w;
            var box = new RectangleF(bx, plot.Y + 4, w, h);
            BcTheme.SoftShadow(g, box, 12);
            BcTheme.FillRound(g, box, 12, Color.White, Color.FromArgb(0xF1, 0xE6, 0xDD));
            int x = (int)box.X, y = (int)box.Y;
            BcTheme.DrawText(g, BcTheme.QuarterNames[i] + " / " + _year, BcTheme.F(8.5F, FontStyle.Bold), new Rectangle(x + 12, y + 7, w - 24, 18), BcTheme.Muted);

            var rows = new[]
            {
                new { L = "Tổng thu", V = BcTheme.Money(_thu[i]), C = BcTheme.Brand, VC = BcTheme.Text },
                new { L = "Giá vốn & HH", V = BcTheme.Money(_chi[i]), C = BcTheme.Amber, VC = BcTheme.Text },
                new { L = "Lợi nhuận gộp", V = BcTheme.SignedMoney(_ln[i]), C = BcTheme.Green, VC = _ln[i] >= 0 ? BcTheme.Green : BcTheme.Red }
            };
            for (int k = 0; k < rows.Length; k++)
            {
                int ry = y + 29 + k * 19;
                using (var br = new SolidBrush(rows[k].C)) g.FillEllipse(br, x + 12, ry + 5, 8, 8);
                BcTheme.DrawText(g, rows[k].L, BcTheme.F(8.5F), new Rectangle(x + 26, ry, 96, 18), BcTheme.Text2);
                BcTheme.DrawText(g, rows[k].V, BcTheme.F(8.5F, FontStyle.Bold), new Rectangle(x + 114, ry, w - 126, 18), rows[k].VC, TextFormatFlags.Right);
            }
        }

        private int HitQuarter(Point p)
        {
            var plot = Plot;
            if (p.X >= plot.X && p.X <= plot.Right && p.Y >= plot.Y - 4 && p.Y <= Height)
                return Math.Max(0, Math.Min(3, (int)((p.X - plot.X) / (plot.Width / 4f))));
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int h = HitQuarter(e.Location);
            if (h != _hover) { _hover = h; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { _hover = -1; Invalidate(); base.OnMouseLeave(e); }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  BIỂU ĐỒ CỘT ĐỨNG (TOP 5) – dùng cho Top 5 món ăn & Top 5 nhân viên
    //  Có nhãn giá trị trên đỉnh cột, 3 dòng nhãn trục X (hạng 01..05, tên, mã)
    //  và tooltip chi tiết khi rê chuột.
    // ───────────────────────────────────────────────────────────────────────
    public class BcColumnItem
    {
        public string Name;
        public string Code;
        public double Value;
        public string TooltipTitle;
        public string[] TooltipLabels;
        public string[] TooltipValues;
    }

    public class BcVerticalBarChart : BcControl
    {
        private List<BcColumnItem> _items = new List<BcColumnItem>();
        private RectangleF[] _slotRects = new RectangleF[0];
        private RectangleF[] _barRects = new RectangleF[0];
        private int _hover = -1;
        private Point _mouse;

        private const int L = 56, R = 16, T = 30, B = 84;

        public string EmptyText = "Chưa phát sinh doanh thu trong kỳ này";

        public BcVerticalBarChart() { Height = 320; }

        public void SetItems(List<BcColumnItem> items)
        {
            _items = items ?? new List<BcColumnItem>();
            _hover = -1;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Prepare(e);
            var plot = new Rectangle(L, T, Math.Max(1, Width - L - R), Math.Max(1, Height - T - B));
            if (plot.Width < 80 || plot.Height < 60) return;

            int n = _items.Count;
            _slotRects = new RectangleF[n];
            _barRects = new RectangleF[n];

            if (n == 0 || _items.All(x => x.Value <= 0))
            {
                using (var pen = new Pen(BcTheme.Grid))
                    g.DrawLine(pen, plot.X, plot.Bottom, plot.Right, plot.Bottom);
                BcTheme.DrawText(g, EmptyText, BcTheme.F(9.25F), plot, BcTheme.Muted, TextFormatFlags.HorizontalCenter);
                return;
            }

            double max = _items.Max(x => x.Value);
            double step = BcTheme.NiceStep(max, 4);
            double top = Math.Ceiling(max / step) * step;
            if (top <= 0) top = step * 4;
            float baseY = plot.Bottom;
            Func<double, float> Y = v => plot.Y + (float)(plot.Height * (1.0 - v / top));

            // Lưới ngang + nhãn trục Y
            var fAxis = BcTheme.F(8.25F);
            using (var pen = new Pen(BcTheme.Grid))
            {
                for (double v = 0; v <= top + step * 0.25; v += step)
                {
                    float y = Y(v);
                    g.DrawLine(pen, plot.X, y, plot.Right, y);
                    BcTheme.DrawText(g, BcTheme.MoneyAxis(v, step), fAxis,
                        new Rectangle(0, (int)y - 9, L - 10, 18), BcTheme.Axis, TextFormatFlags.Right);
                }
            }

            // Phân bổ cột đều, cân đối cho Top 5 (kể cả khi kỳ chỉ có 1–4 mục có doanh thu)
            int displaySlots = Math.Max(n, 5);
            float slotW = plot.Width / (float)displaySlots;
            float totalUsedW = slotW * n;
            float startX = plot.X + (plot.Width - totalUsedW) / 2f;
            float barW = Math.Min(64f, Math.Max(28f, slotW * 0.50f));

            var fVal = BcTheme.F(8.25F, FontStyle.Bold);
            var fRank = BcTheme.F(8.75F, FontStyle.Bold);
            var fName = BcTheme.F(8.5F, FontStyle.Bold);
            var fCode = BcTheme.F(7.75F);

            for (int i = 0; i < n; i++)
            {
                var it = _items[i];
                float sx = startX + i * slotW;
                float cx = sx + slotW / 2f;
                _slotRects[i] = new RectangleF(sx + 2, plot.Y - 16, slotW - 4, Height - plot.Y + 12);

                bool isHov = i == _hover;
                if (isHov)
                {
                    BcTheme.FillRound(g, new RectangleF(sx + 3, plot.Y - 4, slotW - 6, plot.Height + 6), 10,
                        Color.FromArgb(14, BcTheme.Brand.R, BcTheme.Brand.G, BcTheme.Brand.B));
                }

                float barH = it.Value > 0 ? Math.Max(6f, baseY - Y(it.Value)) : 0f;
                float barY = baseY - barH;
                var barRect = new RectangleF(cx - barW / 2f, barY, barW, barH);
                _barRects[i] = barRect;

                Color barColor = BcTheme.Top5Colors[Math.Min(i, BcTheme.Top5Colors.Length - 1)];

                if (barH > 0)
                {
                    using (var barPath = BcTheme.RoundTop(barRect, 8.5f, 2f))
                    using (var br = new SolidBrush(barColor))
                        g.FillPath(br, barPath);
                }

                // Nhãn giá trị trên đỉnh cột
                BcTheme.DrawText(g, BcTheme.MoneyCompact(it.Value), fVal,
                    new Rectangle((int)(sx - 4), (int)barY - 21, (int)slotW + 8, 18),
                    (i == 0 || isHov) ? BcTheme.Brand : BcTheme.Text2,
                    TextFormatFlags.HorizontalCenter);

                // Nhãn trục X: Hạng 01..05, Tên (tối đa 2 dòng), Mã
                int xRect = (int)sx + 2;
                int wRect = Math.Max(20, (int)slotW - 4);
                BcTheme.DrawText(g, (i + 1).ToString("00", BcTheme.Num), fRank,
                    new Rectangle(xRect, (int)baseY + 8, wRect, 17),
                    i < 3 ? BcTheme.Brand : BcTheme.Muted,
                    TextFormatFlags.HorizontalCenter);

                var nameRect = new Rectangle(xRect, (int)baseY + 26, wRect, 32);
                TextRenderer.DrawText(g, it.Name ?? "", fName, nameRect,
                    isHov ? BcTheme.Brand : BcTheme.Text,
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter
                    | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

                BcTheme.DrawText(g, it.Code ?? "", fCode,
                    new Rectangle(xRect, (int)baseY + 60, wRect, 16),
                    BcTheme.Axis,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            }

            if (_hover >= 0 && _hover < n)
                DrawTooltip(g, _items[_hover], _barRects[_hover]);
        }

        private void DrawTooltip(Graphics g, BcColumnItem it, RectangleF barRect)
        {
            int rows = (it.TooltipLabels != null && it.TooltipValues != null)
                ? Math.Min(it.TooltipLabels.Length, it.TooltipValues.Length)
                : 0;
            string title = !string.IsNullOrEmpty(it.TooltipTitle) ? it.TooltipTitle : (it.Name ?? "");

            var fTitle = BcTheme.F(8.75F, FontStyle.Bold);
            var fLbl = BcTheme.F(8.25F);
            var fVal = BcTheme.F(8.25F, FontStyle.Bold);

            int w = BcTheme.Measure(title, fTitle) + 28;
            for (int k = 0; k < rows; k++)
            {
                int rw = BcTheme.Measure(it.TooltipLabels[k], fLbl) + BcTheme.Measure(it.TooltipValues[k], fVal) + 38;
                if (rw > w) w = rw;
            }
            w = Math.Max(190, Math.Min(Width - 16, w));
            int h = 32 + rows * 18 + 8;

            int x = (int)(barRect.Right + 12);
            if (x + w > Width - 6) x = (int)(barRect.Left - 12 - w);
            if (x < 6) x = Math.Max(6, Math.Min(_mouse.X - w / 2, Width - w - 6));
            int y = Math.Max(6, Math.Min((int)barRect.Y, Height - h - 6));

            var box = new RectangleF(x, y, w, h);
            BcTheme.SoftShadow(g, box, 11);
            BcTheme.FillRound(g, box, 11, Color.White, BcTheme.BrandBorder);

            BcTheme.DrawText(g, title, fTitle, new Rectangle(x + 12, y + 7, w - 24, 18), BcTheme.Text, TextFormatFlags.EndEllipsis);
            for (int k = 0; k < rows; k++)
            {
                int ry = y + 28 + k * 18;
                BcTheme.DrawText(g, it.TooltipLabels[k], fLbl, new Rectangle(x + 12, ry, w / 2, 18), BcTheme.Muted);
                BcTheme.DrawText(g, it.TooltipValues[k], fVal, new Rectangle(x + 12, ry, w - 24, 18),
                    k == 0 ? BcTheme.Brand : BcTheme.Text, TextFormatFlags.Right);
            }
        }

        private int Hit(Point p)
        {
            for (int i = 0; i < _slotRects.Length; i++)
                if (_slotRects[i].Contains(p)) return i;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            _mouse = e.Location;
            int h = Hit(e.Location);
            if (h != _hover) { _hover = h; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { _hover = -1; Invalidate(); base.OnMouseLeave(e); }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  13. BIỂU ĐỒ CỘT NHÓM ĐA KỲ (GROUPED BAR CHART + LEGEND + TOOLTIP)
    // ═══════════════════════════════════════════════════════════════════════

    public sealed class BcSeriesData
    {
        public string Name;
        public Color Color;
        public double[] Values;
    }

    public sealed class BcGroupedBarChart : Control
    {
        public static readonly Color[] Palette =
        {
            BcTheme.Brand,                      // Cam đất đậm (#C2410C)
            BcTheme.Amber,                      // Vàng nghệ ấm (#E59E2B)
            BcTheme.Green,                      // Xanh lá trầm (#15803D)
            ColorTranslator.FromHtml("#8B5A2B"),// Nâu ấm
            BcTheme.Brand2                      // Cam sáng (#EA7A3B)
        };

        private string[] _categories = Array.Empty<string>();
        private List<BcSeriesData> _series = new List<BcSeriesData>();
        private RectangleF[] _groupRects = Array.Empty<RectangleF>();
        private int _hoverGroup = -1;
        private Point _mouse;

        public string EmptyText = "Chưa có dữ liệu phát sinh trong kỳ này";
        public string FooterNote = "";

        public BcGroupedBarChart()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        public void SetData(string[] categories, List<BcSeriesData> series, string footerNote = "")
        {
            _categories = categories ?? Array.Empty<string>();
            _series = series ?? new List<BcSeriesData>();
            FooterNote = footerNote ?? "";
            _hoverGroup = -1;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            int catCount = _categories.Length;
            int serCount = _series.Count;
            bool hasAny = catCount > 0 && serCount > 0 && _series.Any(s => s.Values != null && s.Values.Any(v => Math.Abs(v) > 0.01));

            if (!hasAny)
            {
                BcTheme.DrawText(g, EmptyText, BcTheme.F(9.5F), new Rectangle(10, 0, Width - 20, Height), BcTheme.Muted, TextFormatFlags.HorizontalCenter);
                _groupRects = Array.Empty<RectangleF>();
                return;
            }

            // 1. Đo vùng chú giải (Legend) phía dưới để chừa đủ chiều cao
            var fLegend = BcTheme.F(8.5F);
            var fFooter = BcTheme.F(8F);
            int footerH = string.IsNullOrEmpty(FooterNote) ? 0 : 18;
            var legendLines = LayoutLegend(Width - 20, fLegend);
            int legendH = legendLines.Count * 22 + 8;

            int padLeft = 58;
            int padRight = 14;
            int padTop = 14;
            int axisLabelH = 24;
            int plotW = Math.Max(60, Width - padLeft - padRight);
            int plotH = Math.Max(90, Height - padTop - axisLabelH - legendH - footerH - 8);
            int plotTop = padTop;
            int plotBottom = plotTop + plotH;

            // 2. Tính thang đo Y (hỗ trợ cả giá trị âm nếu lợi nhuận âm)
            double maxVal = 0;
            double minVal = 0;
            foreach (var s in _series)
            {
                if (s.Values == null) continue;
                for (int i = 0; i < Math.Min(catCount, s.Values.Length); i++)
                {
                    if (s.Values[i] > maxVal) maxVal = s.Values[i];
                    if (s.Values[i] < minVal) minVal = s.Values[i];
                }
            }
            if (maxVal <= 0 && minVal >= 0) maxVal = 100000;
            double niceMax = NiceCeil(maxVal);
            double niceMin = minVal < 0 ? -NiceCeil(-minVal) : 0;
            double span = Math.Max(1, niceMax - niceMin);

            Func<double, float> toY = val => (float)(plotTop + (niceMax - val) / span * plotH);
            float zeroY = toY(0);

            // 3. Vẽ đường lưới ngang + nhãn trục Y
            int steps = 4;
            var fAxis = BcTheme.F(8F);
            using (var gridPen = new Pen(BcTheme.Grid, 1f) { DashStyle = DashStyle.Dot })
            using (var zeroPen = new Pen(BcTheme.Line, 1.2f))
            {
                for (int i = 0; i <= steps; i++)
                {
                    double val = niceMin + span * i / steps;
                    float y = toY(val);
                    g.DrawLine(Math.Abs(val) < 0.01 ? zeroPen : gridPen, padLeft, y, padLeft + plotW, y);
                    string lbl = FormatAxisVal(val);
                    BcTheme.DrawText(g, lbl, fAxis, new Rectangle(0, (int)y - 9, padLeft - 8, 18), BcTheme.Axis, TextFormatFlags.Right);
                }
                if (niceMin < 0)
                    g.DrawLine(zeroPen, padLeft, zeroY, padLeft + plotW, zeroY);
            }

            // 4. Vẽ các nhóm cột bo tròn
            _groupRects = new RectangleF[catCount];
            float slotW = (float)plotW / catCount;
            float groupPad = Math.Max(4f, slotW * (catCount > 6 ? 0.14f : 0.20f));
            float innerGroupW = Math.Max(6f, slotW - groupPad * 2f);
            float barGap = serCount > 1 ? Math.Max(1.5f, Math.Min(4f, innerGroupW * 0.08f)) : 0f;
            float barW = Math.Max(3f, Math.Min(28f, (innerGroupW - barGap * (serCount - 1)) / serCount));
            float actualGroupW = barW * serCount + barGap * (serCount - 1);

            for (int c = 0; c < catCount; c++)
            {
                float slotX = padLeft + c * slotW;
                _groupRects[c] = new RectangleF(slotX, plotTop, slotW, plotH + axisLabelH);

                if (c == _hoverGroup)
                {
                    using (var hb = new SolidBrush(Color.FromArgb(14, BcTheme.Brand)))
                        g.FillRectangle(hb, slotX + 2, plotTop, slotW - 4, plotH);
                }

                float startX = slotX + (slotW - actualGroupW) / 2f;
                for (int s = 0; s < serCount; s++)
                {
                    double v = (_series[s].Values != null && c < _series[s].Values.Length) ? _series[s].Values[c] : 0;
                    float bx = startX + s * (barW + barGap);
                    float yVal = toY(v);
                    float by = Math.Min(yVal, zeroY);
                    float bh = Math.Abs(yVal - zeroY);

                    if (bh > 0.5f)
                    {
                        float hDraw = Math.Max(2f, bh);
                        float rad = Math.Min(4.5f, barW / 2f);
                        var rect = new RectangleF(bx, by, barW, hDraw);
                        Color col = (c == _hoverGroup) ? ControlPaint.Light(_series[s].Color, 0.08f) : _series[s].Color;
                        if (hDraw > rad * 1.5f)
                            BcTheme.FillRound(g, rect, rad, col);
                        else
                        {
                            using (var br = new SolidBrush(col)) g.FillRectangle(br, rect);
                        }
                    }
                }

                // Nhãn trục X
                BcTheme.DrawText(g, _categories[c], fAxis,
                    new Rectangle((int)slotX, plotBottom + 4, Math.Max(12, (int)slotW), axisLabelH - 4),
                    c == _hoverGroup ? BcTheme.Text : BcTheme.Axis,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            }

            // 5. Vẽ Legend căn giữa phía dưới
            int ly = plotBottom + axisLabelH + 6;
            foreach (var line in legendLines)
            {
                int totalW = line.Sum(it => it.Width) + Math.Max(0, line.Count - 1) * 14;
                int lx = Math.Max(10, (Width - totalW) / 2);
                foreach (var it in line)
                {
                    using (var br = new SolidBrush(it.Color))
                        g.FillEllipse(br, lx, ly + 5, 10, 10);
                    BcTheme.DrawText(g, it.Name, fLegend, new Rectangle(lx + 15, ly, it.Width - 15, 20), BcTheme.Text2, TextFormatFlags.EndEllipsis);
                    lx += it.Width + 14;
                }
                ly += 22;
            }

            if (!string.IsNullOrEmpty(FooterNote))
            {
                BcTheme.DrawText(g, FooterNote, fFooter, new Rectangle(10, Height - footerH - 2, Width - 20, footerH), BcTheme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            }

            // 6. Vẽ Tooltip khi rê chuột
            if (_hoverGroup >= 0 && _hoverGroup < catCount)
                DrawGroupTooltip(g, _hoverGroup);
        }

        private sealed class LegendItem { public string Name; public Color Color; public int Width; }

        private List<List<LegendItem>> LayoutLegend(int maxWidth, Font f)
        {
            var lines = new List<List<LegendItem>>();
            var cur = new List<LegendItem>();
            int curW = 0;

            foreach (var s in _series)
            {
                string name = s.Name ?? "";
                int itemW = Math.Min(190, BcTheme.Measure(name, f) + 20);
                if (cur.Count > 0 && curW + 14 + itemW > maxWidth)
                {
                    lines.Add(cur);
                    cur = new List<LegendItem>();
                    curW = 0;
                }
                cur.Add(new LegendItem { Name = name, Color = s.Color, Width = itemW });
                curW += (cur.Count > 1 ? 14 : 0) + itemW;
            }
            if (cur.Count > 0) lines.Add(cur);
            return lines;
        }

        private void DrawGroupTooltip(Graphics g, int c)
        {
            string title = _categories[c];
            var fTitle = BcTheme.F(8.75F, FontStyle.Bold);
            var fLbl = BcTheme.F(8.25F);
            var fVal = BcTheme.F(8.25F, FontStyle.Bold);

            int w = BcTheme.Measure(title, fTitle) + 28;
            foreach (var s in _series)
            {
                double v = (s.Values != null && c < s.Values.Length) ? s.Values[c] : 0;
                string vs = v.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";
                int rw = 16 + Math.Min(160, BcTheme.Measure(s.Name ?? "", fLbl)) + 16 + BcTheme.Measure(vs, fVal) + 24;
                if (rw > w) w = rw;
            }
            w = Math.Max(195, Math.Min(Width - 16, w));
            int h = 32 + _series.Count * 19 + 8;

            var grp = _groupRects[c];
            int x = (int)(grp.Right + 8);
            if (x + w > Width - 6) x = (int)(grp.Left - 8 - w);
            if (x < 6) x = Math.Max(6, Math.Min(_mouse.X - w / 2, Width - w - 6));
            int y = Math.Max(6, Math.Min(_mouse.Y - h / 2, Height - h - 6));

            var box = new RectangleF(x, y, w, h);
            BcTheme.SoftShadow(g, box, 10);
            BcTheme.FillRound(g, box, 10, Color.White, BcTheme.BrandBorder);

            BcTheme.DrawText(g, title, fTitle, new Rectangle(x + 12, y + 7, w - 24, 18), BcTheme.Text, TextFormatFlags.EndEllipsis);
            for (int i = 0; i < _series.Count; i++)
            {
                var s = _series[i];
                double v = (s.Values != null && c < s.Values.Length) ? s.Values[c] : 0;
                string vs = v.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";
                int ry = y + 28 + i * 19;
                using (var br = new SolidBrush(s.Color)) g.FillEllipse(br, x + 12, ry + 5, 8, 8);
                int valW = BcTheme.Measure(vs, fVal) + 6;
                BcTheme.DrawText(g, s.Name ?? "", fLbl, new Rectangle(x + 24, ry, Math.Max(40, w - 36 - valW), 18), BcTheme.Text2, TextFormatFlags.EndEllipsis);
                BcTheme.DrawText(g, vs, fVal, new Rectangle(x + 12, ry, w - 24, 18), BcTheme.Text, TextFormatFlags.Right);
            }
        }

        private static double NiceCeil(double max)
        {
            if (max <= 0) return 1000;
            double mag = Math.Pow(10, Math.Floor(Math.Log10(max)));
            double norm = max / mag;
            double nice = norm <= 1.2 ? 1.2 : norm <= 1.5 ? 1.5 : norm <= 2 ? 2 : norm <= 2.5 ? 2.5 : norm <= 3 ? 3 : norm <= 4 ? 4 : norm <= 5 ? 5 : norm <= 6 ? 6 : norm <= 8 ? 8 : 10;
            return nice * mag;
        }

        private static string FormatAxisVal(double v)
        {
            double abs = Math.Abs(v);
            string sign = v < 0 ? "-" : "";
            if (abs < 0.01) return "0 đ";
            if (abs >= 1_000_000_000) return sign + (abs / 1_000_000_000d).ToString("0.#", CultureInfo.InvariantCulture) + " tỷ";
            if (abs >= 1_000_000) return sign + (abs / 1_000_000d).ToString("0.#", CultureInfo.InvariantCulture) + " tr";
            if (abs >= 1_000) return sign + (abs / 1_000d).ToString("0.#", CultureInfo.InvariantCulture) + " k";
            return sign + abs.ToString("0", CultureInfo.InvariantCulture);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            _mouse = e.Location;
            int found = -1;
            for (int i = 0; i < _groupRects.Length; i++)
            {
                if (_groupRects[i].Contains(e.Location)) { found = i; break; }
            }
            if (found != _hoverGroup)
            {
                _hoverGroup = found;
                Invalidate();
            }
            else if (_hoverGroup >= 0)
            {
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hoverGroup = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }
    }
}
