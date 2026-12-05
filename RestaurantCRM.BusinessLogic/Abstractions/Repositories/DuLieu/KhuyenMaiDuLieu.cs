namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories
{
    /// <summary>
    /// Dữ liệu thô 1 voucher (đơn / loại / món) đọc cho màn quản trị, trước khi tính trạng thái hiển thị
    /// (AdminKhuyenMai GET Voucher). Truy vấn vẫn chiếu ra anonymous type như cũ, đổi sang record sau khi đọc.
    /// </summary>
    public sealed record VoucherThoDuLieu
    {
        public string MaKmvoucher { get; init; } = null!;
        public string? MaVoucher { get; init; }
        public string? MaChuongTrinh { get; init; }
        public string? TenChuongTrinh { get; init; }
        public DateOnly? NgayBatDau { get; init; }
        public DateOnly? NgayKetThuc { get; init; }
        public int SoLuongDaDung { get; init; }
        public int? SoLuongToiDa { get; init; }
        public bool IsDeleted { get; init; }
        public double? PhanTramGiam { get; init; }
        public double? TienGiam { get; init; }
        public double? GiaTriDonToiThieu { get; init; }
        public double? GiamToiDa { get; init; }
        public string? MaLoaiMon { get; init; }
        public string? TenLoaiMon { get; init; }
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
    }

    /// <summary>
    /// Dữ liệu thô 1 lượt dùng khuyến mãi (AdminKhuyenMai GET LichSu), kèm dữ liệu để service tính
    /// trạng thái chương trình / trạng thái mã. Repository chỉ đọc, không tính trạng thái.
    /// </summary>
    public sealed record LuotDungThoDuLieu
    {
        public string MaHoaDon { get; init; } = null!;
        public DateTime? ThoiGian { get; init; }
        public string? MaKhachHang { get; init; }
        public string? TenKhachHang { get; init; }
        public string? TenNhanVien { get; init; }
        public string? TrangThaiDon { get; init; }
        public string? MaChuongTrinh { get; init; }
        public string? TenChuongTrinh { get; init; }
        public DateOnly? NgayBatDau { get; init; }
        public DateOnly? NgayKetThuc { get; init; }
        public string MaKmvoucher { get; init; } = null!;
        public string? MaVoucher { get; init; }
        /// <summary>TOAN_DON / THEO_LOAI / THEO_MON.</summary>
        public string PhamViApDung { get; init; } = null!;
        public string? TenMon { get; init; }
        public int? SoLuong { get; init; }
        public double TienGiam { get; init; }
        public double? TongThanhToan { get; init; }
        /// <summary>Số lượt đã dùng của mã (toàn thời gian, không tính đơn đã hủy) – cùng cách đếm màn quản trị voucher.</summary>
        public int SoLuongDaDung { get; init; }
        public int? SoLuongToiDa { get; init; }
        public bool IsDeleted { get; init; }
    }
}
