using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;

namespace RestaurantCRM.API.Tests.Infrastructure;

/// <summary>
/// Chụp toàn bộ dữ liệu các bảng trong CSDL test (đã chuẩn hóa giá trị động) để so sánh trước/sau một luồng.
/// Kết quả là danh sách dòng thêm/xóa theo từng bảng (dòng bị sửa = 1 xóa + 1 thêm).
/// </summary>
public sealed class DbState
{
    private readonly Dictionary<string, List<string>> _rows;

    private DbState(Dictionary<string, List<string>> rows) => _rows = rows;

    public static DbState Capture()
    {
        var rows = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        using var cn = new SqlConnection(TestDatabase.ConnectionString);
        cn.Open();
        var tables = new List<string>();
        using (var cmd = new SqlCommand("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME", cn))
        using (var r = cmd.ExecuteReader())
            while (r.Read()) tables.Add(r.GetString(0));

        foreach (var t in tables)
        {
            var list = new List<string>();
            using var cmd = new SqlCommand($"SELECT * FROM [{t}]", cn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var parts = new List<string>();
                for (int i = 0; i < r.FieldCount; i++)
                    parts.Add($"{r.GetName(i)}={Normalizer.Value(r.GetValue(i)) ?? "NULL"}");
                list.Add(string.Join("|", parts));
            }
            list.Sort(StringComparer.Ordinal);
            rows[t] = list;
        }
        return new DbState(rows);
    }

    public JsonObject DiffFrom(DbState truoc)
    {
        var kq = new JsonObject();
        foreach (var t in _rows.Keys.Union(truoc._rows.Keys).OrderBy(x => x, StringComparer.Ordinal))
        {
            var sau = _rows.GetValueOrDefault(t) ?? new List<string>();
            var cu = truoc._rows.GetValueOrDefault(t) ?? new List<string>();
            var them = MultisetMinus(sau, cu);
            var xoa = MultisetMinus(cu, sau);
            if (them.Count == 0 && xoa.Count == 0) continue;
            kq[t] = new JsonObject
            {
                ["added"] = new JsonArray(them.Select(x => (JsonNode?)JsonValue.Create(x)).ToArray()),
                ["removed"] = new JsonArray(xoa.Select(x => (JsonNode?)JsonValue.Create(x)).ToArray())
            };
        }
        return kq;
    }

    private static List<string> MultisetMinus(List<string> a, List<string> b)
    {
        var dem = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var x in b) dem[x] = dem.GetValueOrDefault(x) + 1;
        var kq = new List<string>();
        foreach (var x in a)
        {
            if (dem.TryGetValue(x, out var n) && n > 0) dem[x] = n - 1;
            else kq.Add(x);
        }
        kq.Sort(StringComparer.Ordinal);
        return kq;
    }
}
