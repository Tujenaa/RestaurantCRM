using System.Linq;

namespace RestaurantCRM.Shared
{
    /// <summary>
    /// Quy tắc lọc dùng chung giữa API và App: nhóm phương thức thanh toán, khung giá món, sắp xếp mã theo số.
    /// Mỗi quy tắc chỉ có MỘT định nghĩa để KPI, bộ lọc App và lọc thực đơn Web/API luôn khớp nhau.
    /// </summary>
    public static class LocDuLieu
    {
        // ── Phương thức thanh toán ───────────────────────────────────
        public const int PtKhac = 0, PtTienMat = 1, PtChuyenKhoan = 2, PtTheVi = 3;

        private static readonly string[] TuTienMat = { "tien mat", "cash", "cod" };
        private static readonly string[] TuChuyenKhoan = { "chuyen khoan", "transfer", "bank", "qr", "vietqr" };
        private static readonly string[] TuTheVi = { "the", "vi dien tu", "vi", "card", "pos", "momo", "zalopay", "zalo", "vnpay" };

        /// <summary>
        /// Nhóm phương thức thanh toán (dữ liệu là chữ tự do: "Tiền mặt (Tại quầy)", "cod", "Ví điện tử (Momo / VNPay)"...).
        /// Xét theo thứ tự Tiền mặt → Chuyển khoản → Thẻ/Ví và chỉ khớp ở ĐẦU từ, nên "Chuyển khoản ..." không bị xếp nhầm sang Thẻ/Ví.
        /// </summary>
        public static int NhomPhuongThuc(string phuongThuc)
        {
            if (string.IsNullOrWhiteSpace(phuongThuc)) return PtKhac;
            if (TuTienMat.Any(t => TimKiemTiengViet.Khop(t, phuongThuc))) return PtTienMat;
            if (TuChuyenKhoan.Any(t => TimKiemTiengViet.Khop(t, phuongThuc))) return PtChuyenKhoan;
            if (TuTheVi.Any(t => TimKiemTiengViet.Khop(t, phuongThuc))) return PtTheVi;
            return PtKhac;
        }

        // ── Khung giá món (dùng chung cho màn Món ăn, menu Bán hàng và API/Web) ──
        public static readonly string[] KhungGia =
        {
            "Tất cả mức giá",
            "Dưới 50.000 đ",
            "50.000 - 150.000 đ",
            "150.000 - 300.000 đ",
            "Trên 300.000 đ"
        };

        /// <summary>Giá có thuộc khung (chỉ số trong <see cref="KhungGia"/>) hay không; chỉ số ≤ 0 = tất cả.</summary>
        public static bool TrongKhungGia(int chiSoKhung, decimal gia)
        {
            switch (chiSoKhung)
            {
                case 1: return gia < 50000m;
                case 2: return gia >= 50000m && gia <= 150000m;
                case 3: return gia > 150000m && gia <= 300000m;
                case 4: return gia > 300000m;
                default: return true;
            }
        }

        /// <summary>Giá có thuộc mã khung giá query API ("duoi50", "50-150", "150-300", "tren300") hay không.</summary>
        public static bool TrongKhungGia(string maKhung, double gia)
        {
            switch ((maKhung ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "duoi50": return TrongKhungGia(1, (decimal)gia);
                case "50-150": return TrongKhungGia(2, (decimal)gia);
                case "150-300": return TrongKhungGia(3, (decimal)gia);
                case "tren300": return TrongKhungGia(4, (decimal)gia);
                default: return true;
            }
        }

        // ── Sắp xếp mã theo số ("MA9" < "MA10") ──────────────────────
        /// <summary>Phần số trong mã ("HD012" → 12); mã không có số xếp cuối.</summary>
        public static long SoTrongMa(string ma)
        {
            if (string.IsNullOrEmpty(ma)) return 0;
            var digits = new string(ma.Where(char.IsDigit).ToArray());
            long n;
            return long.TryParse(digits, out n) ? n : long.MaxValue;
        }
    }
}
