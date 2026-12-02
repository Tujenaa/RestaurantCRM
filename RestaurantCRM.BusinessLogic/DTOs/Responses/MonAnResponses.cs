namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>Phản hồi chỉ có thông báo — thay cho anonymous <c>new { Message = ... }</c>.</summary>
    public sealed record ThongBaoKetQua
    {
        public string Message { get; init; } = null!;
    }

    /// <summary>MonAn (Web) GET list / TheoLoai / {id} — thứ tự và kiểu giống anonymous object cũ.</summary>
    public sealed record MonAnBanDto
    {
        public string? MaMon { get; init; }
        public string? MaLoaiMon { get; init; }
        public string? TenMon { get; init; }
        public string? MoTa { get; init; }
        public string? DuongDanAnh { get; init; }
        public double? DonGia { get; init; }
        public int SoLuong { get; init; }
        public bool ConHang { get; init; }
        public string? TrangThai { get; init; }
        public double DonGiaSauGiam { get; init; }
    }

    /// <summary>AdminMonAn GET list / {id}.</summary>
    public sealed record MonAnQuanTriDto
    {
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public string? MaLoaiMon { get; init; }
        public string? TenLoaiMon { get; init; }
        public double? DonGia { get; init; }
        public string? MoTa { get; init; }
        public string? DuongDanAnh { get; init; }
        public string? TrangThai { get; init; }
        public double GiaVonUocTinh { get; init; }
        public int SoLuong { get; init; }
        public List<DinhLuongDetailDto> DinhLuong { get; init; } = null!;
    }

    /// <summary>AdminMonAn POST (body của CreatedAtAction).</summary>
    public sealed record ThemMonAnKetQua
    {
        public string Message { get; init; } = null!;
        public string MaMon { get; init; } = null!;
        public string? TenMon { get; init; }
    }
}
