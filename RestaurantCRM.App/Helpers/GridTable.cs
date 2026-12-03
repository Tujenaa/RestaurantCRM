using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Models;

namespace RestaurantCRM.AdminApp.Helpers
{
    /// <summary>
    /// Chuyển dữ liệu đang hiển thị trên lưới thành <see cref="BangDuLieuDto"/> để xuất / in.
    /// Chỉ lấy cột và dòng đang hiện (tôn trọng bộ lọc, tìm kiếm, sắp xếp hiện tại); không xử lý nghiệp vụ.
    /// </summary>
    public static class GridTable
    {
        public static BangDuLieuDto FromGrid(DataGridView grid, string tieuDe, string phuDe = null)
        {
            var bang = new BangDuLieuDto { TieuDe = LamSach(tieuDe), PhuDe = phuDe };
            if (grid == null) return bang;

            var cols = grid.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible && !(c is DataGridViewImageColumn) && !(c is DataGridViewButtonColumn))
                .OrderBy(c => c.DisplayIndex)
                .ToList();
            var rows = grid.Rows.Cast<DataGridViewRow>().Where(r => r.Visible && !r.IsNewRow).ToList();

            // Bỏ cột không tiêu đề mà cũng không có dữ liệu (cột đệm, cột icon)
            cols = cols.Where(c => LamSach(c.HeaderText).Length > 0
                                   || rows.Any(r => LamSach(Convert.ToString(r.Cells[c.Index].FormattedValue)).Length > 0)).ToList();

            foreach (var c in cols)
            {
                bool so = rows.Count > 0 && rows.All(r => LaSo(r.Cells[c.Index]) || LaTrong(r.Cells[c.Index]))
                          && rows.Any(r => LaSo(r.Cells[c.Index]));
                bool ngay = !so && rows.Count > 0 && rows.All(r => r.Cells[c.Index].Value is DateTime || LaTrong(r.Cells[c.Index]))
                            && rows.Any(r => r.Cells[c.Index].Value is DateTime);
                bang.Cot.Add(new CotDuLieuDto
                {
                    TieuDe = LamSach(c.HeaderText),
                    Kieu = so ? KieuCot.So : ngay ? KieuCot.Ngay : KieuCot.Chu
                });
            }

            foreach (var r in rows)
            {
                var dong = new List<string>(cols.Count);
                for (int i = 0; i < cols.Count; i++)
                {
                    var cell = r.Cells[cols[i].Index];
                    switch (bang.Cot[i].Kieu)
                    {
                        case KieuCot.So:
                            dong.Add(LaTrong(cell) ? null : Convert.ToDouble(cell.Value, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture));
                            break;
                        case KieuCot.Ngay:
                            dong.Add(cell.Value is DateTime d ? d.ToString("s", CultureInfo.InvariantCulture) : null);
                            break;
                        default:
                            dong.Add(ChuCuaO(cell));
                            break;
                    }
                }
                bang.Dong.Add(dong);
            }
            return bang;
        }

        /// <summary>Ô số thật (giá trị kiểu số và đang hiển thị dạng số – không phải mã được đổi sang chữ).</summary>
        private static bool LaSo(DataGridViewCell cell)
        {
            var v = cell.Value;
            if (!(v is int || v is long || v is decimal || v is double || v is float || v is short)) return false;
            var f = Convert.ToString(cell.FormattedValue) ?? "";
            return f.Any(char.IsDigit);
        }

        private static bool LaTrong(DataGridViewCell cell)
        {
            return cell.Value == null || cell.Value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(cell.FormattedValue));
        }

        private static string ChuCuaO(DataGridViewCell cell)
        {
            if (cell is DataGridViewCheckBoxCell)
            {
                var v = cell.Value;
                bool on = v is bool b ? b : (v is CheckState cs && cs == CheckState.Checked);
                return on ? "Có" : "Không";
            }
            var s = LamSach(Convert.ToString(cell.FormattedValue));
            return s.Length == 0 ? null : s;
        }

        /// <summary>Bỏ emoji / ký hiệu trang trí (font PDF không có), gộp khoảng trắng.</summary>
        public static string LamSach(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (char.IsSurrogate(ch)) continue;
                var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (cat == UnicodeCategory.OtherSymbol || cat == UnicodeCategory.PrivateUse
                    || cat == UnicodeCategory.Format || ch == '️') continue;
                sb.Append(char.IsWhiteSpace(ch) ? ' ' : ch);
            }
            return string.Join(" ", sb.ToString().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
