using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> Login(AdminLoginRequest request)
        {
            // JWT thật: App gửi kèm mọi request (Authorization: Bearer), API lấy mã nhân viên từ token
            return this.ToActionResult(await _authService.DangNhapNhanVienAsync(request,
                nhanVien => JwtHelper.TaoToken(nhanVien.MaNhanVien, nhanVien.HoTen, VaiTroToken.NhanVien, TimeSpan.FromHours(12))));
        }
    }
}
