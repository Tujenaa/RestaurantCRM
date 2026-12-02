using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Helpers;

/// <summary>
/// Yêu cầu nhân viên đang hoạt động (TrangThai == Active) và sở hữu ít nhất 1 trong các mã quyền khai báo
/// trong VAI_TRO_QUYEN. Nếu <see cref="MaQuyens"/> rỗng: chỉ yêu cầu nhân viên đang Active.
/// </summary>
public sealed class YeuCauQuyenRequirement : IAuthorizationRequirement
{
    public string[] MaQuyens { get; }

    public YeuCauQuyenRequirement(params string[] maQuyens)
    {
        MaQuyens = maQuyens ?? Array.Empty<string>();
    }
}

/// <summary>
/// Gắn lên Controller/Action quản trị để bắt buộc nhân viên có ít nhất 1 mã quyền trong VAI_TRO_QUYEN.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class YeuCauQuyenAttribute : AuthorizeAttribute
{
    public YeuCauQuyenAttribute(params string[] maQuyens)
    {
        Policy = QuyenPolicyProvider.TaoTenPolicy(maQuyens);
    }
}

/// <summary>Tạo AuthorizationPolicy động cho prefix "PERM:" và policy "NhanVienHoatDong".</summary>
public sealed class QuyenPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public const string Prefix = "PERM:";
    public const string PolicyNhanVienHoatDong = "NhanVienHoatDong";

    public QuyenPolicyProvider(IOptions<AuthorizationOptions> options) : base(options) { }

    public static string TaoTenPolicy(params string[] maQuyens) =>
        maQuyens == null || maQuyens.Length == 0
            ? PolicyNhanVienHoatDong
            : Prefix + string.Join(",", maQuyens);

    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (string.Equals(policyName, PolicyNhanVienHoatDong, StringComparison.Ordinal))
        {
            var p = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireRole(VaiTroToken.NhanVien)
                .AddRequirements(new YeuCauQuyenRequirement())
                .Build();
            return Task.FromResult<AuthorizationPolicy?>(p);
        }

        if (policyName.StartsWith(Prefix, StringComparison.Ordinal))
        {
            var quyens = policyName.Substring(Prefix.Length)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var p = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireRole(VaiTroToken.NhanVien)
                .AddRequirements(new YeuCauQuyenRequirement(quyens))
                .Build();
            return Task.FromResult<AuthorizationPolicy?>(p);
        }

        return base.GetPolicyAsync(policyName);
    }
}

/// <summary>
/// Kiểm tra trạng thái Active và danh sách quyền VAI_TRO_QUYEN trực tiếp từ CSDL (cache theo phạm vi 1 HTTP request).
/// Giúp thu hồi quyền / khóa tài khoản có hiệu lực tức thì mà không phải đợi JWT hết hạn.
/// </summary>
public sealed class KiemTraQuyenHandler : AuthorizationHandler<YeuCauQuyenRequirement>
{
    private const string CacheKey = "__RestaurantCRM_TrangThaiQuyenNV";

    private readonly IKiemTraQuyenService _kiemTraQuyen;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public KiemTraQuyenHandler(IKiemTraQuyenService kiemTraQuyen, IHttpContextAccessor httpContextAccessor)
    {
        _kiemTraQuyen = kiemTraQuyen;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, YeuCauQuyenRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true || !context.User.IsInRole(VaiTroToken.NhanVien))
        {
            return;
        }

        var maNhanVien = context.User.MaNguoiDung();
        if (string.IsNullOrWhiteSpace(maNhanVien))
        {
            return;
        }

        var httpContext = _httpContextAccessor.HttpContext;
        TrangThaiQuyenNhanVien trangThai;

        if (httpContext != null && httpContext.Items.TryGetValue(CacheKey, out var cached) && cached is TrangThaiQuyenNhanVien cachedState)
        {
            trangThai = cachedState;
        }
        else
        {
            trangThai = await _kiemTraQuyen.LayTrangThaiVaQuyenAsync(maNhanVien);
            if (httpContext != null)
            {
                httpContext.Items[CacheKey] = trangThai;
            }
        }

        if (trangThai.CoQuyen(requirement.MaQuyens))
        {
            context.Succeed(requirement);
        }
    }
}
