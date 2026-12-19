using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using RestaurantCRM.App.Models;

namespace RestaurantCRM.App.Helpers
{
    /// <summary>
    /// In hóa đơn bán hàng khổ giấy nhiệt K80 (80mm), có hộp Xem trước trước khi in.
    /// Đơn vị vẽ: 1/100 inch (mặc định của máy in). 80mm ≈ 315.
    /// </summary>
    public static class HoaDonPrinter
    {
        public static string TenNhaHang = "NHÀ HÀNG RESTAURANT CRM";
        public static string DongPhu = "Cảm ơn quý khách – Hẹn gặp lại!";

        private const int PaperWidth = 315;   // 80mm
        private const int Margin = 14;        // ≈ 3.5mm mỗi bên
        private const int ContentWidth = PaperWidth - Margin * 2;

        public static void Preview(IWin32Window owner, HoaDonDto item, HoaDonDetailDto detail)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (detail == null) throw new ArgumentNullException(nameof(detail));

            // Đo trước chiều cao để tạo khổ giấy vừa đúng nội dung (giấy cuộn)
            int height;
            using (var bmp = new Bitmap(1, 1))
            using (var g = Graphics.FromImage(bmp))
            {
                g.PageUnit = GraphicsUnit.Inch;
                g.PageScale = 0.01f;
                height = (int)Math.Ceiling(Render(g, item, detail, false)) + Margin;
            }

            using (var doc = new PrintDocument { DocumentName = "HoaDon_" + item.MaHoaDon })
            {
                doc.DefaultPageSettings.PaperSize = new PaperSize("K80", PaperWidth, Math.Max(250, height));
                doc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                doc.PrintPage += (s, e) =>
                {
                    Render(e.Graphics, item, detail, true);
                    e.HasMorePages = false;
                };

                using (var dlg = new PrintPreviewDialog
                {
                    Document = doc,
                    UseAntiAlias = true,
                    Width = 480,
                    Height = 760,
                    StartPosition = FormStartPosition.CenterParent,
                    Text = "Xem trước hóa đơn #" + item.MaHoaDon
                })
                {
                    dlg.PrintPreviewControl.Zoom = 1.0;
                    dlg.ShowDialog(owner);
                }
            }
        }

        /// <summary>Vẽ (hoặc chỉ đo khi draw = false) toàn bộ hóa đơn; trả về tọa độ y cuối.</summary>
        private static float Render(Graphics g, HoaDonDto item, HoaDonDetailDto d, bool draw)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            string family = ThemeManager.FontFamily;
            using (var fShop = new Font(family, 11F, FontStyle.Bold))
            using (var fTitle = new Font(family, 10F, FontStyle.Bold))
            using (var fNormal = new Font(family, 7.5F))
            using (var fBold = new Font(family, 8F, FontStyle.Bold))
            using (var fSmall = new Font(family, 7F, FontStyle.Italic))
            using (var fTotal = new Font(family, 10F, FontStyle.Bold))
            {
                var r = new Ctx { G = g, Draw = draw, Y = Margin };

                // ── Đầu hóa đơn ──
                r.Center(TenNhaHang, fShop);
                r.Gap(4);
                r.Center("HÓA ĐƠN BÁN HÀNG", fTitle);
                r.Center("Số: " + item.MaHoaDon, fNormal);
                r.Gap(4);
                r.Dash();

                DateTime? ngay = d.NgayDat ?? item.NgayDat;
                r.Row("Ngày đặt:", ngay.HasValue ? ngay.Value.ToString("dd/MM/yyyy HH:mm") : "-", fNormal, fNormal);
                string tenKh = FirstNonEmpty(d.KhachHang?.HoTen, item.TenKhachHang, "Khách lẻ");
                r.Row("Khách hàng:", tenKh, fNormal, fNormal);
                string sdt = FirstNonEmpty(d.KhachHang?.SoDienThoai, item.SoDienThoai);
                if (!string.IsNullOrEmpty(sdt)) r.Row("Điện thoại:", sdt, fNormal, fNormal);
                string nv = FirstNonEmpty(d.NhanVienPhuTrach, item.TenNhanVien);
                if (!string.IsNullOrEmpty(nv)) r.Row("Nhân viên:", nv, fNormal, fNormal);
                string diaChi = FirstNonEmpty(d.DiaChiGiao, item.DiaChiGiao);
                if (!string.IsNullOrEmpty(diaChi)) r.Row("Giao tới:", diaChi, fNormal, fNormal);
                r.Dash();

                // ── Danh sách món ──
                r.Row("Món / SL x Đơn giá", "Thành tiền", fBold, fBold);
                r.Gap(2);
                var chiTiet = d.ChiTiet ?? new List<ChiTietHoaDonDto>();
                foreach (var c in chiTiet)
                {
                    string ten = string.IsNullOrWhiteSpace(c.TenMon) ? c.MaMon : c.TenMon;
                    r.Left(ten, fBold);
                    r.Row("   " + c.SoLuong + " x " + c.DonGiaHienThi, c.ThanhTienHienThi, fNormal, fNormal);
                    if (c.ChietKhauTinhToan > 0)
                    {
                        string nhanCk = c.NhanLoaiChietKhau ?? "Chiết khấu";
                        if (!string.IsNullOrWhiteSpace(c.MaKhuyenMai)) nhanCk += " [" + c.MaKhuyenMai + "]";
                        r.Row("   " + nhanCk, "-" + Money(c.ChietKhauTinhToan), fSmall, fSmall);
                    }
                    r.Gap(2);
                }
                if (chiTiet.Count == 0) r.Center("(Đơn hàng không có món)", fSmall);
                r.Dash();

                // ── Tổng tiền (cùng cách tính với khung chi tiết) ──
                double ck = chiTiet.Sum(c => c.ChietKhauTinhToan);
                double goc = chiTiet.Count > 0
                    ? chiTiet.Sum(c => ((c.DonGiaGoc.HasValue && c.DonGiaGoc.Value > 0) ? c.DonGiaGoc.Value : (c.DonGiaSauGiam ?? 0)) * c.SoLuong)
                    : (d.TongTienHang ?? 0);
                double voucher = d.TienGiamVoucher ?? 0;
                double tong = d.TongThanhToan ?? item.TongThanhToan ?? 0;

                r.Row("Tiền món (" + chiTiet.Sum(c => c.SoLuong) + " phần)", Money(goc), fNormal, fNormal);
                if (ck > 0) r.Row(HoaDonDiscountLabel.TongNhan(chiTiet), "-" + Money(ck), fNormal, fNormal);
                if (voucher > 0)
                {
                    string lbl = string.IsNullOrWhiteSpace(d.KhuyenMai) ? "Giảm voucher" : "Voucher " + d.KhuyenMai;
                    r.Row(lbl, "-" + Money(voucher), fNormal, fNormal);
                }
                r.Gap(3);
                r.Row("TỔNG THANH TOÁN", Money(tong), fTotal, fTotal);
                r.Gap(3);

                string pttt = FirstNonEmpty(d.ThanhToan?.FirstOrDefault(t => !string.IsNullOrWhiteSpace(t.PhuongThuc))?.PhuongThuc, item.PhuongThucThanhToan);
                if (!string.IsNullOrEmpty(pttt)) r.Row("Thanh toán:", pttt, fNormal, fNormal);
                string st = ThemeManager.CleanStatus(d.TrangThai ?? item.TrangThai);
                if (!string.IsNullOrEmpty(st)) r.Row("Trạng thái:", st, fNormal, fNormal);
                r.Dash();

                // ── Chân ──
                r.Center(DongPhu, fBold);
                r.Center("In lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fSmall);
                return r.Y;
            }
        }

