using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Models;

namespace RestaurantCRM.AdminApp.Helpers
{
    /// <summary>
    /// In một bảng dữ liệu ra máy in (xem trước → In): khổ A4, tự xoay ngang khi nhiều cột,
    /// tự ngắt trang, lặp dòng tiêu đề cột ở mỗi trang, đánh số trang.
    /// </summary>
    public static class GridPrinter
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        public static void Preview(IWin32Window owner, BangDuLieuDto bang)
        {
            if (bang == null || bang.Cot.Count == 0) return;

            string[][] cells = bang.Dong.Select(d => bang.Cot.Select((c, i) => DinhDang(i < d.Count ? d[i] : null, c.Kieu)).ToArray()).ToArray();
            string[] header = bang.Cot.Select(c => c.TieuDe ?? "").ToArray();
            bool ngang = bang.Cot.Count > 6;

            using (var doc = new PrintDocument { DocumentName = bang.TieuDe })
            {
                doc.DefaultPageSettings.Landscape = ngang;
                var a4 = doc.PrinterSettings.PaperSizes.Cast<PaperSize>().FirstOrDefault(p => p.Kind == PaperKind.A4);
                if (a4 != null) doc.DefaultPageSettings.PaperSize = a4;
                doc.DefaultPageSettings.Margins = new Margins(40, 40, 45, 45);

                int dongKe = 0, trang = 0;
                string thoiGian = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                doc.BeginPrint += (s, e) => { dongKe = 0; trang = 0; };
                doc.PrintPage += (s, e) =>
                {
                    trang++;
                    dongKe = VeTrang(e, bang, header, cells, dongKe, trang, thoiGian);
                    e.HasMorePages = dongKe < cells.Length;
                };

                using (var dlg = new PrintPreviewDialog
                {
                    Document = doc,
                    UseAntiAlias = true,
                    Width = ngang ? 1100 : 820,
                    Height = 860,
                    StartPosition = FormStartPosition.CenterParent,
                    Text = "Xem trước khi in – " + bang.TieuDe
                })
                {
                    // Nút In trên thanh công cụ in thẳng máy in mặc định → thêm nút chọn máy in
                    var tool = dlg.Controls.OfType<ToolStrip>().FirstOrDefault();
                    if (tool != null)
                    {
                        var chon = new ToolStripButton("Chọn máy in…") { DisplayStyle = ToolStripItemDisplayStyle.Text };
                        chon.Click += (s, e) =>
                        {
                            using (var pd = new PrintDialog { Document = doc, UseEXDialog = true, AllowSomePages = false })
                            {
                                if (pd.ShowDialog(dlg) == DialogResult.OK) doc.Print();
                            }
                        };
                        tool.Items.Insert(1, chon);
                    }
                    dlg.ShowDialog(owner);
                }
            }
        }

