using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace RestaurantCRM.Shared
{
    /// <summary>Một từ khóa đã chuẩn hóa của câu tìm.</summary>
    public sealed class TuKhoaTim
    {
        /// <summary>Từ khóa chữ thường, NFC; đã bỏ dấu nếu <see cref="CoDau"/> = false.</summary>
        public string Key { get; set; }
        /// <summary>Người dùng gõ có dấu → so đúng dấu.</summary>
        public bool CoDau { get; set; }
        /// <summary>Có chữ số / bắt đầu bằng ký hiệu → khớp ở bất kỳ vị trí; ngược lại khớp ở đầu một chữ.</summary>
        public bool MoiViTri { get; set; }
        /// <summary>Từ chỉ gồm số (bỏ . , - /) → phần chữ số để so với chữ số của trường; null nếu không phải.</summary>
        public string ChuSo { get; set; }
    }

    /// <summary>
    /// Tìm kiếm tiếng Việt – MỘT quy tắc cho API, Web và App. Câu tìm được tách thành các từ; MỌI từ phải khớp ở ít nhất một trường:
    ///  • Từ có chữ số (mã, SĐT, số tiền, ngày): khớp ở bất kỳ vị trí ("012" ra "HD012").
    ///    Từ chỉ gồm số thì so thêm với phần chữ số của trường ("350000" ra "350.000 đ", "0901234" ra "0901 234 567").
    ///  • Từ chỉ có chữ: khớp ở ĐẦU một chữ ("an" ra "An", "Anh"; không ra "Thanh"; "gmail" ra "a@gmail.com").
    ///  • Gõ không dấu → so không dấu ("bo" ra Bò, Bơ; "dau" ra Đậu); gõ có dấu → so đúng dấu ("bò" chỉ ra Bò). Xét riêng từng từ.
    ///  • Không phân biệt hoa/thường; chuẩn hóa Unicode (NFC) cả hai phía.
    /// </summary>
    public static class TimKiemTiengViet
    {
        /// <summary>Chữ thường, không dấu, đ→d, NFC ("Đậu Hũ" → "dau hu").</summary>
        public static string BoDau(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            string normalized = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);
            for (int i = 0; i < normalized.Length; i++)
            {
                char c = normalized[i];
                if (c == 'đ' || c == 'Đ')
                {
                    sb.Append('d');
                    continue;
                }
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>Tách và chuẩn hóa câu tìm thành các từ khóa (dùng chung cho so khớp trên RAM và dựng truy vấn SQL).</summary>
        public static List<TuKhoaTim> TachTuKhoa(string query)
        {
            var list = new List<TuKhoaTim>();
            if (string.IsNullOrWhiteSpace(query)) return list;
            foreach (var raw in query.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
            {
                bool coDau = CoDauTiengViet(raw);
                string key = Fold(raw, coDau);
                if (key.Length == 0) continue;

                bool hasDigit = false, onlyNumeric = true;
                foreach (char c in key)
                {
                    if (char.IsDigit(c)) hasDigit = true;
                    else if (c != '.' && c != ',' && c != '-' && c != '/') onlyNumeric = false;
                }
                list.Add(new TuKhoaTim
                {
                    Key = key,
                    CoDau = coDau,
                    MoiViTri = hasDigit || !char.IsLetterOrDigit(key[0]),
                    ChuSo = hasDigit && onlyNumeric ? ChiChuSo(key) : null
                });
            }
            return list;
        }

        /// <summary>Câu tìm có khớp với ít nhất một trong các trường (theo quy tắc ở đầu lớp) hay không.</summary>
        public static bool Khop(string query, params string[] fields)
        {
            if (string.IsNullOrWhiteSpace(query)) return true;
            if (fields == null || fields.Length == 0) return false;

            var tokens = TachTuKhoa(query);
            if (tokens.Count == 0) return true;

            // Chuẩn hóa mỗi trường tối đa 1 lần cho mỗi kiểu so (lười: chỉ khi cần)
            var accented = new string[fields.Length];
            var plain = new string[fields.Length];
            var digits = new string[fields.Length];

            foreach (var t in tokens)
            {
                bool found = false;
                for (int i = 0; i < fields.Length && !found; i++)
                {
                    if (string.IsNullOrEmpty(fields[i])) continue;
                    string hay;
                    if (t.CoDau) hay = accented[i] ?? (accented[i] = Fold(fields[i], true));
                    else hay = plain[i] ?? (plain[i] = Fold(fields[i], false));

                    if (t.MoiViTri)
                    {
                        if (hay.IndexOf(t.Key, StringComparison.Ordinal) >= 0) found = true;
                        else if (t.ChuSo != null)
                        {
                            string d = digits[i] ?? (digits[i] = ChiChuSo(fields[i]));
                            found = d.Length > 0 && d.IndexOf(t.ChuSo, StringComparison.Ordinal) >= 0;
                        }
                    }
                    else found = BatDauChuTai(hay, t.Key);
                }
                if (!found) return false;
            }
            return true;
        }

        /// <summary>Có dấu tiếng Việt (kể cả "đ") hay không.</summary>
        public static bool CoDauTiengViet(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            string lower = s.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormC);
            return lower != BoDau(s);
        }

        /// <summary>Chỉ giữ chữ số ("0901 234-567" → "0901234567").</summary>
        public static string ChiChuSo(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            var sb = new StringBuilder(s.Length);
            foreach (char c in s) if (c >= '0' && c <= '9') sb.Append(c);
            return sb.ToString();
        }

        /// <summary>Chữ thường + NFC; bỏ dấu nếu keepAccents = false.</summary>
        private static string Fold(string s, bool keepAccents)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return keepAccents ? s.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormC) : BoDau(s);
        }

        /// <summary>Từ khóa xuất hiện ở đầu một chữ (đầu chuỗi hoặc sau ký tự không phải chữ/số).</summary>
        private static bool BatDauChuTai(string hay, string key)
        {
            int idx = hay.IndexOf(key, StringComparison.Ordinal);
            while (idx >= 0)
            {
                if (idx == 0 || !char.IsLetterOrDigit(hay[idx - 1])) return true;
                idx = hay.IndexOf(key, idx + 1, StringComparison.Ordinal);
            }
            return false;
        }
    }
}
