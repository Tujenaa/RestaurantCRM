using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace RestaurantCRM.API.Tests.Infrastructure;

/// <summary>
/// Tạo CSDL test RestaurantCRM_Test từ Database/RestaurantCRM.sql + SampleData.sql.
/// File .sql gốc KHÔNG bị sửa: nội dung được đọc vào bộ nhớ, đổi tên CSDL rồi ghi ra file tạm và chạy bằng sqlcmd.
/// </summary>
public static class TestDatabase
{
    public const string Server = @".\SQLEXPRESS";
    public const string DbName = "RestaurantCRM_Test";
    public static readonly string ConnectionString =
        $"Server={Server};Database={DbName};Trusted_Connection=True;TrustServerCertificate=True;";

    private static readonly object _lock = new();
    private static string? _schemaFile;
    private static string? _dataFile;

    public static string RepoRoot
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "RestaurantCRM.sln"))) dir = dir.Parent;
            return dir?.FullName ?? throw new InvalidOperationException("Không tìm thấy thư mục gốc chứa RestaurantCRM.sln");
        }
    }

    private static void ChuanBiScript()
    {
        if (_schemaFile != null) return;
        var dbDir = Path.Combine(RepoRoot, "Database");
        var schema = File.ReadAllText(Path.Combine(dbDir, "RestaurantCRM.sql"), Encoding.UTF8);
        var data = File.ReadAllText(Path.Combine(dbDir, "SampleData.sql"), Encoding.UTF8);

        schema = schema.Replace("DB_ID('RestaurantCRM')", $"DB_ID('{DbName}')");
        schema = Regex.Replace(schema, @"\b(DATABASE|USE)\s+RestaurantCRM\s*;", $"$1 {DbName};");
        data = Regex.Replace(data, @"\bUSE\s+RestaurantCRM\s*;", $"USE {DbName};");

        // Chốt chặn: không bao giờ được động tới CSDL thật
        var nguyHiem = new Regex(@"\b(DATABASE|USE)\s+RestaurantCRM\s*;|DB_ID\('RestaurantCRM'\)");
        if (nguyHiem.IsMatch(schema) || nguyHiem.IsMatch(data))
            throw new InvalidOperationException("Script vẫn còn tham chiếu CSDL RestaurantCRM thật - dừng để bảo vệ dữ liệu.");

        var tmp = Path.Combine(Path.GetTempPath(), "RestaurantCRM.API.Tests");
        Directory.CreateDirectory(tmp);
        _schemaFile = Path.Combine(tmp, "schema_test.sql");
        _dataFile = Path.Combine(tmp, "data_test.sql");
        File.WriteAllText(_schemaFile, schema, new UTF8Encoding(true));
        File.WriteAllText(_dataFile, data, new UTF8Encoding(true));
    }

    /// <summary>Xóa và tạo lại CSDL test + dữ liệu mẫu.</summary>
    public static void Recreate()
    {
        lock (_lock)
        {
            ChuanBiScript();
            SqlConnection.ClearAllPools();
            var psi = new ProcessStartInfo("sqlcmd",
                $"-S \"{Server}\" -E -b -f 65001 -i \"{_schemaFile}\" -i \"{_dataFile}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            using var p = Process.Start(psi)!;
            var stdout = p.StandardOutput.ReadToEndAsync();
            var stderr = p.StandardError.ReadToEndAsync();
            p.WaitForExit();
            if (p.ExitCode != 0)
                throw new InvalidOperationException($"Tạo CSDL test thất bại ({p.ExitCode}):\n{stdout.Result}\n{stderr.Result}");
            SqlConnection.ClearAllPools();
        }
    }
}
