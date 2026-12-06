using System;
using System.Windows.Forms;
using RestaurantCRM.Shared;

namespace RestaurantCRM.AdminApp.Helpers
{
    /// <summary>Hỗ trợ cấu hình ô nhập số lượng WinForms theo đơn vị tính (dùng quy tắc chung từ <see cref="DonViTinhHelper"/>).</summary>
    public static class DonViTinhUiHelper
    {
        /// <summary>
        /// Đặt ô nhập số lượng theo đơn vị: đơn vị đo lường cho 2 chữ số thập phân, đơn vị đếm chỉ nhận số nguyên
        /// (giá trị đang có bị cắt phần lẻ; đang > 0 thì tối thiểu là 1). Không đổi Minimum/Maximum của ô.
        /// </summary>
        public static void CauHinhO(NumericUpDown num, string donViTinh)
        {
            if (num == null) return;
            if (DonViTinhHelper.ChoPhepSoLe(donViTinh))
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