        private static string Money(double v) { return v.ToString("N0") + " đ"; }

        private static string FirstNonEmpty(params string[] values)
        {
            foreach (var v in values) if (!string.IsNullOrWhiteSpace(v)) return v.Trim();
            return null;
        }

        /// <summary>Con trỏ vẽ theo chiều dọc.</summary>
        private class Ctx
        {
            public Graphics G;
            public bool Draw;
            public float Y;

            public void Gap(float h) { Y += h; }

            public void Center(string text, Font f) { Block(text, f, StringAlignment.Center); }
            public void Left(string text, Font f) { Block(text, f, StringAlignment.Near); }

            private void Block(string text, Font f, StringAlignment align)
            {
                using (var fmt = new StringFormat { Alignment = align })
                {
                    var sz = G.MeasureString(text ?? "", f, ContentWidth, fmt);
                    if (Draw) G.DrawString(text ?? "", f, Brushes.Black, new RectangleF(Margin, Y, ContentWidth, sz.Height + 1), fmt);
                    Y += sz.Height;
                }
            }

            /// <summary>Nhãn bên trái (tự xuống dòng) – giá trị căn phải.</summary>
            public void Row(string left, string right, Font fLeft, Font fRight)
            {
                right = right ?? "";
                using (var fmtL = new StringFormat { Alignment = StringAlignment.Near })
                using (var fmtR = new StringFormat { Alignment = StringAlignment.Far })
                {
                    // Giá trị dài (địa chỉ, tên khách...) được tối đa 62% bề ngang, tự xuống dòng
                    float rw = Math.Min(ContentWidth * 0.62f, G.MeasureString(right, fRight).Width + 2);
                    float lw = ContentWidth - rw - 4;
                    var szL = G.MeasureString(left ?? "", fLeft, (int)lw, fmtL);
                    var szR = G.MeasureString(right, fRight, (int)rw, fmtR);
                    if (Draw)
                    {
                        G.DrawString(left ?? "", fLeft, Brushes.Black, new RectangleF(Margin, Y, lw, szL.Height + 1), fmtL);
                        G.DrawString(right, fRight, Brushes.Black, new RectangleF(Margin + ContentWidth - rw, Y, rw, szR.Height + 1), fmtR);
                    }
                    Y += Math.Max(szL.Height, szR.Height);
                }
            }

            public void Dash()
            {
                Y += 3;
                if (Draw)
                    using (var pen = new Pen(Color.Black, 0.8f) { DashStyle = DashStyle.Dash })
                        G.DrawLine(pen, Margin, Y, Margin + ContentWidth, Y);
                Y += 4;
            }
        }
    }
}
