using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RestaurantCRM.AdminApp.Helpers
{
    /// <summary>
    /// Số lượng nguyên liệu dùng chung cho App. Ô nhập theo đơn vị tính:
    /// chỉ các đơn vị đo lường (khối lượng/thể tích) được phép số lẻ tối đa 2 chữ số thập phân;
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
        /// Hiển thị số lượng nguyên liệu (chỉ để xem, không kèm tên đơn vị): số tròn hiện số nguyên (15),
        /// có phần lẻ thì hiện đủ 2 chữ số thập phân (2,50) — áp dụng cho mọi đơn vị để số trên màn hình khớp sổ kho.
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

        /// <summary>
        /// Đặt ô nhập số lượng theo đơn vị: đơn vị đo lường cho 2 chữ số thập phân, đơn vị đếm chỉ nhận số nguyên
        /// (giá trị đang có bị cắt phần lẻ; đang > 0 thì tối thiểu là 1). Không đổi Minimum/Maximum của ô.
        /// </summary>
        public static void CauHinhO(NumericUpDown num, string donViTinh)
        {
            if (num == null) return;
            if (ChoPhepSoLe(donViTinh))
            {
                num.DecimalPlaces = 2;
                if (num.Increment >= 1m) num.Increment = 0.5m;   // giữ bước nhỏ hơn nếu ô đã đặt sẵn (vd 0.05)
            }
            else
            {
                var v = Math.Truncate(num.Value);
                if (v == 0 && num.Value > 0) v = 1;   // đang 0.3 kg đổi sang "quả" thì thành 1, không về 0
                if (v < num.Minimum) v = num.Minimum;
                num.DecimalPlaces = 0;
                num.Increment = 1m;
                num.Value = v;
            }
        }
    }
}
