namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>KhachHang DangKy / AdminKhachHang POST — thay anonymous <c>new { message, maKhachHang }</c>.</summary>
    public sealed record KhachHangMoiKetQua
    {
        public string Message { get; init; } = null!;
        public string MaKhachHang { get; init; } = null!;
    }

    /// <summary>KhachHang DangNhap — phần <c>khachHang</c> trong phản hồi.</summary>
    public sealed record KhachHangDangNhapDto
    {
        public string MaKhachHang { get; init; } = null!;
        public string? HoTen { get; init; }
        public string? Email { get; init; }
        public string? SoDienThoai { get; init; }
        public string? DiaChi { get; init; }
    }

    /// <summary>KhachHang DangNhap — thay anonymous <c>new { message, token, khachHang }</c>.</summary>
    public sealed record DangNhapKhachHangKetQua
    {
        public string Message { get; init; } = null!;
        public string Token { get; init; } = null!;
        public KhachHangDangNhapDto KhachHang { get; init; } = null!;
    }

    /// <summary>KhachHang GET ThongTin/{id}.</summary>
    public sealed record ThongTinKhachHangDto
    {
        public string MaKhachHang { get; init; } = null!;
        public string? HoTen { get; init; }
        public string? Email { get; init; }
        public string? SoDienThoai { get; init; }
        public DateOnly? NgaySinh { get; init; }
        public string? GioiTinh { get; init; }
        public string? DiaChi { get; init; }
    }

    /// <summary>AdminKhachHang GET list — 1 khách (Select của EF).</summary>
    public sealed record KhachHangQuanTriDto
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
    }

    /// <summary>AdminKhachHang GET TraCuuSdt — tra khách theo SĐT ở form tạo đơn (chỉ mã + họ tên).</summary>
    public sealed record KhachHangTraCuuDto
    {
        public bool TimThay { get; init; }
        public string? MaKhachHang { get; init; }
        public string? HoTen { get; init; }
    }

    /// <summary>AdminKhachHang GET TraCuu — danh sách nhẹ khách hàng đang hoạt động cho popup nút "..." ở POS.</summary>
    public sealed record KhachHangTraCuuItemDto
    {
        public string MaKhachHang { get; init; } = null!;
        public string? HoTen { get; init; }
        public string? SoDienThoai { get; init; }
        public int SoDonHang { get; init; }
        public double TongChiTieu { get; init; }
    }

    /// <summary>AdminKhachHang GET {id} — 1 dòng LichSuDanhGia (Select của EF).</summary>
    public sealed record LichSuDanhGiaKhachDto
    {
        public string MaDanhGia { get; init; } = null!;
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public int? SoSao { get; init; }
        public string? NoiDung { get; init; }
        public DateTime? NgayDanhGia { get; init; }
        public DateTime? NgayCapNhat { get; init; }
        public bool HienThi { get; init; }
    }

    /// <summary>AdminKhachHang GET {id} — 1 dòng LichSuKhaoSat (Select của EF).</summary>
    public sealed record LichSuKhaoSatKhachDto
    {
        public string MaPhieuTraLoi { get; init; } = null!;
        public string? MaKhaoSat { get; init; }
        public string? TenKhaoSat { get; init; }
        public DateTime? NgayTraLoi { get; init; }
    }

    /// <summary>AdminKhachHang GET {id} — 1 dòng LichSuHoaDon (Select của EF).</summary>
    public sealed record LichSuHoaDonKhachDto
    {
        public string MaHoaDon { get; init; } = null!;
        public DateTime? NgayDat { get; init; }
        public double? TongTien { get; init; }
        public string? TrangThai { get; init; }
    }

    /// <summary>AdminKhachHang GET {id} — 1 món trong MonUaThich.</summary>
    public sealed record MonUaThichKhachDto
    {
        public string MaMon { get; init; } = null!;
        public string TenMon { get; init; } = null!;
        public string? TenLoaiMon { get; init; }
        public int SoLanGoi { get; init; }
        public double TyLeDon { get; init; }
        public int SoLuongDaMua { get; init; }
        public DateTime? LanGanNhat { get; init; }
        public string MucDo { get; init; } = null!;
        public bool YeuThich { get; init; }
    }

    /// <summary>AdminKhachHang GET {id}.</summary>
    public sealed record KhachHangChiTietDto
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
        public List<LichSuHoaDonKhachDto> LichSuHoaDon { get; init; } = null!;
        public List<LichSuDanhGiaKhachDto> LichSuDanhGia { get; init; } = null!;
        public List<LichSuKhaoSatKhachDto> LichSuKhaoSat { get; init; } = null!;
        public int SoDonHoanTat { get; init; }
        public List<MonUaThichKhachDto> MonUaThich { get; init; } = null!;
    }

    /// <summary>AdminKhachHang GET {id}/SoThich — 1 đáp án đã chọn.</summary>
    public sealed record SoThichDapAnKhachDto
    {
        public string? MaTuyChon { get; init; }
        public string? NoiDung { get; init; }
        public string? MaMon { get; init; }
        public bool NgungBan { get; init; }
    }

    /// <summary>AdminKhachHang GET {id}/SoThich — 1 câu hỏi.</summary>
    public sealed record SoThichCauHoiKhachDto
    {
        public string MaCauHoi { get; init; } = null!;
        public string? CauHoi { get; init; }
        public string? Loai { get; init; }
        public bool LaDiUng { get; init; }
        public List<SoThichDapAnKhachDto> DapAn { get; init; } = null!;
        public string? NoiDung { get; init; }
    }

    /// <summary>AdminKhachHang GET {id}/SoThich — thay 2 anonymous <c>new { daKhaiBao, ngayCapNhat, cauHoi }</c>.</summary>
    public sealed record SoThichKhachHangDto
    {
        public bool DaKhaiBao { get; init; }
        public DateTime? NgayCapNhat { get; init; }
        public List<SoThichCauHoiKhachDto> CauHoi { get; init; } = null!;
    }

    /// <summary>AdminKhachHang PUT {id}/Status — thay anonymous <c>new { message, trangThai }</c>.</summary>
    public sealed record TrangThaiKhachHangKetQua
    {
        public string Message { get; init; } = null!;
        public string TrangThai { get; init; } = null!;
    }

    /// <summary>AdminKhachHang DELETE — thay anonymous <c>new { message, isLocked }</c>.</summary>
    public sealed record XoaKhachHangKetQua
    {
        public string Message { get; init; } = null!;
        public bool IsLocked { get; init; }
    }
}
