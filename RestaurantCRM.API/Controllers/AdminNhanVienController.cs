using RestaurantCRM.Shared;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [YeuCauQuyen(MaQuyen.AdminAccount)]
    public class AdminNhanVienController : ControllerBase
    {
        private readonly INhanVienService _nhanVienService;

        public AdminNhanVienController(INhanVienService nhanVienService)
        {
            _nhanVienService = nhanVienService;
        }

        // GET: api/AdminNhanVien - Lấy danh sách nhân viên có tìm kiếm & lọc
        [HttpGet]
        public async Task<IActionResult> GetNhanViens([FromQuery] string? search, [FromQuery] string? maVaiTro, [FromQuery] string? trangThai)
        {
            return Ok(await _nhanVienService.DanhSachAsync(search, maVaiTro, trangThai));
        }

        // POST: api/AdminNhanVien - Thêm mới tài khoản nhân viên
        [HttpPost]
        public async Task<IActionResult> CreateNhanVien([FromBody] CreateNhanVienRequest request)
        {
            return this.ToActionResult(await _nhanVienService.ThemAsync(request));
        }

        // PUT: api/AdminNhanVien/{id} - Cập nhật thông tin nhân viên
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNhanVien(string id, [FromBody] UpdateNhanVienRequest request)
        {
            return this.ToActionResult(await _nhanVienService.CapNhatAsync(id, request, User.MaNguoiDung()));
        }

        // PUT: api/AdminNhanVien/{id}/doi-mat-khau - Đổi/Đặt lại mật khẩu
        [HttpPut("{id}/doi-mat-khau")]
        [EnableRateLimiting(GioiHanTanSuat.DoiMatKhau)]
        public async Task<IActionResult> ChangePassword(string id, [FromBody] NhanVienChangePasswordRequest request)
        {
            return this.ToActionResult(await _nhanVienService.DoiMatKhauAsync(id, request, User.MaNguoiDung()));
        }

        // DELETE: api/AdminNhanVien/{id} - Vô hiệu hóa / Tạm khóa tài khoản nhân viên (Bảo lưu dữ liệu lịch sử)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNhanVien(string id)
        {
            return this.ToActionResult(await _nhanVienService.KhoaAsync(id));
        }
    }
}
