using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Sao lưu / phục hồi CSDL (AdminBackupController).</summary>
    public interface IBackupService
    {
        /// <summary>AdminBackupController.GetBackups</summary>
        KetQua<List<BackupItemDto>> DanhSach();

        /// <summary>AdminBackupController.CreateBackup</summary>
        Task<KetQua<TaoSaoLuuKetQua>> TaoAsync(CreateBackupRequest? request);

        /// <summary>AdminBackupController.RestoreBackup</summary>
        Task<KetQua<ThongBaoKetQua>> PhucHoiAsync(RestoreBackupRequest request);

        /// <summary>AdminBackupController.DownloadBackup (controller trả File(bytes, "application/octet-stream", fileName))</summary>
        KetQua<TepSaoLuu> TaiVe(string fileName);

        /// <summary>AdminBackupController.DeleteBackup</summary>
        KetQua<ThongBaoKetQua> Xoa(string fileName);
    }

    public class BackupService : IBackupService
    {
        private readonly IConfiguration _config;
        private readonly string _backupFolder;

        // Chuyển nguyên văn từ constructor AdminBackupController: service là Scoped nên vẫn chạy 1 lần mỗi request,
        // đúng thời điểm controller được tạo như trước.
        public BackupService(IConfiguration config)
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

        private string GetDatabaseName()
        {
            var builder = new SqlConnectionStringBuilder(GetConnectionString());
            return string.IsNullOrEmpty(builder.InitialCatalog) ? "RestaurantCRM" : builder.InitialCatalog;
        }

        // GET: api/AdminBackup - Lấy danh sách các bản sao lưu hiện có
        public KetQua<List<BackupItemDto>> DanhSach()
        {
            try
            {
                var files = Directory.GetFiles(_backupFolder, "*.bak")
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.CreationTime)
                    .Select(f => new BackupItemDto
                    {
                        FileName = f.Name,
                        FilePath = f.FullName,
                        FileSizeBytes = f.Length,
                        FileSizeFormatted = FormatBytes(f.Length),
                        CreatedAt = f.CreationTime,
                        Note = GetNoteForFile(f.FullName),
                        BackupType = f.Name.Contains("_Auto_", StringComparison.OrdinalIgnoreCase) ? "Tự động" : "Thủ công"
                    })
                    .ToList();

                return KetQua.Ok(files);
            }
            catch (Exception ex)
            {
                return KetQua.BadRequest("Lỗi khi đọc danh sách bản sao lưu: " + ex.Message);
            }
        }

        // POST: api/AdminBackup - Tạo bản sao lưu CSDL ngay lập tức
        public async Task<KetQua<TaoSaoLuuKetQua>> TaoAsync(CreateBackupRequest? request)
        {
            string dbName = GetDatabaseName();
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = $"{dbName}_Backup_{timestamp}.bak";
            string filePath = Path.Combine(_backupFolder, fileName);
            string backupName = $"{dbName}-Full Database Backup {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

            try
            {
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
                if (!string.IsNullOrWhiteSpace(request?.Note))
                {
                    var notePath = Path.ChangeExtension(filePath, ".txt");
                    await System.IO.File.WriteAllTextAsync(notePath, request.Note.Trim());
                }

                var info = new FileInfo(filePath);
                return KetQua.Ok(new TaoSaoLuuKetQua
                {
                    Message = "Tạo bản sao lưu cơ sở dữ liệu thành công!",
                    FileName = fileName,
                    FileSize = FormatBytes(info.Length),
                    CreatedAt = info.CreationTime
                });
            }
            catch (Exception ex)
            {
                return KetQua.LoiHeThong("Lỗi trong quá trình tạo bản sao lưu: " + ex.Message);
            }
        }

        // POST: api/AdminBackup/restore - Phục hồi cơ sở dữ liệu từ file .bak
        public async Task<KetQua<ThongBaoKetQua>> PhucHoiAsync(RestoreBackupRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.FileName))
            {
                return KetQua.BadRequest("Tên file sao lưu không được để trống.");
            }
            if (!IsSafeBackupName(request.FileName))
            {
                return KetQua.BadRequest(InvalidNameMessage);
            }

            string filePath = Path.Combine(_backupFolder, request.FileName);
            if (!System.IO.File.Exists(filePath))
            {
                return KetQua.NotFound("Không tìm thấy file sao lưu trên máy chủ.");
            }

            string dbName = GetDatabaseName();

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

                return KetQua.Ok(new ThongBaoKetQua { Message = $"Đã phục hồi cơ sở dữ liệu [{dbName}] thành công từ bản sao lưu '{request.FileName}'!" });
            }
            catch (Exception ex)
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

                return KetQua.LoiHeThong("Lỗi khi phục hồi cơ sở dữ liệu: " + ex.Message);
            }
        }

        // GET: api/AdminBackup/download/{fileName} - Tải file backup về máy khách
        public KetQua<TepSaoLuu> TaiVe(string fileName)
        {
            if (!IsSafeBackupName(fileName))
            {
                return KetQua.BadRequest(InvalidNameMessage);
            }

            string filePath = Path.Combine(_backupFolder, fileName);
            if (!System.IO.File.Exists(filePath))
            {
                return KetQua.NotFound("Không tìm thấy file sao lưu.");
            }

            var bytes = System.IO.File.ReadAllBytes(filePath);
            return KetQua.Ok(new TepSaoLuu { Bytes = bytes, FileName = fileName });
        }

        // DELETE: api/AdminBackup/{fileName} - Xóa bản sao lưu cũ
        public KetQua<ThongBaoKetQua> Xoa(string fileName)
        {
            if (!IsSafeBackupName(fileName))
            {
                return KetQua.BadRequest(InvalidNameMessage);
            }

            try
            {
                string filePath = Path.Combine(_backupFolder, fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                string notePath = Path.ChangeExtension(filePath, ".txt");
                if (System.IO.File.Exists(notePath))
                {
                    System.IO.File.Delete(notePath);
                }

                return KetQua.Ok(new ThongBaoKetQua { Message = "Đã xóa bản sao lưu thành công." });
            }
            catch (Exception ex)
            {
                return KetQua.BadRequest("Không thể xóa file sao lưu: " + ex.Message);
            }
        }

        private const string InvalidNameMessage = "Tên file sao lưu không hợp lệ.";

        // Chỉ chấp nhận tên file thuần (không thư mục, không "..") và đuôi .bak
        private static bool IsSafeBackupName(string? fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName)
                && Path.GetFileName(fileName) == fileName
                && string.Equals(Path.GetExtension(fileName), ".bak", StringComparison.OrdinalIgnoreCase);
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

        private static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return bytes + " B";
            if (bytes < 1024 * 1024) return (bytes / 1024.0).ToString("F1") + " KB";
            if (bytes < 1024 * 1024 * 1024) return (bytes / (1024.0 * 1024)).ToString("F1") + " MB";
            return (bytes / (1024.0 * 1024 * 1024)).ToString("F2") + " GB";
        }
    }
}
