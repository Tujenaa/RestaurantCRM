using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Đăng nhập hệ thống quản trị (AdminAuthController).</summary>
    public interface IAuthService
    {
        /// <summary>AdminAuthController.Login. <paramref name="taoToken"/>: controller tạo JWT kèm danh sách quyền (phụ thuộc JWT ở lớp API).</summary>
        Task<KetQua<DangNhapNhanVienKetQua>> DangNhapNhanVienAsync(AdminLoginRequest request, Func<NhanVien, IReadOnlyList<string>, string> taoToken);
    }

    public class AuthService : IAuthService
    {
        private readonly INhanVienRepository _nhanVien;
        private readonly IUnitOfWork _uow;

        public AuthService(INhanVienRepository nhanVien, IUnitOfWork uow)
        {
            _nhanVien = nhanVien;
            _uow = uow;
        }

        // POST: api/AdminAuth/Login - Đăng nhập cho hệ thống (Admin & Nhân viên)
        public async Task<KetQua<DangNhapNhanVienKetQua>> DangNhapNhanVienAsync(AdminLoginRequest request, Func<NhanVien, IReadOnlyList<string>, string> taoToken)
        {
            var nhanVien = await _nhanVien.LayDeDangNhapAsync(request);

            if (nhanVien != null && PasswordVerifier.Verify(request.MatKhau, nhanVien.MatKhau))
            {
                if (nhanVien.TrangThai != "Active")
                {
                    return KetQua.BadRequest("Tài khoản đã bị khóa hoặc ngừng hoạt động.");
                }

                // Tự động nâng cấp mật khẩu MD5 cũ sang BCrypt ngay khi đăng nhập thành công
                if (PasswordVerifier.NeedsRehash(nhanVien.MatKhau))
                {
                    nhanVien.MatKhau = PasswordVerifier.Hash(request.MatKhau);
                    await _uow.LuuAsync();
                }

                // Quyền chỉ lấy từ VAI_TRO_QUYEN; không có dòng nào thì không có quyền nào
                var perms = nhanVien.MaVaiTroNavigation?.VaiTroQuyen?.Select(q => q.MaQuyen).Distinct().ToList() ?? new List<string>();

                return KetQua.Ok(new DangNhapNhanVienKetQua
                {
                    Message = "Đăng nhập thành công",
                    // JWT thật: App gửi kèm mọi request (Authorization: Bearer), API lấy mã nhân viên + quyền từ token và đối chiếu CSDL
                    Token = taoToken(nhanVien, perms),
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
