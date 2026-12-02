using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Nghiệp vụ tài khoản nhân viên (AdminNhanVienController).</summary>
    public interface INhanVienService
    {
        /// <summary>AdminNhanVienController.GetNhanViens</summary>
        Task<List<NhanVienDto>> DanhSachAsync(string? search, string? maVaiTro, string? trangThai);

        /// <summary>AdminNhanVienController.CreateNhanVien</summary>
        Task<KetQua<NhanVienMoiKetQua>> ThemAsync(CreateNhanVienRequest request);

        /// <summary>AdminNhanVienController.UpdateNhanVien</summary>
        Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, UpdateNhanVienRequest request, string? maNguoiThucHien = null);

        /// <summary>AdminNhanVienController.ChangePassword</summary>
        Task<KetQua<ThongBaoKetQua>> DoiMatKhauAsync(string id, NhanVienChangePasswordRequest request, string? maNguoiThucHien = null);

        /// <summary>AdminNhanVienController.DeleteNhanVien</summary>
        Task<KetQua<ThongBaoKetQua>> KhoaAsync(string id);
    }

    public class NhanVienService : INhanVienService
    {
        private readonly INhanVienRepository _nhanVien;
        private readonly IUnitOfWork _uow;

        public NhanVienService(INhanVienRepository nhanVien, IUnitOfWork uow)
        {
            _nhanVien = nhanVien;
            _uow = uow;
        }

        // GET: api/AdminNhanVien - Lấy danh sách nhân viên có tìm kiếm & lọc
        public async Task<List<NhanVienDto>> DanhSachAsync(string? search, string? maVaiTro, string? trangThai)
        {
            var nhanViens = await _nhanVien.DanhSachAsync(search, maVaiTro, trangThai);

            var result = nhanViens.Select(n => new NhanVienDto
            {
                MaNhanVien = n.MaNhanVien,
                MaVaiTro = n.MaVaiTro,
                TenVaiTro = n.MaVaiTroNavigation?.TenVaiTro ?? n.MaVaiTro,
                TenDangNhap = n.TenDangNhap,
                HoTen = n.HoTen,
                TrangThai = n.TrangThai,
                // Quyền chỉ lấy từ VAI_TRO_QUYEN, giống lúc đăng nhập
                Permissions = n.MaVaiTroNavigation?.VaiTroQuyen?.Select(q => q.MaQuyen).Distinct().ToList() ?? new List<string>()
            }).ToList();

            return result;
        }

        // POST: api/AdminNhanVien - Thêm mới tài khoản nhân viên
        public async Task<KetQua<NhanVienMoiKetQua>> ThemAsync(CreateNhanVienRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.TenDangNhap) || string.IsNullOrWhiteSpace(request.MatKhau) || string.IsNullOrWhiteSpace(request.HoTen))
            {
                return KetQua.BadRequest("Họ tên, tên đăng nhập và mật khẩu là bắt buộc.");
            }

            var username = request.TenDangNhap.Trim().ToLowerInvariant();
            var existsUsername = await _nhanVien.TrungTenDangNhapAsync(username);
            if (existsUsername)
            {
                return KetQua.BadRequest($"Tên đăng nhập '{request.TenDangNhap}' đã tồn tại.");
            }

            // Mã NV luôn do hệ thống tự sinh: số lớn nhất trong các mã NVxx hiện có + 1
            var existingCodes = await _nhanVien.LayMaNhanVienAsync();
            int next = existingCodes
                .Select(c => int.TryParse(c.Substring(2), out var num) ? num : 0)
                .DefaultIfEmpty(0)
                .Max() + 1;
            string maNV = $"NV{next:D2}";
            while (await _nhanVien.TonTaiMaAsync(maNV))
            {
                next++;
                maNV = $"NV{next:D2}";
            }

            // Băm mật khẩu bằng BCrypt (không Trim — giữ nguyên mọi ký tự người dùng nhập)
            var entity = new NhanVien
            {
                MaNhanVien = maNV,
                TenDangNhap = username,
                MatKhau = PasswordVerifier.Hash(request.MatKhau),
                HoTen = request.HoTen.Trim(),
                MaVaiTro = request.MaVaiTro,
                TrangThai = string.IsNullOrWhiteSpace(request.TrangThai) ? "Active" : request.TrangThai
            };

            _nhanVien.Them(entity);
            await _uow.LuuAsync();

            return KetQua.Ok(new NhanVienMoiKetQua { Message = "Tạo tài khoản nhân viên thành công", MaNhanVien = entity.MaNhanVien });
        }

        // PUT: api/AdminNhanVien/{id} - Cập nhật thông tin nhân viên
        public async Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, UpdateNhanVienRequest request, string? maNguoiThucHien = null)
        {
            var entity = await _nhanVien.LayAsync(id);
            if (entity == null) return KetQua.NotFound("Không tìm thấy nhân viên.");

            bool laTaiKhoanAdmin = string.Equals(entity.TenDangNhap, "admin", StringComparison.OrdinalIgnoreCase);
            bool laChinhMinh = !string.IsNullOrWhiteSpace(maNguoiThucHien)
                && string.Equals(maNguoiThucHien, entity.MaNhanVien, StringComparison.OrdinalIgnoreCase);

            if (laTaiKhoanAdmin)
            {
                if (!laChinhMinh)
                {
                    return KetQua.Forbidden();
                }
                if (!string.Equals(request.MaVaiTro, entity.MaVaiTro, StringComparison.OrdinalIgnoreCase))
                {
                    return KetQua.BadRequest("Không thể thay đổi vai trò của tài khoản admin quản trị tối cao.");
                }
                if (!string.IsNullOrWhiteSpace(request.TrangThai)
                    && !string.Equals(request.TrangThai, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    return KetQua.BadRequest("Không thể vô hiệu hóa tài khoản admin quản trị tối cao.");
                }
            }

            entity.HoTen = request.HoTen.Trim();
            entity.MaVaiTro = request.MaVaiTro;
            if (!string.IsNullOrWhiteSpace(request.TrangThai))
            {
                entity.TrangThai = request.TrangThai;
            }

            _nhanVien.GhiDe(entity);
            await _uow.LuuAsync();
            return KetQua.Ok(new ThongBaoKetQua { Message = "Cập nhật nhân viên thành công." });
        }

        // PUT: api/AdminNhanVien/{id}/doi-mat-khau - Đổi/Đặt lại mật khẩu
        public async Task<KetQua<ThongBaoKetQua>> DoiMatKhauAsync(string id, NhanVienChangePasswordRequest request, string? maNguoiThucHien = null)
        {
            if (string.IsNullOrWhiteSpace(request.MatKhauMoi))
            {
                return KetQua.BadRequest("Mật khẩu mới không được để trống.");
            }

            var entity = await _nhanVien.LayAsync(id);
            if (entity == null) return KetQua.NotFound("Không tìm thấy nhân viên.");

            bool laTaiKhoanAdmin = string.Equals(entity.TenDangNhap, "admin", StringComparison.OrdinalIgnoreCase);
            bool laChinhMinh = !string.IsNullOrWhiteSpace(maNguoiThucHien)
                && string.Equals(maNguoiThucHien, entity.MaNhanVien, StringComparison.OrdinalIgnoreCase);

            // Tài khoản khác (kể cả có quyền ADMIN_ACCOUNT) không được đặt lại mật khẩu của admin tối cao
            if (laTaiKhoanAdmin && !laChinhMinh)
            {
                return KetQua.Forbidden();
            }

            // Tự đổi mật khẩu của chính mình (bao gồm admin) bắt buộc xác thực mật khẩu cũ
            if (laChinhMinh)
            {
                if (string.IsNullOrWhiteSpace(request.MatKhauCu))
                {
                    return KetQua.BadRequest("Vui lòng nhập mật khẩu cũ khi tự đổi mật khẩu của chính mình.");
                }
                if (!PasswordVerifier.Verify(request.MatKhauCu, entity.MatKhau))
                {
                    return KetQua.BadRequest("Mật khẩu cũ không chính xác.");
                }
            }

            entity.MatKhau = PasswordVerifier.Hash(request.MatKhauMoi);

            _nhanVien.GhiDe(entity);
            await _uow.LuuAsync();
            return KetQua.Ok(new ThongBaoKetQua { Message = "Đổi mật khẩu thành công." });
        }

        // DELETE: api/AdminNhanVien/{id} - Vô hiệu hóa / Tạm khóa tài khoản nhân viên (Bảo lưu dữ liệu lịch sử)
        public async Task<KetQua<ThongBaoKetQua>> KhoaAsync(string id)
        {
            var entity = await _nhanVien.LayAsync(id);

            if (entity == null) return KetQua.NotFound("Không tìm thấy nhân viên.");

            if (entity.TenDangNhap?.ToLower() == "admin")
            {
                return KetQua.BadRequest("Không thể khóa tài khoản admin quản trị tối cao của hệ thống.");
            }

            // Nếu tài khoản đã ở trạng thái Inactive (tạm khóa)
            if (string.Equals(entity.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase))
            {
                return KetQua.BadRequest("Tài khoản nhân viên này đã ở trạng thái tạm khóa (Inactive). Hệ thống bảo lưu toàn bộ dữ liệu lịch sử và không xóa khỏi cơ sở dữ liệu.");
            }

            // Thực hiện vô hiệu hóa: chuyển trạng thái sang Inactive, khóa quyền truy cập hệ thống
            entity.TrangThai = "Inactive";
            _nhanVien.GhiDe(entity);
            await _uow.LuuAsync();

            return KetQua.Ok(new ThongBaoKetQua { Message = "Đã tạm khóa tài khoản nhân viên thành công (chuyển sang trạng thái Inactive, vô hiệu hóa quyền đăng nhập)." });
        }
    }
}
