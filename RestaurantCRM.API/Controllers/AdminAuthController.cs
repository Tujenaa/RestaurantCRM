using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminAuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AdminAuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/AdminAuth/Login - Đăng nhập cho hệ thống (Admin & Nhân viên)
        [HttpPost("Login")]
        [EnableRateLimiting(GioiHanTanSuat.DangNhap)]
        public async Task<IActionResult> Login(AdminLoginRequest request)
        {
            // JWT thật: App gửi kèm mọi request (Authorization: Bearer), nhúng mã nhân viên + danh sách quyền
            return this.ToActionResult(await _authService.DangNhapNhanVienAsync(request,
                (nhanVien, perms) => JwtHelper.TaoToken(nhanVien.MaNhanVien, nhanVien.HoTen, VaiTroToken.NhanVien, TimeSpan.FromHours(12), perms)));
        }
    }
}
