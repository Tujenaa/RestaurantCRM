using System.Collections.Generic;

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

    public class NhanVienDto
    {
        public string MaNhanVien { get; set; } = null!;
        public string? MaVaiTro { get; set; }
        public string? TenVaiTro { get; set; }
        public string? TenDangNhap { get; set; }
        public string? HoTen { get; set; }
        public string? TrangThai { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();
    }

    public class VaiTroDto
    {
        public string MaVaiTro { get; set; } = null!;
        public string? TenVaiTro { get; set; }
        public string? MoTa { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();
        public int SoLuongNhanVien { get; set; }
    }

    public class PermissionDefinitionDto
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Group { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}
