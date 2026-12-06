using System;
using System.Collections.Generic;

namespace RestaurantCRM.Shared
{
    /// <summary>
    /// Phân loại và định dạng số lượng theo đơn vị tính nguyên liệu (dùng chung cho API và App):
    /// chỉ các đơn vị đo lường (khối lượng/thể tích) được phép nhập số lẻ tối đa 2 chữ số thập phân;
    /// các đơn vị đếm/đóng gói (chai, lon, quả, hộp...) bắt buộc số nguyên.
    /// </summary>
    public static class DonViTinhHelper
    {
        private static readonly HashSet<string> DonViChoPhepSoLe = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "kg", "g", "gr", "gram", "lạng", "lít", "lit", "l", "ml"
        };

        /// <summary>Trả về true nếu đơn vị tính thuộc nhóm đo lường được phép nhập số lẻ.</summary>
        public static bool ChoPhepSoLe(string donViTinh)
        {
            if (string.IsNullOrWhiteSpace(donViTinh)) return false;
            return DonViChoPhepSoLe.Contains(donViTinh.Trim());
        }

        /// <summary>
        /// Hiển thị số lượng nguyên liệu (không kèm tên đơn vị): số tròn hiện số nguyên (15),
        /// có phần lẻ thì hiện đủ 2 chữ số thập phân (2,50).
        /// </summary>
        public static string HienThi(decimal soLuong)
        {
            return soLuong.ToString(DinhDang(soLuong));
        }

        /// <summary>Như <see cref="HienThi"/> nhưng có dấu +/- (dùng cho chênh lệch kiểm kê).</summary>
        public static string HienThiCoDau(decimal soLuong)
        {
            var f = DinhDang(soLuong);
            return soLuong.ToString("+" + f + ";-" + f + ";" + f);
        }

        private static string DinhDang(decimal soLuong)
        {
            return soLuong == decimal.Truncate(soLuong) ? "#,##0" : "#,##0.00";
        }
    }
}
