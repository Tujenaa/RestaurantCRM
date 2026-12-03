using System.Globalization;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Xuất dữ liệu ra file Excel / PDF (AdminXuatFileController, AdminHoaDonController).</summary>
    public interface IXuatFileService
    {
        KetQua<TepKetQua> XuatExcel(BangDuLieu bang);
        KetQua<TepKetQua> XuatPdf(BangDuLieu bang);
        Task<KetQua<TepKetQua>> XuatHoaDonPdfAsync(string maHoaDon);
    }

    public class XuatFileService : IXuatFileService
    {
        public const string MimeExcel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        public const string MimePdf = "application/pdf";
        public const string TenNhaHang = "NHÀ HÀNG RESTAURANT CRM";

        private const int ToiDaCot = 40;
        private const int ToiDaDong = 50_000;
        private const int ToiDaDongPdf = 5_000;
        private const int ToiDaDoDaiO = 4_000;

        private readonly ITepExcel _excel;
        private readonly ITepPdf _pdf;
        private readonly IAdminHoaDonService _hoaDon;

        public XuatFileService(ITepExcel excel, ITepPdf pdf, IAdminHoaDonService hoaDon)
        {
            _excel = excel;
            _pdf = pdf;
            _hoaDon = hoaDon;
        }

        public KetQua<TepKetQua> XuatExcel(BangDuLieu bang)
        {
            var loi = KiemTra(bang, ToiDaDong);
            if (loi != null) return KetQua.BadRequest(loi);
            ChuanHoa(bang);
            return KetQua.Ok(new TepKetQua(_excel.Ghi(bang), TenFile(bang.TieuDe, "xlsx"), MimeExcel));
        }

        public KetQua<TepKetQua> XuatPdf(BangDuLieu bang)
        {
            var loi = KiemTra(bang, ToiDaDongPdf);
            if (loi != null) return KetQua.BadRequest(loi);
            ChuanHoa(bang);
            return KetQua.Ok(new TepKetQua(_pdf.GhiBang(bang), TenFile(bang.TieuDe, "pdf"), MimePdf));
        }

        public async Task<KetQua<TepKetQua>> XuatHoaDonPdfAsync(string maHoaDon)
        {
            var kq = await _hoaDon.ChiTietAsync(maHoaDon);
            if (!kq.ThanhCong || kq.DuLieu == null)
                return KetQua.NotFound(kq.ThongBao ?? "Không tìm thấy đơn hàng.");

            var hd = kq.DuLieu with
            {
                TrangThai = DichTrangThai(kq.DuLieu.TrangThai),
                ThanhToan = (kq.DuLieu.ThanhToan ?? Enumerable.Empty<ThanhToanHoaDonDto>())
                    .Select(t => t with { TrangThai = DichTrangThai(t.TrangThai) }).ToList()
            };
            var bytes = _pdf.GhiHoaDon(hd, TenNhaHang);
            return KetQua.Ok(new TepKetQua(bytes, "HoaDon_" + hd.MaHoaDon + ".pdf", MimePdf));
        }

        /// <summary>Trạng thái đơn / thanh toán lưu dạng mã tiếng Anh → chữ tiếng Việt để in.</summary>
        private static string? DichTrangThai(string? s) => (s ?? "").Trim().ToLowerInvariant() switch
        {
            "pending" => "Chờ xử lý",
            "confirmed" => "Đã xác nhận",
            "preparing" => "Đang chuẩn bị",
            "delivering" => "Đang giao",
            "completed" => "Hoàn thành",
            "cancelled" or "canceled" => "Đã hủy",
            "paid" => "Đã thanh toán",
            "unpaid" => "Chưa thanh toán",
            "refunded" => "Đã hoàn tiền",
            _ => s
        };

        // ── Kiểm tra / chuẩn hóa bảng do client gửi lên ─────────────────────────────

        private static string? KiemTra(BangDuLieu? bang, int toiDaDong)
        {
            if (bang == null) return "Thiếu dữ liệu cần xuất.";
            if (string.IsNullOrWhiteSpace(bang.TieuDe)) return "Thiếu tiêu đề bảng.";
            if (bang.Cot == null || bang.Cot.Count == 0) return "Bảng không có cột nào để xuất.";
            if (bang.Cot.Count > ToiDaCot) return $"Bảng có quá nhiều cột (tối đa {ToiDaCot}).";
            if (bang.Dong == null) bang.Dong = new();
            if (bang.Dong.Count > toiDaDong) return $"Bảng có quá nhiều dòng (tối đa {toiDaDong:N0}).";
            return null;
        }

        /// <summary>Cắt ô quá dài, đủ số ô mỗi dòng, ô số/ngày không đọc được thì coi là chữ.</summary>
        private static void ChuanHoa(BangDuLieu bang)
        {
            int n = bang.Cot.Count;
            for (int i = 0; i < bang.Dong.Count; i++)
            {
                var dong = bang.Dong[i] ?? new List<string?>();
                if (dong.Count > n) dong = dong.Take(n).ToList();
                while (dong.Count < n) dong.Add(null);
                for (int c = 0; c < n; c++)
                {
                    var v = dong[c];
                    if (v != null && v.Length > ToiDaDoDaiO) dong[c] = v.Substring(0, ToiDaDoDaiO);
                }
                bang.Dong[i] = dong;
            }
            foreach (var cot in bang.Cot)
            {
                cot.TieuDe = (cot.TieuDe ?? "").Trim();
                if (!Enum.IsDefined(typeof(KieuCot), cot.Kieu)) cot.Kieu = KieuCot.Chu;
            }
            // Cột khai báo số/ngày nhưng có ô không đọc được → hạ về chữ để không mất dữ liệu
            for (int c = 0; c < n; c++)
            {
                var kieu = bang.Cot[c].Kieu;
                if (kieu == KieuCot.Chu) continue;
                bool hopLe = bang.Dong.All(d => string.IsNullOrWhiteSpace(d[c]) || (kieu == KieuCot.So
                    ? double.TryParse(d[c], NumberStyles.Float, CultureInfo.InvariantCulture, out _)
                    : DateTime.TryParse(d[c], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out _)));
                if (!hopLe) bang.Cot[c].Kieu = KieuCot.Chu;
            }
        }

        /// <summary>Tên file không dấu, không ký tự lạ: "Danh sách món ăn" → "Danh_sach_mon_an_20261203_1430.xlsx".</summary>
        public static string TenFile(string tieuDe, string duoi)
        {
            var khongDau = VanBan.BoDau(tieuDe);
            var chars = khongDau.Select(ch => char.IsLetterOrDigit(ch) ? ch : '_').ToArray();
            var ten = string.Join("_", new string(chars).Split('_', StringSplitOptions.RemoveEmptyEntries));
            if (ten.Length == 0) ten = "DuLieu";
            if (ten.Length > 60) ten = ten.Substring(0, 60);
            return $"{ten}_{DateTime.Now:yyyyMMdd_HHmm}.{duoi}";
        }
    }
}
