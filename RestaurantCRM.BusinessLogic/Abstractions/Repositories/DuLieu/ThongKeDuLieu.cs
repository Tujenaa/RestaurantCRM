namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories
{
    // Dữ liệu đọc từ CSDL cho thống kê – trước là anonymous type trong ThongKeService (giữ kiểu tham chiếu như cũ).

    public sealed record DoanhThuNgayDuLieu
    {
        public DateTime? Ngay { get; init; }
        public double? TongThanhToan { get; init; }
    }

    public sealed record MonDaBanDuLieu
    {
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public int? SoLuong { get; init; }
    }

    public sealed record KhachHangNhanKhauDuLieu
    {
        public string MaKhachHang { get; init; } = null!;
        public DateOnly? NgaySinh { get; init; }
        public string? GioiTinh { get; init; }
    }

    public sealed record KiemKeAmDuLieu
    {
        public DateTime ThoiGian { get; init; }
        public decimal SoLuong { get; init; }
        public double? DonGia { get; init; }
    }

    public sealed record DonHuyDuLieu
    {
        public string MaHoaDon { get; init; } = null!;
        public DateTime? NgayDat { get; init; }
    }

    public sealed record SoKhoDonHuyDuLieu
    {
        public string? MaChungTu { get; init; }
        public string MaNguyenLieu { get; init; } = null!;
        public string Loai { get; init; } = null!;
        public decimal SoLuong { get; init; }
        public double? DonGia { get; init; }
        public DateTime ThoiGian { get; init; }
    }
}
