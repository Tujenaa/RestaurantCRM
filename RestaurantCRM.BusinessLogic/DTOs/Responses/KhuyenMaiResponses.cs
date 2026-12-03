namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>Thay anonymous <c>new { message, data = entity }</c>; kiểu khai báo của Data giữ đúng kiểu entity như cũ.</summary>
    public sealed record DuLieuKetQua<T>
    {
        public string Message { get; init; } = null!;
        public T Data { get; init; } = default!;
    }

    /// <summary>Thay anonymous <c>new { message, softDeleted }</c>.</summary>
    public sealed record XoaMemKetQua
    {
        public string Message { get; init; } = null!;
        public bool SoftDeleted { get; init; }
    }

    /// <summary>KhuyenMai GET Vouchers — 1 voucher (Select của EF, dùng chung cho 3 bảng rồi Concat).</summary>
    public sealed record VoucherCongKhaiDto
    {
        public string MaKmvoucher { get; init; } = null!;
        public string? MaVoucher { get; init; }
        public string? TenChuongTrinh { get; init; }
        public double? PhanTramGiam { get; init; }
        public double? TienGiam { get; init; }
        public double? GiaTriDonToiThieu { get; init; }
        public double? GiamToiDa { get; init; }
        public string PhamViApDung { get; init; } = null!;
        public string? MaLoaiMon { get; init; }
        public string? TenLoaiMon { get; init; }
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public int? SoLuongToiDa { get; init; }
        public DateOnly? NgayBatDau { get; init; }
        public DateOnly? NgayKetThuc { get; init; }
        public string? MaChuongTrinh { get; init; }
        public string TrangThai { get; init; } = null!;
        public string HinhThuc { get; init; } = null!;
    }

    /// <summary>KhuyenMai GET KiemTraVoucher — mã không hợp lệ (<c>new { valid = false, message }</c>).</summary>
    public sealed record KiemTraVoucherLoi
    {
        public bool Valid { get; init; }
        public string Message { get; init; } = null!;
    }

    /// <summary>
    /// KhuyenMai GET KiemTraVoucher — hợp lệ, voucher toàn đơn / theo loại (có <c>giaTriDonToiThieu</c>).
    /// Nhánh theo loại cũ gán <c>giaTriGiamThucTe = 0</c> (int): JSON vẫn là <c>0</c> như khi là double.
    /// </summary>
    public sealed record KiemTraVoucherHopLe
    {
        public bool Valid { get; init; }
        public string? MaVoucher { get; init; }
        public string MaKmvoucher { get; init; } = null!;
        public string? TenChuongTrinh { get; init; }
        public double? PhanTramGiam { get; init; }
        public double? TienGiam { get; init; }
        public double? GiaTriDonToiThieu { get; init; }
        public double? GiamToiDa { get; init; }
        public string PhamViApDung { get; init; } = null!;
        public string? MaLoaiMon { get; init; }
        public string? TenLoaiMon { get; init; }
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public int SoLuongToiDa { get; init; }
        public double GiaTriGiamThucTe { get; init; }
        public double TongTienSauGiam { get; init; }
        public string Message { get; init; } = null!;
    }

    /// <summary>KhuyenMai GET KiemTraVoucher — hợp lệ, voucher theo món (KHÔNG có <c>giaTriDonToiThieu</c>, đúng như cũ).</summary>
    public sealed record KiemTraVoucherMonHopLe
    {
        public bool Valid { get; init; }
        public string? MaVoucher { get; init; }
        public string MaKmvoucher { get; init; } = null!;
        public string? TenChuongTrinh { get; init; }
        public double? PhanTramGiam { get; init; }
        public double? TienGiam { get; init; }
        public double? GiamToiDa { get; init; }
        public string PhamViApDung { get; init; } = null!;
        public string? MaLoaiMon { get; init; }
        public string? TenLoaiMon { get; init; }
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public int SoLuongToiDa { get; init; }
        public double GiaTriGiamThucTe { get; init; }
        public double TongTienSauGiam { get; init; }
        public string Message { get; init; } = null!;
    }

    /// <summary>AdminKhuyenMai GET ChuongTrinh — 1 chương trình (Select của EF).</summary>
    public sealed record ChuongTrinhKhuyenMaiDto
    {
        public string MaChuongTrinh { get; init; } = null!;
        public string? TenChuongTrinh { get; init; }
        public DateOnly? NgayBatDau { get; init; }
        public DateOnly? NgayKetThuc { get; init; }
        public string TrangThai { get; init; } = null!;
        public int SoLuongVoucher { get; init; }
    }

    /// <summary>AdminKhuyenMai GET Voucher — 1 voucher (3 bảng Concat).</summary>
    public sealed record VoucherQuanTriDto
    {
        public string MaKmvoucher { get; init; } = null!;
        public string? MaVoucher { get; init; }
        public string? MaChuongTrinh { get; init; }
        public string? TenChuongTrinh { get; init; }
        public DateOnly? NgayBatDau { get; init; }
        public DateOnly? NgayKetThuc { get; init; }
        public int SoLuongDaDung { get; init; }
        public int? SoLuongToiDa { get; init; }
        public string TrangThai { get; init; } = null!;
        public double? PhanTramGiam { get; init; }
        public double? TienGiam { get; init; }
        public double? GiaTriDonToiThieu { get; init; }
        public double? GiamToiDa { get; init; }
        public string PhamViApDung { get; init; } = null!;
        public string? MaLoaiMon { get; init; }
        public string? TenLoaiMon { get; init; }
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public string HinhThuc { get; init; } = null!;
    }

    /// <summary>AdminKhuyenMai GET AvailableDishes — 1 món.</summary>
    public sealed record MonApDungKhuyenMaiDto
    {
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public double? DonGia { get; init; }
        public string? MaLoaiMon { get; init; }
        public string? DuongDanAnh { get; init; }
        public double GiaVonUocTinh { get; init; }
    }

    /// <summary>AdminKhuyenMai GET LichSu — 1 lượt dùng khuyến mãi (1 hóa đơn dùng voucher toàn đơn, hoặc 1 dòng chi tiết dùng KM loại/món).</summary>
    public sealed record LuotDungKhuyenMaiDto
    {
        public string MaHoaDon { get; init; } = null!;
        public DateTime? ThoiGian { get; init; }
        public string? MaKhachHang { get; init; }
        public string? TenKhachHang { get; init; }
        public string? TenNhanVien { get; init; }
        public string? TrangThaiDon { get; init; }
        public string? MaChuongTrinh { get; init; }
        public string? TenChuongTrinh { get; init; }
        public string MaKmvoucher { get; init; } = null!;
        public string? MaVoucher { get; init; }
        /// <summary>TOAN_DON / THEO_LOAI / THEO_MON.</summary>
        public string PhamViApDung { get; init; } = null!;
        public string? TenMon { get; init; }
        public int? SoLuong { get; init; }
        public double TienGiam { get; init; }
        public double? TongThanhToan { get; init; }
        /// <summary>Lượt dùng được tính vào thống kê (đơn chưa hủy). Do service gắn, client chỉ đọc.</summary>
        public bool TinhVaoTong { get; init; }
        /// <summary>Trạng thái hiện tại của chương trình: Đang áp dụng / Chưa diễn ra / Đã kết thúc.</summary>
        public string TrangThaiChuongTrinh { get; init; } = null!;
        /// <summary>Trạng thái hiện tại của mã khuyến mãi (cùng quy tắc màn quản trị voucher).</summary>
        public string TrangThaiMa { get; init; } = null!;
    }

    /// <summary>AdminKhuyenMai GET LichSu — tóm tắt (không tính đơn đã hủy) + danh sách lượt dùng.</summary>
    public sealed record LichSuKhuyenMaiDto
    {
        public int SoLuotDung { get; init; }
        public int SoHoaDon { get; init; }
        public int SoKhach { get; init; }
        public double TongTienGiam { get; init; }
        public List<LuotDungKhuyenMaiDto> DanhSach { get; init; } = new();
    }

    /// <summary>AdminKhuyenMai GET LoaiMon — 1 loại (Select của EF).</summary>
    public sealed record LoaiMonRutGonDto
    {
        public string? MaLoaiMon { get; init; }
        public string? TenLoaiMon { get; init; }
    }
}
