using RestaurantCRM.BusinessLogic.DTOs;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories
{
    /// <summary>Dữ liệu đọc từ CSDL cho chi tiết khách hàng (AdminKhachHang GET {id}) – trước là anonymous type.</summary>
    public sealed record KhachHangChiTietDuLieu
    {
        public string MaKhachHang { get; init; } = null!;
        public string? HoTen { get; init; }
        public string? SoDienThoai { get; init; }
        public string? Email { get; init; }
        public DateOnly? NgaySinh { get; init; }
        public string? GioiTinh { get; init; }
        public string? DiaChi { get; init; }
        public string? TrangThai { get; init; }
        public int SoDonHang { get; init; }
        public double TongChiTieu { get; init; }
        public int SoDanhGia { get; init; }
        public int SoKhaoSatDaTraLoi { get; init; }
        public List<LichSuDanhGiaKhachDto> LichSuDanhGia { get; init; } = null!;
        public List<LichSuKhaoSatKhachDto> LichSuKhaoSat { get; init; } = null!;
        public List<LichSuHoaDonKhachDto> LichSuHoaDon { get; init; } = null!;
    }

    /// <summary>Nguyên liệu rút gọn để kiểm tra công thức món và phiếu nhập – trước là anonymous type.</summary>
    public sealed record NguyenLieuRutGonDuLieu
    {
        public string MaNguyenLieu { get; init; } = null!;
        public string? TenNguyenLieu { get; init; }
        public string? DonViTinh { get; init; }
        public string? TrangThai { get; init; }
    }

    /// <summary>Một dòng món khách đã mua trong đơn hoàn tất – trước là anonymous type.</summary>
    public sealed record MonDaMuaDuLieu
    {
        public string? MaHoaDon { get; init; }
        public string MaMon { get; init; } = null!;
        public string? TenMon { get; init; }
        public string? TenLoaiMon { get; init; }
        public int SoLuong { get; init; }
        public DateTime? Ngay { get; init; }
    }
}
