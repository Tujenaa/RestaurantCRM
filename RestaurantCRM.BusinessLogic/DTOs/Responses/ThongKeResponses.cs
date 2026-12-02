namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>ThongKe GET DoanhThuTheoThang — 1 tháng.</summary>
    public sealed record DoanhThuThangDto
    {
        public int Thang { get; init; }
        public double DoanhThu { get; init; }
    }

    /// <summary>ThongKe GET MonBanChay — 1 món.</summary>
    public sealed record MonBanChayDto
    {
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public int TongSoLuongBan { get; init; }
    }

    /// <summary>ThongKe GET DashboardMetrics.</summary>
    public sealed record DashboardMetricsDto
    {
        // Hệ thống
        public int SoMonAn { get; init; }
        public int SoNhaCungCap { get; init; }
        public int SoPhieuNhapThangNay { get; init; }
        public int SoTaiKhoan { get; init; }

        // Vận Hành
        public double DoanhThuHomNay { get; init; }
        public int DonChoXuLy { get; init; }
        public int DonDangGiao { get; init; }
        public int DonHoanThanhHomNay { get; init; }

        // Khách hàng
        public int TongKhachHang { get; init; }
        public double DiemDanhGiaTb { get; init; }
        public int TongDanhGia { get; init; }
        public int SoDanhGiaSuaSauPhanHoi { get; init; }
        public int KhaoSatDangMo { get; init; }
    }
}
