using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace RestaurantCRM.API.Helpers;

/// <summary>
/// Cấu hình giới hạn tần suất (Rate Limiting) theo địa chỉ IP nhằm chống dò mật khẩu (brute-force)
/// trên các endpoint đăng nhập và đổi mật khẩu.
/// </summary>
public static class GioiHanTanSuat
{
    /// <summary>Tối đa 5 lần / 1 phút mỗi IP cho đăng nhập nhân viên &amp; khách hàng.</summary>
    public const string DangNhap = "RateLimit_DangNhap";

    /// <summary>Tối đa 5 lần / 5 phút mỗi IP cho đổi mật khẩu.</summary>
    public const string DoiMatKhau = "RateLimit_DoiMatKhau";

    public static IServiceCollection AddGioiHanTanSuat(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
                await context.HttpContext.Response.WriteAsync(
                    "Bạn đã thao tác quá số lần cho phép. Vui lòng thử lại sau ít phút.",
                    cancellationToken);
            };

            options.AddPolicy(DangNhap, httpContext =>
            {
                var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: $"login:{ip}",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });

            options.AddPolicy(DoiMatKhau, httpContext =>
            {
                var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: $"pw:{ip}",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(5),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });
        });

        return services;
    }
}
