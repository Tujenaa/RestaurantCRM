using RestaurantCRM.BusinessLogic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Helpers;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminAuthController : ControllerBase
    {
        private readonly RestaurantCRM.BusinessLogic.Services.IRestaurantService _service;

        public AdminAuthController(RestaurantCRM.BusinessLogic.Services.IRestaurantService service)
        {
            _service = service;
        }

        // POST: api/AdminAuth/Login - Đăng nhập cho hệ thống (Admin & Nhân viên)
        [HttpPost("Login")]
        public async Task<IActionResult> Login(AdminLoginRequest request)
        {
            var nhanVien = await _service.Query<NhanVien>()
                .Include(n => n.MaVaiTroNavigation)
                    .ThenInclude(v => v.VaiTroQuyen)
                .FirstOrDefaultAsync(n => n.TenDangNhap == request.TenDangNhap);

            if (nhanVien != null && PasswordVerifier.Verify(request.MatKhau, nhanVien.MatKhau))
            {
                if (nhanVien.TrangThai != "Active")
                {
                    return BadRequest("Tài khoản đã bị khóa hoặc ngừng hoạt động.");
                }

                // Quyền chỉ lấy từ VAI_TRO_QUYEN; không có dòng nào thì không có quyền nào
                var perms = nhanVien.MaVaiTroNavigation?.VaiTroQuyen?.Select(q => q.MaQuyen).Distinct().ToList() ?? new List<string>();

                return Ok(new
                {
                    message = "Đăng nhập thành công",
                    // JWT thật: App gửi kèm mọi request (Authorization: Bearer), API lấy mã nhân viên từ token
                    token = JwtHelper.TaoToken(nhanVien.MaNhanVien, nhanVien.HoTen, VaiTroToken.NhanVien, TimeSpan.FromHours(12)),
                    role = nhanVien.MaVaiTroNavigation?.TenVaiTro ?? "UnknownRole",
                    roleId = nhanVien.MaVaiTro,
                    userInfo = new
                    {
                        Id = nhanVien.MaNhanVien,
                        HoTen = nhanVien.HoTen,
                        Username = nhanVien.TenDangNhap
                    },
                    permissions = perms
                });
            }

            return Unauthorized("Tên đăng nhập hoặc mật khẩu không đúng.");
        }
    }
}
