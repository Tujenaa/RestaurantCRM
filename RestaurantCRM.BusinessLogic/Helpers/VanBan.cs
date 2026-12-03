using System.Globalization;
using System.Text;

namespace RestaurantCRM.BusinessLogic.Helpers
{
    /// <summary>Tiện ích xử lý chuỗi tiếng Việt.</summary>
    public static class VanBan
    {
        /// <summary>Bỏ dấu tiếng Việt: "Đơn giá" → "Don gia".</summary>
        public static string BoDau(string? s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var d = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(d.Length);
            foreach (var ch in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D');
        }

        /// <summary>Khóa so khớp: bỏ dấu, chữ thường, chỉ giữ chữ và số ("Tên món *" → "tenmon").</summary>
        public static string Khoa(string? s)
        {
            var sb = new StringBuilder();
            foreach (var ch in BoDau(s).ToLowerInvariant())
            {
                if (char.IsLetterOrDigit(ch)) sb.Append(ch);
            }
            return sb.ToString();
        }

        /// <summary>So sánh tên không phân biệt hoa thường, gộp khoảng trắng thừa.</summary>
        public static string ChuanTen(string? s) =>
            string.Join(" ", (s ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();
    }
}
