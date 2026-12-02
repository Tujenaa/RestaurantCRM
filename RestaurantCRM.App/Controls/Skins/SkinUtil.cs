using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Helpers;

namespace RestaurantCRM.AdminApp.Controls
{
    internal static class SkinUtil
    {
        /// <summary>Màu nền thực tế phía sau control (xuyên qua các control trong suốt).</summary>
        public static Color Backdrop(Control c)
        {
            var p = c.Parent;
            while (p != null)
            {
                var rp = p as RoundedPanel;
                if (rp != null) return rp.FillColor;
                if (p.BackColor.A == 255) return p.BackColor;
                p = p.Parent;
            }
            return ThemeManager.Bg;
        }

        public static void EnableDoubleBuffer(Control c)
        {
            try
            {
                typeof(Control).InvokeMember("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                    null, c, new object[] { true });
            }
            catch { }
        }

        /// <summary>Bỏ emoji / ký hiệu ở đầu chữ (vd "🔄 Làm Mới" -> "Làm Mới").</summary>
        public static string CleanText(string s)
        {
            if (string.IsNullOrEmpty(s)) return s ?? "";
            int i = 0;
            while (i < s.Length)
            {
                char ch = s[i];
                if (char.IsLetterOrDigit(ch)) break;
                i++;
            }
            string r = s.Substring(i).Trim();
            // bỏ emoji cuối chữ (vd "Bán chạy 🔥")
            int j = r.Length;
            while (j > 0 && (char.IsSurrogate(r[j - 1]) || r[j - 1] == '️' || r[j - 1] == ' ')) j--;
            return r.Substring(0, j);
        }

        public static GraphicsPath Round(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Max(1f, radius * 2);
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
