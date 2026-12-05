namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories
{
    /// <summary>Một đáp án sở thích khách đã chọn (AdminKhaoSat GET SoThich/KhachHang) – trước là anonymous type.</summary>
    public sealed record DapAnSoThichDuLieu
    {
        public string MaKhachHang { get; init; } = null!;
        public string MaTuyChon { get; init; } = null!;
        public string? MaCauHoi { get; init; }
    }

    /// <summary>Khách có phiếu sở thích và các câu đã trả lời – trước là anonymous type.</summary>
    public sealed record KhachCoPhieuSoThichDuLieu
    {
        public string MaKhachHang { get; init; } = null!;
        public List<string?> MaCauHois { get; init; } = null!;
    }

    /// <summary>Một dòng đối tượng khảo sát (AdminKhaoSat GET {id}/DoiTuong) – trước là anonymous type.</summary>
    public sealed record DoiTuongKhaoSatDuLieu
    {
        public string MaKhachHang { get; init; } = null!;
        public string? HoTen { get; init; }
        public string? SoDienThoai { get; init; }
        public bool? DaHoanThanh { get; init; }
    }
}
