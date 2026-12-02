using Microsoft.Data.SqlClient;

namespace RestaurantCRM.API.Tests.Infrastructure;

/// <summary>Chuẩn bị dữ liệu đặc biệt cho một luồng test (chỉ chạy trên CSDL test).</summary>
public static class Sql
{
    public static void Exec(string sql)
    {
        using var cn = new SqlConnection(TestDatabase.ConnectionString);
        cn.Open();
        using var cmd = new SqlCommand(sql, cn);
        cmd.ExecuteNonQuery();
    }
}
