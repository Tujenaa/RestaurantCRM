using Microsoft.Extensions.DependencyInjection;

namespace RestaurantCRM.BusinessLogic;

public static class DependencyInjection
{
    /// <summary>Đăng ký các service nghiệp vụ (Scoped: dùng chung DbContext/transaction trong một request).</summary>
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        return services;
    }
}
