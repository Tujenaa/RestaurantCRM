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

            // Chuyển DB sang OFFLINE (không phải SINGLE_USER): OFFLINE ngắt mọi connection và không ai chiếm lại được,
            // còn SINGLE_USER để hở 1 chỗ cho API/connection pool chen vào -> RESTORE lỗi và DB kẹt ở SINGLE_USER.
            // RESTORE ... WITH REPLACE chạy được trên DB đang OFFLINE và đưa DB về ONLINE.
            // Sau RESTORE đặt lại MULTI_USER phòng khi bản sao lưu được tạo lúc DB đang SINGLE_USER.
            string sql = $@"
                    ALTER DATABASE [{dbName}] SET OFFLINE WITH ROLLBACK IMMEDIATE;
                    RESTORE DATABASE [{dbName}] FROM DISK = @FilePath WITH REPLACE;
                    ALTER DATABASE [{dbName}] SET MULTI_USER WITH ROLLBACK IMMEDIATE;
                ";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FilePath", filePath);
            cmd.CommandTimeout = 300;

            await cmd.ExecuteNonQueryAsync();
        }
        catch
        {
            // Lỗi: đưa DB trở lại ONLINE + MULTI_USER (ngắt phiên đang chiếm DB nếu còn kẹt SINGLE_USER)
            try
            {
                using var connRecovery = new SqlConnection(builder.ConnectionString);
                await connRecovery.OpenAsync();
                string sqlRecovery = $@"
                    IF DATABASEPROPERTYEX(N'{dbName}', 'Status') = 'OFFLINE'
                        ALTER DATABASE [{dbName}] SET ONLINE;
                    IF DATABASEPROPERTYEX(N'{dbName}', 'UserAccess') <> 'MULTI_USER'
                    BEGIN
                        DECLARE @kill NVARCHAR(MAX) = N'';
                        SELECT @kill += N'KILL ' + CAST(session_id AS NVARCHAR(10)) + N';'
                        FROM sys.dm_exec_sessions
                        WHERE database_id = DB_ID(N'{dbName}') AND session_id <> @@SPID;
                        IF @kill <> N'' EXEC (@kill);
                        ALTER DATABASE [{dbName}] SET MULTI_USER WITH ROLLBACK IMMEDIATE;
                    END";
                using var cmdRecovery = new SqlCommand(sqlRecovery, connRecovery);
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
