namespace RestaurantCRM.BusinessLogic.DTOs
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
        public int? SoLuongToiThieu { get; init; }
    }
}
