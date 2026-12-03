using RestaurantCRM.BusinessLogic.Abstractions;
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

    /// <summary>
    /// Nghiệp vụ sao lưu: kiểm tra tên file, đặt tên file theo thời gian, định dạng kích thước, thông báo kết quả.
    /// Thao tác CSDL và file thực hiện qua <see cref="ISaoLuuCsdl"/> (DataAccess).
    /// </summary>
    public class BackupService : IBackupService
    {
        private readonly ISaoLuuCsdl _saoLuu;

        public BackupService(ISaoLuuCsdl saoLuu)
        {
            _saoLuu = saoLuu;
        }

        // GET: api/AdminBackup - Lấy danh sách các bản sao lưu hiện có
        public KetQua<List<BackupItemDto>> DanhSach()
        {
            try
            {
                var files = _saoLuu.DanhSach()
                    .Select(f => new BackupItemDto
                    {
                        FileName = f.TenFile,
                        FilePath = f.DuongDan,
                        FileSizeBytes = f.KichThuoc,
                        FileSizeFormatted = FormatBytes(f.KichThuoc),
                        CreatedAt = f.NgayTao,
                        Note = f.GhiChu,
                        BackupType = f.TenFile.Contains("_Auto_", StringComparison.OrdinalIgnoreCase) ? "Tự động" : "Thủ công"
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
            string dbName = _saoLuu.TenCsdl;
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = $"{dbName}_Backup_{timestamp}.bak";

            try
            {
                // Lưu ghi chú nếu có
                string? ghiChu = !string.IsNullOrWhiteSpace(request?.Note) ? request.Note.Trim() : null;
                var info = await _saoLuu.TaoAsync(fileName, ghiChu);

                return KetQua.Ok(new TaoSaoLuuKetQua
                {
                    Message = "Tạo bản sao lưu cơ sở dữ liệu thành công!",
                    FileName = fileName,
                    FileSize = FormatBytes(info.KichThuoc),
                    CreatedAt = info.NgayTao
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

            if (!_saoLuu.TonTai(request.FileName))
            {
                return KetQua.NotFound("Không tìm thấy file sao lưu trên máy chủ.");
            }

            string dbName = _saoLuu.TenCsdl;

            // RESTORE ... WITH REPLACE ghi đè toàn bộ dữ liệu hiện tại: luôn sao lưu bản hiện tại trước
            // để còn đường quay lại nếu chọn nhầm file. Tên có "_Auto_" nên được hiển thị là "Tự động"
            // và được backup_daily.ps1 dọn theo hạn lưu giữ như các bản tự động khác.
            string banAnToan = $"{dbName}_Auto_TruocPhucHoi_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            try
            {
                await _saoLuu.TaoAsync(banAnToan, $"Tự động trước khi phục hồi từ '{request.FileName}'");
            }
            catch (Exception ex)
            {
                return KetQua.LoiHeThong("Không tạo được bản sao lưu an toàn trước khi phục hồi, đã hủy phục hồi: " + ex.Message);
            }

            try
            {
                await _saoLuu.PhucHoiAsync(request.FileName);

                return KetQua.Ok(new ThongBaoKetQua
                {
                    Message = $"Đã phục hồi cơ sở dữ liệu [{dbName}] thành công từ bản sao lưu '{request.FileName}'! " +
                              $"Dữ liệu trước khi phục hồi đã được lưu tại '{banAnToan}'."
                });
            }
            catch (Exception ex)
            {
                return KetQua.LoiHeThong($"Lỗi khi phục hồi cơ sở dữ liệu: {ex.Message} " +
                                         $"(Bản sao lưu dữ liệu trước khi phục hồi: '{banAnToan}'.)");
            }
        }

        // GET: api/AdminBackup/download/{fileName} - Tải file backup về máy khách
        public KetQua<TepSaoLuu> TaiVe(string fileName)
        {
            if (!IsSafeBackupName(fileName))
            {
                return KetQua.BadRequest(InvalidNameMessage);
            }

            if (!_saoLuu.TonTai(fileName))
            {
                return KetQua.NotFound("Không tìm thấy file sao lưu.");
            }

            var bytes = _saoLuu.Doc(fileName);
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
                _saoLuu.Xoa(fileName);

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

        private static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return bytes + " B";
            if (bytes < 1024 * 1024) return (bytes / 1024.0).ToString("F1") + " KB";
            if (bytes < 1024 * 1024 * 1024) return (bytes / (1024.0 * 1024)).ToString("F1") + " MB";
            return (bytes / (1024.0 * 1024 * 1024)).ToString("F2") + " GB";
        }
    }
}
