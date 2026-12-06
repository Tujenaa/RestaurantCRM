using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Mvc;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [YeuCauQuyen(MaQuyen.AdminBackup)]
    public class AdminBackupController : ControllerBase
    {
        private readonly IBackupService _backupService;

        // Thư mục sao lưu được xác định (và tạo nếu chưa có) trong constructor của BackupService (Scoped),
        // tức vẫn chạy khi controller được tạo như trước.
        public AdminBackupController(IBackupService backupService)
        {
            _backupService = backupService;
        }

        // GET: api/AdminBackup - Lấy danh sách các bản sao lưu hiện có
        [HttpGet]
        public IActionResult GetBackups()
        {
            return this.ToActionResult(_backupService.DanhSach());
        }

        // POST: api/AdminBackup - Tạo bản sao lưu CSDL ngay lập tức
        [HttpPost]
        public async Task<IActionResult> CreateBackup([FromBody] CreateBackupRequest? request)
        {
            return this.ToActionResult(await _backupService.TaoAsync(request));
        }

        // POST: api/AdminBackup/restore - Phục hồi cơ sở dữ liệu từ file .bak
        [HttpPost("restore")]
        public async Task<IActionResult> RestoreBackup([FromBody] RestoreBackupRequest request)
        {
            return this.ToActionResult(await _backupService.PhucHoiAsync(request));
        }

        // GET: api/AdminBackup/download/{fileName} - Tải file backup về máy khách
        [HttpGet("download/{fileName}")]
        public IActionResult DownloadBackup(string fileName)
        {
            var kq = _backupService.TaiVe(fileName);
            if (kq.ThanhCong)
            {
                return File(kq.DuLieu!.Bytes, "application/octet-stream", kq.DuLieu.FileName);
            }
            return this.ToActionResult(kq);
        }

        // DELETE: api/AdminBackup/{fileName} - Xóa bản sao lưu cũ
        [HttpDelete("{fileName}")]
        public IActionResult DeleteBackup(string fileName)
        {
            return this.ToActionResult(_backupService.Xoa(fileName));
        }
    }
}
