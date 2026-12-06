namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>
    /// Tham số chung của mọi danh sách có tìm kiếm + phân trang ở server (bind từ query string:
    /// <c>?tuKhoa=&amp;trang=&amp;kichThuoc=&amp;sapXep=</c>). Mỗi màn hình kế thừa để thêm bộ lọc riêng.
    /// Tìm kiếm theo quy tắc chung Shared/TimKiemTiengViet (khớp đầu chữ, gõ không dấu thì so không dấu).
    /// </summary>
    public class TruyVanDanhSach
    {
        public const int KichThuocMacDinh = 20;
        public const int KichThuocToiDa = 100;

        public string? TuKhoa { get; set; }

        /// <summary>Trang hiện tại, bắt đầu từ 1.</summary>
        public int Trang { get; set; } = 1;

        /// <summary>Số dòng mỗi trang (1..100).</summary>
        public int KichThuoc { get; set; } = KichThuocMacDinh;

        /// <summary>Kiểu sắp xếp, mỗi màn hình tự định nghĩa (vd. "moi_nhat", "gia_asc", "gia_desc", "ten_asc").</summary>
        public string? SapXep { get; set; }

        public int TrangHopLe => Trang < 1 ? 1 : Trang;
        public int KichThuocHopLe => KichThuoc < 1 ? KichThuocMacDinh : Math.Min(KichThuoc, KichThuocToiDa);
    }

    /// <summary>Lọc thực đơn công khai (Web).</summary>
    public class TruyVanMonAn : TruyVanDanhSach
    {
        public string? MaLoai { get; set; }
        /// <summary>Khung giá: "duoi50", "50-150", "150-300", "tren300".</summary>
        public string? MucGia { get; set; }
        /// <summary>Chỉ món đang giảm giá.</summary>
        public bool KhuyenMai { get; set; }
    }

    /// <summary>Lọc lịch sử đơn của một khách (Web).</summary>
    public class TruyVanLichSuDon : TruyVanDanhSach
    {
        public string? TrangThai { get; set; }
        /// <summary>"7days", "30days", "thisyear" hoặc null = tất cả.</summary>
        public string? ThoiGian { get; set; }
    }
}
