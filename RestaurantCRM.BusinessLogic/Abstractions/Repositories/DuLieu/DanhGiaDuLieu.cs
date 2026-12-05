namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories
{
    /// <summary>Một dòng chi tiết đánh giá món để phân tích theo món (AdminDanhGia GET PhanTichMon) – trước là anonymous type.</summary>
    public sealed record ChiTietDanhGiaPhanTichDuLieu
    {
        public string MaDanhGia { get; init; } = null!;
        public string MaMon { get; init; } = null!;
        public string? TenMon { get; init; }
        public int? SoSao { get; init; }
        public int? SoSaoDon { get; init; }
        public string? NoiDung { get; init; }
        public DateTime? NgayDanhGia { get; init; }
        public bool HienThi { get; init; }
    }
}
