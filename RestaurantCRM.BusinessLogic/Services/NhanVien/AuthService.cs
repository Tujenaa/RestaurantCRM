using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Đăng nhập hệ thống quản trị (AdminAuthController).</summary>
    public interface IAuthService
    {
        /// <summary>AdminAuthController.Login. <paramref name="taoToken"/>: controller tạo JWT (phụ thuộc JWT ở lớp API).</summary>
        Task<KetQua<DangNhapNhanVienKetQua>> DangNhapNhanVienAsync(AdminLoginRequest request, Func<NhanVien, string> taoToken);
    }

    public class AuthService : IAuthService
    {
        private readonly IRestaurantService _service;

        public AuthService(IRestaurantService service)
        {
            _service = service;
        }

        // POST: api/AdminAuth/Login - Đăng nhập cho hệ thống (Admin & Nhân viên)
        public async Task<KetQua<DangNhapNhanVienKetQua>> DangNhapNhanVienAsync(AdminLoginRequest request, Func<NhanVien, string> taoToken)
        {
            var nhanVien = await _service.Query<NhanVien>()
                .Include(n => n.MaVaiTroNavigation)
                    .ThenInclude(v => v.VaiTroQuyen)
                .FirstOrDefaultAsync(n => n.TenDangNhap == request.TenDangNhap);

            if (nhanVien != null && PasswordVerifier.Verify(request.MatKhau, nhanVien.MatKhau))
            {
                if (nhanVien.TrangThai != "Active")
                {
                    return KetQua.BadRequest("Tài khoản đã bị khóa hoặc ngừng hoạt động.");
                }

                // Quyền chỉ lấy từ VAI_TRO_QUYEN; không có dòng nào thì không có quyền nào
                var perms = nhanVien.MaVaiTroNavigation?.VaiTroQuyen?.Select(q => q.MaQuyen).Distinct().ToList() ?? new List<string>();

                return KetQua.Ok(new DangNhapNhanVienKetQua
                {
                    Message = "Đăng nhập thành công",
                    // JWT thật: App gửi kèm mọi request (Authorization: Bearer), API lấy mã nhân viên từ token
                    Token = taoToken(nhanVien),
                    Role = nhanVien.MaVaiTroNavigation?.TenVaiTro ?? "UnknownRole",
                    RoleId = nhanVien.MaVaiTro,
                    UserInfo = new NhanVienDangNhapDto
                    {
                        Id = nhanVien.MaNhanVien,
                        HoTen = nhanVien.HoTen,
                        Username = nhanVien.TenDangNhap
                    },
                    Permissions = perms
                });
            }

            return KetQua.Unauthorized("Tên đăng nhập hoặc mật khẩu không đúng.");
        }
    }
}
