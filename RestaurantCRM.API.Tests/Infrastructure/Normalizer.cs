using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace RestaurantCRM.API.Tests.Infrastructure;

/// <summary>
/// Thay các giá trị sinh ngẫu nhiên / theo thời gian bằng ký hiệu cố định để so sánh snapshot giữa các lần chạy.
/// Chỉ chuẩn hóa giá trị động; dữ liệu mẫu cố định (ngày trong SampleData, mã KH001, MA005...) giữ nguyên.
/// </summary>
public static class Normalizer
{
    /// <summary>Thời điểm bắt đầu chạy test: mọi DateTime từ đây trở đi coi là DateTime.Now.</summary>
    public static readonly DateTime BatDau = DateTime.Now.AddMinutes(-2);

    private static readonly (Regex Re, string Thay)[] Rules =
    {
        // Mã sinh từ Guid: CT/LS/TL/DG/KM(6)/VCH(7)/PTL/CTL(7)/TT(16)
        (new Regex(@"\b(CT|LS|TL|DG)[0-9A-F]{8}\b"), "$1<guid>"),
        (new Regex(@"\bTT[0-9A-F]{16}\b"), "TT<guid>"),
        (new Regex(@"\b(VCH|PTL|CTL)[0-9A-F]{7}\b"), "$1<guid>"),
        (new Regex(@"\bKM[0-9A-F]{6}\b"), "KM<guid>"),
        // Mã sổ kho / chứng từ theo thời gian: LSK + yyMMddHHmmssfff + 2 số, <tiền tố> + yyMMddHHmmssfff
        (new Regex(@"\bLSK\d{17}\b"), "LSK<time>"),
        (new Regex(@"\b([A-Z]{2,3})\d{15}\b"), "$1<time>"),
        // Mã theo ngày: HDyyMMdd-NNN, PNyyMMdd-NNN (giữ số thứ tự)
        (new Regex(@"\b(HD|PN)\d{6}-"), "$1<date>-"),
        // JWT (chứa thời điểm phát hành) và hash BCrypt (salt ngẫu nhiên)
        (new Regex(@"^eyJ[\w-]+\.[\w-]+\.[\w-]+$"), "<jwt>"),
        (new Regex(@"\$2[aby]\$\d{2}\$[./A-Za-z0-9]{53}"), "<bcrypt>"),
    };

    private static readonly System.Text.Json.JsonSerializerOptions Relaxed = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>Thuộc tính luôn ngẫu nhiên theo request (ProblemDetails.traceId).</summary>
    private static readonly HashSet<string> KhoaNgauNhien = new(StringComparer.OrdinalIgnoreCase) { "traceId" };

    private static readonly Regex IsoDate = new(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?(Z|[+-]\d{2}:\d{2})?$");

    public static string Text(string s)
    {
        foreach (var (re, thay) in Rules) s = re.Replace(s, thay);
        return s;
    }

    public static string? Value(object? v)
    {
        switch (v)
        {
            case null:
            case DBNull:
                return null;
            case DateTime dt:
                return dt >= BatDau ? "<now>" : dt.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture);
            case byte[] b:
                return Convert.ToBase64String(b);
            case IFormattable f:
                return f.ToString(null, CultureInfo.InvariantCulture);
            default:
                return Text(v.ToString() ?? "");
        }
    }

    public static JsonNode? Json(JsonNode? node) => Json(node, false);

    private static JsonNode? Json(JsonNode? node, bool chaNgauNhien)
    {
        switch (node)
        {
            case JsonObject o:
                // Đối tượng có mã ngẫu nhiên (vd. đánh giá DG<guid>): các dòng con của nó cũng có khóa ngẫu nhiên
                var coMaNgauNhien = o.Any(kv => kv.Value is JsonValue v0 && v0.TryGetValue<string>(out var s0)
                                                && Text(s0).Contains("<guid>"));
                var no = new JsonObject();
                foreach (var kv in o) no[kv.Key] = KhoaNgauNhien.Contains(kv.Key) ? JsonValue.Create("<random>") : Json(kv.Value, coMaNgauNhien);
                return no;
            case JsonArray a:
                var items = a.Select(x => Json(x, false)).ToList();
                // Mảng có phần tử mang mã ngẫu nhiên (Guid/thời gian) thường được sắp theo chính mã đó
                // (khóa chính ngẫu nhiên) nên thứ tự không ổn định giữa các lần chạy: sắp lại theo nội dung.
                var texts = items.Select(x => x?.ToJsonString(Relaxed) ?? "null").ToList();
                if (chaNgauNhien || texts.Any(t => t.Contains("<guid>") || t.Contains("<time>")))
                    items = items.Zip(texts).OrderBy(p => p.Second, StringComparer.Ordinal).Select(p => p.First).ToList();
                var na = new JsonArray();
                foreach (var x in items) na.Add(x);
                return na;
            case JsonValue v when v.TryGetValue<string>(out var s):
                if (IsoDate.IsMatch(s) && DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) && dt >= BatDau)
                    return JsonValue.Create("<now>");
                return JsonValue.Create(Text(s));
            default:
                return node?.DeepClone();
        }
    }
}
