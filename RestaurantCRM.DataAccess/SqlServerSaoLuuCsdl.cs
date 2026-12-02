using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.DataAccess;

/// <summary>Sao lưu / phục hồi CSDL SQL Server bằng T-SQL BACKUP / RESTORE (chuyển từ BackupService).</summary>
public sealed class SqlServerSaoLuuCsdl : ISaoLuuCsdl
{
    private readonly IConfiguration _config;
    private readonly string _backupFolder;

    // Scoped: chạy 1 lần mỗi request, cùng thời điểm BackupService được tạo như trước.
    public SqlServerSaoLuuCsdl(IConfiguration config)
    {
        _config = config;
        // Dùng chung thư mục Database\Backups với script backup_daily.ps1
        string configuredPath = _config["BackupSettings:Folder"];
        if (!string.IsNullOrWhiteSpace(configuredPath))
        {
            _backupFolder = configuredPath;
        }
        else
        {
            // Tìm thư mục gốc chứa RestaurantCRM.sln
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !System.IO.File.Exists(Path.Combine(dir.FullName, "RestaurantCRM.sln")))
            {
                dir = dir.Parent;
            }

            if (dir != null)
            {
                _backupFolder = Path.Combine(dir.FullName, "Database", "Backups");
            }
            else
            {
                _backupFolder = Path.Combine(AppContext.BaseDirectory, "Backups");
            }
        }

        if (!Directory.Exists(_backupFolder))
        {
            Directory.CreateDirectory(_backupFolder);
        }
    }

    private string GetConnectionString()
    {
        return _config.GetConnectionString("DefaultConnection")
            ?? "Server=.\\SQLEXPRESS;Database=RestaurantCRM;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public string TenCsdl
    {
        get
        {
            var builder = new SqlConnectionStringBuilder(GetConnectionString());
            return string.IsNullOrEmpty(builder.InitialCatalog) ? "RestaurantCRM" : builder.InitialCatalog;
        }
    }

    public List<TepSaoLuuThongTin> DanhSach()
    {
        return Directory.GetFiles(_backupFolder, "*.bak")
            .Select(f => new FileInfo(f))
            .OrderByDescending(f => f.CreationTime)
            .Select(f => new TepSaoLuuThongTin(f.Name, f.FullName, f.Length, f.CreationTime, GetNoteForFile(f.FullName)))
            .ToList();
    }

    public async Task<TepSaoLuuThongTin> TaoAsync(string tenFile, string? ghiChu)
    {
        string dbName = TenCsdl;
        string filePath = Path.Combine(_backupFolder, tenFile);
        string backupName = $"{dbName}-Full Database Backup {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

        using var conn = new SqlConnection(GetConnectionString());
        await conn.OpenAsync();

        // Lệnh T-SQL sao lưu CSDL
        string sql = $@"BACKUP DATABASE [{dbName}]
                                TO DISK = @FilePath
                                WITH FORMAT, INIT, NAME = @BackupName, SKIP, NOREWIND, NOUNLOAD, STATS = 10;";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@FilePath", filePath);
        cmd.Parameters.AddWithValue("@BackupName", backupName);
        cmd.CommandTimeout = 300; // 5 phút

        await cmd.ExecuteNonQueryAsync();

        // Lưu ghi chú nếu có
        if (ghiChu != null)
        {
            var notePath = Path.ChangeExtension(filePath, ".txt");
            await System.IO.File.WriteAllTextAsync(notePath, ghiChu);
        }

        var info = new FileInfo(filePath);
        return new TepSaoLuuThongTin(info.Name, info.FullName, info.Length, info.CreationTime, ghiChu ?? string.Empty);
    }

    public bool TonTai(string tenFile) => System.IO.File.Exists(Path.Combine(_backupFolder, tenFile));

    public async Task PhucHoiAsync(string tenFile)
    {
        string filePath = Path.Combine(_backupFolder, tenFile);
        string dbName = TenCsdl;

        // Kết nối đến database 'master' để thực thi RESTORE
        var builder = new SqlConnectionStringBuilder(GetConnectionString())
        {
            InitialCatalog = "master"
        };

        try
        {
            using var conn = new SqlConnection(builder.ConnectionString);
            await conn.OpenAsync();

            // Chuyển DB sang SINGLE_USER để ngắt toàn bộ connection đang mở, sau đó RESTORE và trả về MULTI_USER
            string sql = $@"
                    ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    RESTORE DATABASE [{dbName}] FROM DISK = @FilePath WITH REPLACE;
                    ALTER DATABASE [{dbName}] SET MULTI_USER;
                ";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FilePath", filePath);
            cmd.CommandTimeout = 300;

            await cmd.ExecuteNonQueryAsync();
        }
        catch
        {
            // Cố gắng mở lại MULTI_USER nếu lỗi
            try
            {
                using var connRecovery = new SqlConnection(builder.ConnectionString);
                await connRecovery.OpenAsync();
                using var cmdRecovery = new SqlCommand($"ALTER DATABASE [{dbName}] SET MULTI_USER;", connRecovery);
                await cmdRecovery.ExecuteNonQueryAsync();
            }
            catch { }

            throw;
        }
    }

    public byte[] Doc(string tenFile) => System.IO.File.ReadAllBytes(Path.Combine(_backupFolder, tenFile));

    public void Xoa(string tenFile)
    {
        string filePath = Path.Combine(_backupFolder, tenFile);
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }

        string notePath = Path.ChangeExtension(filePath, ".txt");
        if (System.IO.File.Exists(notePath))
        {
            System.IO.File.Delete(notePath);
        }
    }

    private static string GetNoteForFile(string filePath)
    {
        try
        {
            var notePath = Path.ChangeExtension(filePath, ".txt");
            if (System.IO.File.Exists(notePath))
            {
                return System.IO.File.ReadAllText(notePath);
            }
        }
        catch { }
        return string.Empty;
    }
}
