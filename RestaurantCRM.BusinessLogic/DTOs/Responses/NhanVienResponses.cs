namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>AdminNhanVien POST — thay anonymous <c>new { message, maNhanVien }</c>.</summary>
    public sealed record NhanVienMoiKetQua
    {
        public string Message { get; init; } = null!;
        public string MaNhanVien { get; init; } = null!;
    }

    /// <summary>AdminVaiTro POST — thay anonymous <c>new { message, maVaiTro }</c>.</summary>
    public sealed record VaiTroMoiKetQua
    {
        public string Message { get; init; } = null!;
        public string MaVaiTro { get; init; } = null!;
    }

    /// <summary>AdminAuth Login — phần <c>userInfo</c>.</summary>
    public sealed record NhanVienDangNhapDto
    {
        public string Id { get; init; } = null!;
        public string? HoTen { get; init; }
        public string? Username { get; init; }
    }

    /// <summary>AdminAuth Login — thay anonymous <c>new { message, token, role, roleId, userInfo, permissions }</c>.</summary>
    public sealed record DangNhapNhanVienKetQua
    {
        public string Message { get; init; } = null!;
        public string Token { get; init; } = null!;
        public string Role { get; init; } = null!;
        public string? RoleId { get; init; }
        public NhanVienDangNhapDto UserInfo { get; init; } = null!;
        public List<string> Permissions { get; init; } = null!;
    }
}
