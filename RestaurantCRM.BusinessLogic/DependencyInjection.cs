using Microsoft.Extensions.DependencyInjection;

namespace RestaurantCRM.BusinessLogic;

public static class DependencyInjection
{
    /// <summary>Đăng ký các service nghiệp vụ (Scoped: dùng chung DbContext/transaction trong một request).</summary>
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.ILoaiMonService, RestaurantCRM.BusinessLogic.Services.LoaiMonService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IMonAnService, RestaurantCRM.BusinessLogic.Services.MonAnService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IAdminMonAnService, RestaurantCRM.BusinessLogic.Services.AdminMonAnService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.INhaCungCapService, RestaurantCRM.BusinessLogic.Services.NhaCungCapService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.INguyenLieuService, RestaurantCRM.BusinessLogic.Services.NguyenLieuService>();
        return services;
    }
}