        /// <summary>Vẽ một trang bắt đầu từ dòng <paramref name="tu"/>; trả về chỉ số dòng kế tiếp chưa in.</summary>
        private static int VeTrang(PrintPageEventArgs e, BangDuLieuDto bang, string[] header, string[][] cells, int tu, int trang, string thoiGian)
        {
            var g = e.Graphics;
            var m = e.MarginBounds;
            float y = m.Top;
            int n = header.Length;
            string family = ThemeManager.FontFamily;

            using (var fTitle = new Font(family, 13F, FontStyle.Bold))
            using (var fSub = new Font(family, 8.5F, FontStyle.Italic))
            using (var fHead = new Font(family, n > 10 ? 7F : 8F, FontStyle.Bold))
            using (var fCell = new Font(family, n > 10 ? 7F : 8F))
            using (var fFoot = new Font(family, 7.5F))
            using (var pen = new Pen(Color.FromArgb(203, 213, 225)))
            using (var headBg = new SolidBrush(Color.FromArgb(37, 99, 235)))
            using (var zebra = new SolidBrush(Color.FromArgb(241, 245, 249)))
            {
                if (trang == 1)
                {
                    g.DrawString(bang.TieuDe ?? "", fTitle, Brushes.Black, m.Left, y);
                    y += fTitle.GetHeight(g) + 2;
                    if (!string.IsNullOrWhiteSpace(bang.PhuDe))
                    {
                        var sz = g.MeasureString(bang.PhuDe, fSub, m.Width);
                        g.DrawString(bang.PhuDe, fSub, Brushes.DimGray, new RectangleF(m.Left, y, m.Width, sz.Height));
                        y += sz.Height + 2;
                    }
                    g.DrawString("In lúc: " + thoiGian + "   ·   Số dòng: " + cells.Length.ToString("N0", Vi), fSub, Brushes.Gray, m.Left, y);
                    y += fSub.GetHeight(g) + 8;
                }

                float[] w = DoRongCot(g, header, cells, fCell, m.Width);
                var fmtL = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, LineAlignment = StringAlignment.Center };
                var fmtR = new StringFormat(fmtL) { Alignment = StringAlignment.Far };
                var fmtC = new StringFormat(fmtL) { Alignment = StringAlignment.Center };
                const float pad = 3f;

                // Dòng tiêu đề cột (lặp lại ở mỗi trang)
                float hh = header.Select((h, i) => g.MeasureString(h, fHead, (int)(w[i] - 2 * pad)).Height).Max() + 2 * pad;
                float x = m.Left;
                g.FillRectangle(headBg, m.Left, y, w.Sum(), hh);
                for (int i = 0; i < n; i++)
                {
                    g.DrawString(header[i], fHead, Brushes.White, new RectangleF(x + pad, y, w[i] - 2 * pad, hh), fmtC);
                    g.DrawRectangle(pen, x, y, w[i], hh);
                    x += w[i];
                }
                y += hh;

                float day = m.Bottom - fFoot.GetHeight(g) - 6;
                int r = tu;
                for (; r < cells.Length; r++)
                {
                    float rh = 0;
                    for (int i = 0; i < n; i++)
                    {
                        float hCell = g.MeasureString(cells[r][i] ?? "", fCell, (int)(w[i] - 2 * pad)).Height;
                        rh = Math.Max(rh, Math.Min(hCell, fCell.GetHeight(g) * 3)); // tối đa 3 dòng chữ mỗi ô
                    }
                    rh += 2 * pad;
                    if (y + rh > day && r > tu) break;

                    if ((r - tu) % 2 == 1) g.FillRectangle(zebra, m.Left, y, w.Sum(), rh);
                    x = m.Left;
                    for (int i = 0; i < n; i++)
                    {
                        var fmt = bang.Cot[i].Kieu == KieuCot.So ? fmtR : bang.Cot[i].Kieu == KieuCot.Ngay ? fmtC : fmtL;
                        g.DrawString(cells[r][i] ?? "", fCell, Brushes.Black, new RectangleF(x + pad, y + pad, w[i] - 2 * pad, rh - 2 * pad), fmt);
                        g.DrawRectangle(pen, x, y, w[i], rh);
                        x += w[i];
                    }
                    y += rh;
                }

                if (r >= cells.Length && !string.IsNullOrWhiteSpace(bang.GhiChuCuoi) && y + 30 < day)
                {
                    using (var fB = new Font(family, 9F, FontStyle.Bold))
                        g.DrawString(bang.GhiChuCuoi, fB, Brushes.Black, m.Left, y + 10);
                }

                g.DrawString("Trang " + trang, fFoot, Brushes.Gray, new RectangleF(m.Left, m.Bottom - fFoot.GetHeight(g), m.Width, fFoot.GetHeight(g)),
                    new StringFormat { Alignment = StringAlignment.Center });
                return r;
            }
        }

        /// <summary>Chia bề rộng trang theo độ dài nội dung (mẫu 200 dòng đầu), có chặn trên/dưới.</summary>
        private static float[] DoRongCot(Graphics g, string[] header, string[][] cells, Font f, float tong)
        {
            int n = header.Length;
            var w = new float[n];
            for (int i = 0; i < n; i++)
            {
                float max = g.MeasureString(header[i], f).Width;
                foreach (var row in cells.Take(200))
                    max = Math.Max(max, g.MeasureString(row[i] ?? "", f).Width);
                w[i] = Math.Max(40f, Math.Min(max + 8, 260f));
            }
            float sum = w.Sum();
            return w.Select(x => x / sum * tong).ToArray();
        }

        private static string DinhDang(string v, KieuCot kieu)
        {
            if (string.IsNullOrWhiteSpace(v)) return "";
            double so;
            DateTime ngay;
            if (kieu == KieuCot.So && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out so))
                return so.ToString(so == Math.Floor(so) ? "#,##0" : "#,##0.##", Vi);
            if (kieu == KieuCot.Ngay && DateTime.TryParse(v, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out ngay))
                return ngay.ToString(ngay.TimeOfDay == TimeSpan.Zero ? "dd/MM/yyyy" : "dd/MM/yyyy HH:mm");
            return v;
        }
    }
}
