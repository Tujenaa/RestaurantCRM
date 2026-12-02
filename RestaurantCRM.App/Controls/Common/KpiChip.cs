using System.Drawing;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Helpers;

namespace RestaurantCRM.AdminApp.Controls
{
    // ───────────────────────────────────────────────────────────────────────
    //  CHIP SỐ LIỆU GỌN (thay cho thẻ KPI cao 96px): "Tổng: 120 đơn"
    //  Phản chiếu một Label nguồn giống KpiTile: code cũ gán .Text cho nhãn nguồn, chip tự cập nhật.
    // ───────────────────────────────────────────────────────────────────────
    public class KpiChip : Label
    {
        private readonly string _fixedCaption;
        private readonly Color? _accent;

        /// <param name="source">Nhãn nguồn: "Tiêu đề: giá trị", hoặc chỉ giá trị nếu có fixedCaption.</param>
        /// <param name="fixedCaption">Tiêu đề cố định (nhãn nguồn chỉ chứa số).</param>
        /// <param name="accent">Màu nhấn; bỏ trống thì lấy Tag / ForeColor của nguồn hoặc tự đoán theo tiêu đề.</param>
        public KpiChip(Label source, string fixedCaption = null, Color? accent = null)
        {
            _fixedCaption = fixedCaption;
            AutoSize = true;
            UseMnemonic = false;
            Font = new Font(ThemeManager.FontFamily, 8.5F, FontStyle.Bold);
            Padding = new Padding(10, 4, 10, 4);
            Margin = new Padding(0, 0, 8, 0);

            if (accent.HasValue) _accent = accent;
            else if (source != null && source.Tag is Color) _accent = (Color)source.Tag;
            else if (source != null && IsCustomColor(source.ForeColor)) _accent = source.ForeColor;

            if (source != null)
            {
                source.Visible = false;
                if (source.Parent != null) source.Parent.Controls.Remove(source);
                Controls.Add(source);
                source.TextChanged += (s, e) => Sync(source.Text);
                Sync(source.Text);
            }
        }

        private static bool IsCustomColor(Color c)
        {
            int argb = c.ToArgb();
            return argb != SystemColors.ControlText.ToArgb() && argb != Color.Black.ToArgb() && argb != Color.Empty.ToArgb();
        }

        private void Sync(string text)
        {
            string t = SkinUtil.CleanText(text ?? "").Trim();
            string caption;
            if (_fixedCaption != null)
            {
                caption = _fixedCaption;
                Text = _fixedCaption + ": " + t;
            }
            else
            {
                int i = t.LastIndexOf(':');
                caption = i > 0 ? t.Substring(0, i).Trim() : t;
                Text = t;
            }
            Color accent = _accent ?? KpiTile.AutoAccent(caption);
            if (accent.ToArgb() == ThemeManager.Ink.ToArgb()) accent = ThemeManager.Ink2;
            ForeColor = accent;
            BackColor = ThemeManager.SoftFor(accent);
        }
    }

    /// <summary>Hàng chip số liệu: 1 dòng ~34px, dock trên cùng.</summary>
    public static class KpiStrip
    {
        public const int Height = 34;

        public static FlowLayoutPanel Create(params Control[] chips)
        {
            var strip = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = Height,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = ThemeManager.Bg,
                Padding = new Padding(2, 2, 0, 6),
                Margin = new Padding(0)
            };
            if (chips != null) strip.Controls.AddRange(chips);
            return strip;
        }
    }
}
