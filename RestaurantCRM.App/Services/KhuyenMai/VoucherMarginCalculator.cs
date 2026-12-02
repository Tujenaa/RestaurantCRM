using System;

namespace RestaurantCRM.AdminApp.Services.KhuyenMai
{
    public enum MarginHealth
    {
        SafeMargin,
        NegativeMargin
    }

    public class VoucherMarginResult
    {
        public MarginHealth Health { get; set; }
        public string WarningText { get; set; }
    }

    /// <summary>
    /// Kiểm tra mức giảm của Voucher theo món có làm giá bán sau giảm thấp hơn giá vốn định lượng hay không.
    /// </summary>
    public static class VoucherMarginCalculator
    {
        /// <remarks>
        /// Cùng công thức với server khi lưu voucher THEO_MON (AdminKhuyenMaiService):
        /// "%" → Min(giá * % / 100, giảm tối đa) nếu có giảm tối đa; VND → đúng số tiền giảm (không dùng giảm tối đa);
        /// giá sau giảm = Max(0, giá - tiền giảm); giá vốn làm tròn 0 chữ số.
        /// </remarks>
        public static VoucherMarginResult Calculate(double goc, double giaVon, int loaiGiamIndex, double giam, double giamToiDa = 0)
        {
            giaVon = Math.Round(giaVon, 0);

            double tienGiam;
            if (loaiGiamIndex == 0) // % (Phần trăm)
            {
                tienGiam = giamToiDa > 0
                    ? Math.Min(goc * giam / 100.0, giamToiDa)
                    : goc * giam / 100.0;
            }
            else // VND (Tiền mặt)
            {
                tienGiam = giam;
            }

            double sauGiam = Math.Max(0, goc - tienGiam);
            if (giaVon > 0 && sauGiam < giaVon)
            {
                double tienLo = giaVon - sauGiam;
                return new VoucherMarginResult
                {
                    Health = MarginHealth.NegativeMargin,
                    WarningText = $"[BÁN LỖ TRỰC TIẾP]: Giá sau ưu đãi ({sauGiam:N0} đ) THẤP HƠN Giá vốn ({giaVon:N0} đ)!\nNhà hàng sẽ chịu lỗ {tienLo:N0} đ trên mỗi đĩa bán ra. Hệ thống sẽ chặn lưu ưu đãi này."
                };
            }

            return new VoucherMarginResult { Health = MarginHealth.SafeMargin };
        }
    }
}
