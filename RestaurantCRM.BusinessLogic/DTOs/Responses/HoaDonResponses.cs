namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>HoaDon POST — thay anonymous <c>new { message, maHoaDon, tongTienHang, tienGiamVoucher, tongThanhToan }</c>.</summary>
    public sealed record TaoDonKetQua
    {
        public string Message { get; init; } = null!;
        public string MaHoaDon { get; init; } = null!;
        public double? TongTienHang { get; init; }
        public double? TienGiamVoucher { get; init; }
        public double? TongThanhToan { get; init; }
    }

    /// <summary>HoaDon GET LichSu/{maKhachHang} — 1 đơn (Select của EF).</summary>
    public sealed record DonHangLichSuDto
    {
        public string MaHoaDon { get; init; } = null!;
        public DateTime? NgayDat { get; init; }
        public string? TrangThai { get; init; }
        public double? TongThanhToan { get; init; }
        public int? SoMon { get; init; }
    }

    /// <summary>HoaDon GET {id} — 1 dòng món.</summary>
    public sealed record DonHangChiTietDongDto
    {
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public string? DuongDanAnh { get; init; }
        public int? SoLuong { get; init; }
        public double DonGiaGoc { get; init; }
        public double? DonGiaSauGiam { get; init; }
        public double TienGiamMon { get; init; }
        public double ThanhTien { get; init; }
    }

    /// <summary>HoaDon GET {id}.</summary>
    public sealed record DonHangChiTietDto
    {
        public string MaHoaDon { get; init; } = null!;
        public DateTime? NgayDat { get; init; }
        public string? TrangThai { get; init; }
        public string? DiaChiGiao { get; init; }
        public double? TongTienHang { get; init; }
        public double? TienGiamVoucher { get; init; }
        public double? TongThanhToan { get; init; }
        public string PhuongThucThanhToan { get; init; } = null!;
        public IEnumerable<DonHangChiTietDongDto> ChiTiet { get; init; } = null!;
    }

    /// <summary>AdminHoaDon GET list — 1 đơn (Select của EF).</summary>
    public sealed record HoaDonQuanTriDto
    {
        public string MaHoaDon { get; init; } = null!;
        public DateTime? NgayDat { get; init; }
        public string? MaKhachHang { get; init; }
        public string? TenKhachHang { get; init; }
        public string SoDienThoai { get; init; } = null!;
        public string DiaChiGiao { get; init; } = null!;
        public string? TrangThai { get; init; }
        public double? TongTienHang { get; init; }
        public double? TongThanhToan { get; init; }
        public string? MaNhanVien { get; init; }
        public string? TenNhanVien { get; init; }
        public string PhuongThucThanhToan { get; init; } = null!;
    }

    /// <summary>AdminHoaDon GET {id} — phần <c>KhachHang</c> (2 anonymous cùng cấu trúc trong biểu thức điều kiện).</summary>
    public sealed record KhachHangHoaDonDto
    {
        public string? HoTen { get; init; }
        public string? SoDienThoai { get; init; }
    }

    /// <summary>AdminHoaDon GET {id} — 1 dòng thanh toán.</summary>
    public sealed record ThanhToanHoaDonDto
    {
        public string? PhuongThuc { get; init; }
        public DateTime? NgayThanhToan { get; init; }
        public double? SoTien { get; init; }
        public string? TrangThai { get; init; }
    }

    /// <summary>AdminHoaDon GET {id} — 1 dòng món.</summary>
    public sealed record ChiTietHoaDonQuanTriDto
    {
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public int? SoLuong { get; init; }
        public double DonGiaGoc { get; init; }
        public double? DonGiaSauGiam { get; init; }
        public double TienGiamMon { get; init; }
        public double ThanhTien { get; init; }
    }

    /// <summary>AdminHoaDon GET {id}.</summary>
    public sealed record HoaDonQuanTriChiTietDto
    {
        public string MaHoaDon { get; init; } = null!;
        public DateTime? NgayDat { get; init; }
        public string? TrangThai { get; init; }
        public string? DiaChiGiao { get; init; }
        public double? TongTienHang { get; init; }
        public double? TienGiamVoucher { get; init; }
        public double? TongThanhToan { get; init; }
        public KhachHangHoaDonDto KhachHang { get; init; } = null!;
        public string? NhanVienPhuTrach { get; init; }
        public string? KhuyenMai { get; init; }
        public IEnumerable<ThanhToanHoaDonDto> ThanhToan { get; init; } = null!;
        public IEnumerable<ChiTietHoaDonQuanTriDto> ChiTiet { get; init; } = null!;
    }

    /// <summary>AdminHoaDon GET {id}/LichSuTrangThai — 1 dòng (Select của EF).</summary>
    public sealed record LichSuTrangThaiDto
    {
        public string MaLichSu { get; init; } = null!;
        public string? TrangThai { get; init; }
        public DateTime? ThoiGian { get; init; }
        public string? GhiChu { get; init; }
    }

    /// <summary>AdminHoaDon PUT {id}/TrangThai — thay anonymous <c>new { message, trangThai, hoanKho }</c>.</summary>
    public sealed record CapNhatTrangThaiHoaDonKetQua
    {
        public string Message { get; init; } = null!;
        public string TrangThai { get; init; } = null!;
        public string? HoanKho { get; init; }
    }
}
