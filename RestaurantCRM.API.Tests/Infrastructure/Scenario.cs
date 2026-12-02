using System.Net.Http.Json;
using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace RestaurantCRM.API.Tests.Infrastructure;

[CollectionDefinition("Api", DisableParallelization = true)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory> { }

/// <summary>
/// Một luồng nghiệp vụ: tạo lại CSDL, chạy lần lượt các request, ghi status + content-type + body của từng bước
/// và phần chênh lệch dữ liệu CSDL sau luồng. Ghi snapshot khi SNAPSHOT_RECORD=1, ngược lại so khớp 100%.
/// </summary>
public sealed class Scenario
{
    private static readonly JsonSerializerOptions Pretty = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _name;
    private readonly JsonArray _steps = new();
    private readonly DbState _truoc;
    public ApiFactory Api { get; }

    private Scenario(ApiFactory api, string name)
    {
        Api = api;
        _name = name;
        TestDatabase.Recreate();
        ResetStatics();
        _truoc = DbState.Capture();
        // Khởi động app trước (Program chạy câu SQL bổ sung cột lúc start) rồi mới bắt đầu ghi SQL của luồng
        api.EnsureStarted();
        SqlCapture.Start();
    }

    public static Scenario Start(ApiFactory api, string name) => new(api, name);

    /// <summary>Đưa bộ đếm tĩnh sinh mã hóa đơn về trạng thái khởi động, để kết quả không phụ thuộc thứ tự chạy test.</summary>
    private static void ResetStatics()
    {
        var cg = typeof(RestaurantCRM.BusinessLogic.Services.CodeGenerator);
        cg.GetField("_lastHoaDonPrefix", BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, string.Empty);
        cg.GetField("_lastHoaDonSeq", BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, 0);
    }

    public Task<JsonNode?> Get(HttpClient c, string url, string? step = null) => Send(c, HttpMethod.Get, url, null, step);
    public Task<JsonNode?> Post(HttpClient c, string url, object? body, string? step = null) => Send(c, HttpMethod.Post, url, body, step);
    public Task<JsonNode?> Put(HttpClient c, string url, object? body, string? step = null) => Send(c, HttpMethod.Put, url, body, step);
    public Task<JsonNode?> Delete(HttpClient c, string url, string? step = null) => Send(c, HttpMethod.Delete, url, null, step);

    public async Task<JsonNode?> Send(HttpClient c, HttpMethod method, string url, object? body, string? step = null)
    {
        using var req = new HttpRequestMessage(method, url);
        if (body != null) req.Content = JsonContent.Create(body, body.GetType());
        using var res = await c.SendAsync(req);
        var text = await res.Content.ReadAsStringAsync();
        var mediaType = res.Content.Headers.ContentType?.MediaType;

        JsonNode? parsed = null;
        JsonNode? bodyNode;
        if ((int)res.StatusCode >= 500 && mediaType == "text/html")
        {
            // Trang lỗi Developer Exception chứa stack trace (đổi theo vị trí code) - không so nội dung
            bodyNode = JsonValue.Create("<html error page>");
        }
        else if (mediaType != null && mediaType.Contains("json"))
        {
            try { parsed = JsonNode.Parse(text); bodyNode = Normalizer.Json(parsed); }
            catch (JsonException) { bodyNode = JsonValue.Create(Normalizer.Text(text)); }
        }
        else if ((int)res.StatusCode >= 500 && text.Contains("\n   at "))
        {
            // Developer exception dạng text: giữ dòng đầu (loại + thông điệp exception), bỏ stack trace
            bodyNode = JsonValue.Create(Normalizer.Text(text.Split('\n')[0].TrimEnd('\r')));
        }
        else
        {
            bodyNode = JsonValue.Create(Normalizer.Text(text));
        }

        _steps.Add(new JsonObject
        {
            ["step"] = step ?? $"{method} {url}",
            ["request"] = $"{method} {Normalizer.Text(url)}",
            ["status"] = (int)res.StatusCode,
            ["contentType"] = mediaType,
            ["body"] = bodyNode
        });
        return parsed;
    }

    public async Task Verify()
    {
        await Task.Yield();
        var sql = SqlCapture.Stop();
        VerifySql(sql);
        var root = new JsonObject
        {
            ["scenario"] = _name,
            ["steps"] = _steps,
            ["dbChanges"] = DbState.Capture().DiffFrom(_truoc)
        };
        var actual = root.ToJsonString(Pretty).Replace("\r\n", "\n");

        var dir = Path.Combine(TestDatabase.RepoRoot, "RestaurantCRM.API.Tests", "Snapshots");
        Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, _name + ".json");
        var actualFile = Path.Combine(dir, _name + ".actual.json");

        if (Environment.GetEnvironmentVariable("SNAPSHOT_RECORD") == "1")
        {
            File.WriteAllText(file, actual, new UTF8Encoding(false));
            if (File.Exists(actualFile)) File.Delete(actualFile);
            return;
        }

        Assert.True(File.Exists(file), $"Chưa có snapshot {file}. Chạy với SNAPSHOT_RECORD=1 trên code cũ trước.");
        var expected = File.ReadAllText(file).Replace("\r\n", "\n");
        if (expected == actual)
        {
            if (File.Exists(actualFile)) File.Delete(actualFile);
            return;
        }

        File.WriteAllText(actualFile, actual, new UTF8Encoding(false));
        Fail(_name, expected, actual, actualFile);
    }

    /// <summary>
    /// So nguyên văn các câu SQL EF đã gửi trong luồng (theo đúng thứ tự). Ghi mới khi SNAPSHOT_RECORD=1 hoặc SQL_RECORD=1.
    /// </summary>
    private void VerifySql(List<string> sql)
    {
        var actual = string.Join("\n;;\n", sql) + "\n";
        var dir = Path.Combine(TestDatabase.RepoRoot, "RestaurantCRM.API.Tests", "Snapshots", "Sql");
        Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, _name + ".sql");
        var actualFile = Path.Combine(dir, _name + ".actual.sql");

        if (Environment.GetEnvironmentVariable("SNAPSHOT_RECORD") == "1" || Environment.GetEnvironmentVariable("SQL_RECORD") == "1")
        {
            File.WriteAllText(file, actual, new UTF8Encoding(false));
            if (File.Exists(actualFile)) File.Delete(actualFile);
            return;
        }

        Assert.True(File.Exists(file), $"Chưa có snapshot SQL {file}. Ghi trên code cũ bằng SQL_RECORD=1.");
        var expected = File.ReadAllText(file).Replace("\r\n", "\n");
        if (expected == actual)
        {
            if (File.Exists(actualFile)) File.Delete(actualFile);
            return;
        }
        File.WriteAllText(actualFile, actual, new UTF8Encoding(false));
        Fail(_name + " (SQL)", expected, actual, actualFile);
    }

    private static void Fail(string name, string expected, string actual, string actualFile)
    {
        var e = expected.Split('\n');
        var a = actual.Split('\n');
        int i = 0;
        while (i < e.Length && i < a.Length && e[i] == a[i]) i++;
        Assert.Fail($"Snapshot '{name}' lệch tại dòng {i + 1}:\n  expected: {(i < e.Length ? e[i] : "<EOF>")}\n  actual:   {(i < a.Length ? a[i] : "<EOF>")}\nXem {actualFile}");
    }
}
