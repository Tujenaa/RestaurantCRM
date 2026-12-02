using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using RestaurantCRM.API.Helpers;

namespace RestaurantCRM.API.Tests.Infrastructure;

/// <summary>Chạy API thật trong bộ nhớ, trỏ vào CSDL RestaurantCRM_Test.</summary>
internal sealed class InMemoryApi : WebApplicationFactory<Program>
{
    static InMemoryApi()
    {
        // AddDataAccess đọc chuỗi kết nối trước builder.Build(), nên đặt bằng biến môi trường cho chắc.
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", TestDatabase.ConnectionString);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultConnection", TestDatabase.ConnectionString);
    }
}

/// <summary>Fixture dùng chung (public) bọc WebApplicationFactory&lt;Program&gt; (Program là internal).</summary>
public sealed class ApiFactory : IDisposable
{
    private readonly InMemoryApi _app = new();

    public HttpClient Client(string? vaiTro = null, string? ma = null)
    {
        var c = _app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        if (vaiTro != null && ma != null)
        {
            var token = JwtHelper.TaoToken(ma, ma, vaiTro, TimeSpan.FromHours(1));
            c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return c;
    }

    /// <summary>Khởi động host (chạy Program, gồm câu SQL bổ sung cột lúc start) nếu chưa chạy.</summary>
    public void EnsureStarted() => _ = _app.Server;

    public HttpClient NhanVien(string ma = "NV01") => Client(VaiTroToken.NhanVien, ma);
    public HttpClient Khach(string ma) => Client(VaiTroToken.KhachHang, ma);
    public HttpClient AnDanh() => Client();

    public void Dispose() => _app.Dispose();
}
