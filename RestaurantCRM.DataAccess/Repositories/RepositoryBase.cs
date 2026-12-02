using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

/// <summary>
/// Lớp cơ sở cho repository: giữ DbContext Scoped dùng chung.
/// Quy ước khi chuyển truy vấn từ tầng nghiệp vụ xuống: giữ nguyên biểu thức LINQ (thứ tự toán tử, AsNoTracking)
/// và giữ nguyên tên biến được lambda tham chiếu, vì EF đặt tên tham số SQL theo tên biến đó.
/// </summary>
public abstract class RepositoryBase(RestaurantCrmContext db)
{
    protected RestaurantCrmContext Db { get; } = db;
}
