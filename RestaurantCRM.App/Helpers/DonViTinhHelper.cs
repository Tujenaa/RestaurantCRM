using System;
using System.Collections.Generic;

namespace RestaurantCRM.AdminApp.Helpers
{
    /// <summary>
    /// Phân loại đơn vị tính nguyên liệu khi nhập kho:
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
    }
}
