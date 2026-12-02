using System;
using System.Drawing;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Helpers;

namespace RestaurantCRM.AdminApp.Controls
{
    // ───────────────────────────────────────────────────────────────────────
    //  THẺ KPI GỌN (lấy dữ liệu từ một Label nguồn: "Tiêu đề: giá trị")
    // ───────────────────────────────────────────────────────────────────────
    public class KpiTile : RoundedPanel
    {
        private string _caption = "";
        private string _value = "";
        private Color _accent;
        private readonly string _fixedCaption;
        private bool _accentAuto;

        public KpiTile(Label source, string fixedCaption = null, Color? accent = null)
        {
            _fixedCaption = fixedCaption;
            Radius = 14; Shadow = 8;
            FillColor = Color.White;
            BorderColor = Color.FromArgb(120, ThemeManager.Line);
            Margin = new Padding(0);
            DoubleBuffered = true;
            _accent = accent ?? (source != null && source.Tag is Color ? (Color)source.Tag : Color.Empty);
            if (source != null)
            {
                source.Visible = false;
                if (source.Parent != null) source.Parent.Controls.Remove(source);
                Controls.Add(source);
                source.TextChanged += (s, e) => Parse(source.Text);
                Parse(source.Text);
            }
        }

        public void Parse(string text)
        {
            string t = SkinUtil.CleanText(text ?? "");
            if (_fixedCaption != null) { _caption = _fixedCaption; _value = t; }
            else
            {
                int i = t.LastIndexOf(':');
                if (i > 0) { _caption = t.Substring(0, i).Trim(); _value = t.Substring(i + 1).Trim(); }
                else { _caption = ""; _value = t; }
            }
            if (_accent == Color.Empty || _accentAuto) { _accent = AutoAccent(_caption); _accentAuto = true; }
            Invalidate();
        }

        internal static Color AutoAccent(string caption)
        {
            string c = (caption ?? "").ToLowerInvariant();
            if (c.Contains("hủy") || c.Contains("hết") || c.Contains("ngừng")) return ThemeManager.Red;
            if (c.Contains("chờ") || c.Contains("sắp")) return ThemeManager.Amber;
            if (c.Contains("hoàn thành") || c.Contains("đủ") || c.Contains("đang kinh doanh") || c.Contains("đang nhập") || c.Contains("đang áp dụng")) return ThemeManager.Green;
            if (c.Contains("giao") || c.Contains("đang")) return ThemeManager.Sky;
            return ThemeManager.Primary;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var r = CardRect;
            if (r.Width <= 10 || r.Height <= 10) return;

            const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            const TextFormatFlags measureFlags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

            int padX = 16;
            int leftX = r.X + padX;
            int barW = 4;
            int capX = leftX + barW + 8;
            int capW = Math.Max(20, r.Width - (capX - r.X) - padX);
            int valW = Math.Max(20, r.Width - padX * 2);

            string capText = (_caption ?? "").ToUpper();
            string valText = _value ?? "";

            using (var fCap = new Font(ThemeManager.FontFamily, 8F, FontStyle.Bold))
            {
                int capH = Math.Max(14, TextRenderer.MeasureText(g, capText.Length > 0 ? capText : "A", fCap, Size.Empty, measureFlags).Height);

                // Tự co cỡ chữ số để vừa khít chiều ngang khung, không bị cắt hay tràn lề
                float fontSize = 16.5F;
                Font fVal = new Font(ThemeManager.FontFamily, fontSize, FontStyle.Bold);
                try
                {
                    if (!string.IsNullOrEmpty(valText))
                    {
                        while (fontSize > 11F && TextRenderer.MeasureText(g, valText, fVal, Size.Empty, measureFlags).Width > valW)
                        {
                            fVal.Dispose();
                            fontSize -= 0.75F;
                            fVal = new Font(ThemeManager.FontFamily, fontSize, FontStyle.Bold);
                        }
                    }

                    int valH = Math.Max(22, TextRenderer.MeasureText(g, valText.Length > 0 ? valText : "0", fVal, Size.Empty, measureFlags).Height);
                    int gap = 4;
                    int totalContentH = capH + gap + valH;
                    int topY = r.Y + Math.Max(6, (r.Height - totalContentH) / 2);
                    int valY = topY + capH + gap;

                    // Vạch màu nhỏ căn giữa theo dòng tiêu đề
                    int barH = Math.Max(12, capH - 2);
                    using (var path = SkinUtil.Round(new RectangleF(leftX, topY + (capH - barH) / 2f, barW, barH), 2))
                    using (var br = new SolidBrush(_accent))
                        g.FillPath(br, path);

                    // Tiêu đề KPI
                    TextRenderer.DrawText(g, capText, fCap,
                        new Rectangle(capX, topY, capW, capH),
                        ThemeManager.Muted, flags);

                    // Giá trị KPI (căn thẳng mép trái với vạch màu, cách đều lề trên/dưới)
                    TextRenderer.DrawText(g, valText, fVal,
                        new Rectangle(leftX, valY, valW, valH),
                        ThemeManager.Ink, flags);
                }
                finally
                {
                    fVal.Dispose();
                }
            }
        }
    }
}
