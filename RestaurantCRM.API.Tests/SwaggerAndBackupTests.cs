using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using RestaurantCRM.API.Tests.Infrastructure;

namespace RestaurantCRM.API.Tests;

[Collection("Api")]
public class SwaggerAndBackupTests(ApiFactory api)
{
    /// <summary>
    /// Xuất swagger.json ra docs/swagger_{SWAGGER_TAG}.json (mặc định "after"; baseline ghi bằng SWAGGER_TAG=before).
    /// Nếu đã có docs/swagger_before.json thì so khớp paths + components.
    /// </summary>
    [Fact]
    public async Task SwaggerExport()
    {
        var c = api.AnDanh();
        var json = await c.GetStringAsync("/swagger/v1/swagger.json");
        var node = JsonNode.Parse(json)!;
        var pretty = node.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

        var docs = Path.Combine(TestDatabase.RepoRoot, "docs");
        Directory.CreateDirectory(docs);
        var tag = Environment.GetEnvironmentVariable("SWAGGER_TAG") ?? "after";
        File.WriteAllText(Path.Combine(docs, $"swagger_{tag}.json"), pretty.Replace("\r\n", "\n"));

        var before = Path.Combine(docs, "swagger_before.json");
        if (tag != "before" && File.Exists(before))
        {
            var b = JsonNode.Parse(File.ReadAllText(before))!;
            Assert.Equal(b["paths"]!.ToJsonString(), node["paths"]!.ToJsonString());
            Assert.Equal(b["components"]?.ToJsonString(), node["components"]?.ToJsonString());
        }
    }

    [Fact]
    public async Task Backup_KhongGhiFile()
    {
        var s = Scenario.Start(api, "AdminBackup_ChiDoc");
        await s.Get(api.AnDanh(), "/api/AdminBackup", "an danh");
        await s.Get(api.Khach("KH001"), "/api/AdminBackup", "khach");
        await s.Get(api.NhanVien(), "/api/AdminBackup/download/..%2Fx.bak", "download ten khong an toan");
        await s.Get(api.NhanVien(), "/api/AdminBackup/download/khong_co_file_nay.bak", "download khong ton tai");
        await s.Delete(api.NhanVien(), "/api/AdminBackup/khong_co_file_nay.bak", "xoa khong ton tai");
        await s.Post(api.NhanVien(), "/api/AdminBackup/restore", new { fileName = "khong_co_file_nay.bak" }, "restore khong ton tai");
        await s.Verify();
    }
}
