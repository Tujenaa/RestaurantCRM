using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace RestaurantCRM.API.Helpers;

/// <summary>Tên vai trò ghi trong JWT (claim Role).</summary>
public static class VaiTroToken
{
    /// <summary>Nhân viên / quản trị đăng nhập từ ứng dụng quản lý (RestaurantCRM.App).</summary>
    public const string NhanVien = "NhanVien";

    /// <summary>Khách hàng đăng nhập từ website (RestaurantCRM.Web).</summary>
    public const string KhachHang = "KhachHang";
}

/// <summary>Tạo và cấu hình JWT dùng chung cho đăng nhập nhân viên và khách hàng.</summary>
public static class JwtHelper
{
    private static byte[]? _key;

    /// <summary>Khóa ký lấy từ cấu hình "Jwt:Key" (gọi 1 lần lúc khởi động trong Program.cs).</summary>
    public static byte[] KhoiTao(IConfiguration config)
    {
        var key = config["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
            throw new InvalidOperationException("Thiếu cấu hình Jwt:Key (tối thiểu 32 ký tự) trong appsettings.json.");
        _key = Encoding.UTF8.GetBytes(key);
        return _key;
    }

    public static string TaoToken(string ma, string? ten, string vaiTro, TimeSpan hieuLuc)
    {
        if (_key == null) throw new InvalidOperationException("JwtHelper chưa được khởi tạo.");

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, ma),
                new Claim(ClaimTypes.Name, ten ?? ""),
                new Claim(ClaimTypes.Role, vaiTro)
            }),
            Expires = DateTime.UtcNow.Add(hieuLuc),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(_key), SecurityAlgorithms.HmacSha256Signature)
        });
        return handler.WriteToken(token);
    }

    /// <summary>Mã nhân viên / mã khách hàng của người đang gọi API (null nếu chưa đăng nhập).</summary>
    public static string? MaNguoiDung(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier);
}

/// <summary>
/// Mọi controller Admin* (trừ AdminAuth = đăng nhập) và ThongKe chỉ cho nhân viên đã đăng nhập gọi.
/// Áp dụng tự động theo tên, nên controller Admin mới thêm sau này cũng được bảo vệ.
/// </summary>
public sealed class ChiNhanVienConvention : IControllerModelConvention
{
    private static readonly AuthorizationPolicy Policy =
        new AuthorizationPolicyBuilder().RequireAuthenticatedUser().RequireRole(VaiTroToken.NhanVien).Build();

    public void Apply(ControllerModel controller)
    {
        var ten = controller.ControllerName;
        bool laAdmin = ten.StartsWith("Admin", StringComparison.Ordinal) && ten != "AdminAuth";
        if (laAdmin || ten == "ThongKe")
        {
            controller.Filters.Add(new AuthorizeFilter(Policy));
        }
    }
}
