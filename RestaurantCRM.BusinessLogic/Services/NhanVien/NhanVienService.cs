using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using System.Security.Cryptography;
using System.Text;
using RestaurantCRM.BusinessLogic.Abstractions;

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
        Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, UpdateNhanVienRequest request);

        /// <summary>AdminNhanVienController.ChangePassword</summary>
        Task<KetQua<ThongBaoKetQua>> DoiMatKhauAsync(string id, NhanVienChangePasswordRequest request);

        /// <summary>AdminNhanVienController.DeleteNhanVien</summary>
        Task<KetQua<ThongBaoKetQua>> KhoaAsync(string id);
    }

    public class NhanVienService : INhanVienService
    {
        private readonly IRestaurantService _service;

        public NhanVienService(IRestaurantService service)
        {
            _service = service;
        }

        // GET: api/AdminNhanVien - Lấy danh sách nhân viên có tìm kiếm & lọc
        public async Task<List<NhanVienDto>> DanhSachAsync(string? search, string? maVaiTro, string? trangThai)
        {
            var query = _service.Query<NhanVien>()
                .Include(n => n.MaVaiTroNavigation)
                    .ThenInclude(v => v!.VaiTroQuyen)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLowerInvariant();
                query = query.Where(n =>
                    (n.MaNhanVien != null && n.MaNhanVien.ToLower().Contains(s)) ||
                    (n.HoTen != null && n.HoTen.ToLower().Contains(s)) ||
                    (n.TenDangNhap != null && n.TenDangNhap.ToLower().Contains(s)));
            }

            if (!string.IsNullOrWhiteSpace(maVaiTro))
            {
                query = query.Where(n => n.MaVaiTro == maVaiTro);
            }

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                query = query.Where(n => n.TrangThai == trangThai);
            }

            var nhanViens = await query
                .OrderByDescending(n => n.MaNhanVien)
                .ToListAsync();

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
            var existsUsername = await _service.Query<NhanVien>().AnyAsync(n => n.TenDangNhap != null && n.TenDangNhap.ToLower() == username);
            if (existsUsername)
            {
                return KetQua.BadRequest($"Tên đăng nhập '{request.TenDangNhap}' đã tồn tại.");
            }

            // Mã NV luôn do hệ thống tự sinh: số lớn nhất trong các mã NVxx hiện có + 1
            var existingCodes = await _service.Query<NhanVien>()
                .Where(n => n.MaNhanVien.StartsWith("NV"))
                .Select(n => n.MaNhanVien)
                .ToListAsync();
            int next = existingCodes
                .Select(c => int.TryParse(c.Substring(2), out var num) ? num : 0)
                .DefaultIfEmpty(0)
                .Max() + 1;
            string maNV = $"NV{next:D2}";
            while (await _service.Query<NhanVien>().AnyAsync(n => n.MaNhanVien == maNV))
            {
                next++;
                maNV = $"NV{next:D2}";
            }

            // Băm mật khẩu dạng MD5 khớp hệ thống hiện tại
            var md5Pass = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(request.MatKhau.Trim()))).ToLowerInvariant();

            var entity = new NhanVien
            {
                MaNhanVien = maNV,
                TenDangNhap = username,
                MatKhau = md5Pass,
                HoTen = request.HoTen.Trim(),
                MaVaiTro = request.MaVaiTro,
                TrangThai = string.IsNullOrWhiteSpace(request.TrangThai) ? "Active" : request.TrangThai
            };

            _service.Add(entity);
            await _service.SaveChangesAsync();

            return KetQua.Ok(new NhanVienMoiKetQua { Message = "Tạo tài khoản nhân viên thành công", MaNhanVien = entity.MaNhanVien });
        }

        // PUT: api/AdminNhanVien/{id} - Cập nhật thông tin nhân viên
        public async Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, UpdateNhanVienRequest request)
        {
            var entity = await _service.Query<NhanVien>().FirstOrDefaultAsync(n => n.MaNhanVien == id);
            if (entity == null) return KetQua.NotFound("Không tìm thấy nhân viên.");

            entity.HoTen = request.HoTen.Trim();
            entity.MaVaiTro = request.MaVaiTro;
            if (!string.IsNullOrWhiteSpace(request.TrangThai))
            {
                entity.TrangThai = request.TrangThai;
            }

            _service.Update(entity);
            await _service.SaveChangesAsync();
            return KetQua.Ok(new ThongBaoKetQua { Message = "Cập nhật nhân viên thành công." });
        }

        // PUT: api/AdminNhanVien/{id}/doi-mat-khau - Đổi/Đặt lại mật khẩu
        public async Task<KetQua<ThongBaoKetQua>> DoiMatKhauAsync(string id, NhanVienChangePasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.MatKhauMoi))
            {
                return KetQua.BadRequest("Mật khẩu mới không được để trống.");
            }

            var entity = await _service.Query<NhanVien>().FirstOrDefaultAsync(n => n.MaNhanVien == id);
            if (entity == null) return KetQua.NotFound("Không tìm thấy nhân viên.");

            var md5Pass = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(request.MatKhauMoi.Trim()))).ToLowerInvariant();
            entity.MatKhau = md5Pass;

            _service.Update(entity);
            await _service.SaveChangesAsync();
            return KetQua.Ok(new ThongBaoKetQua { Message = "Đổi mật khẩu thành công." });
        }

        // DELETE: api/AdminNhanVien/{id} - Vô hiệu hóa / Tạm khóa tài khoản nhân viên (Bảo lưu dữ liệu lịch sử)
        public async Task<KetQua<ThongBaoKetQua>> KhoaAsync(string id)
        {
            var entity = await _service.Query<NhanVien>()
                .FirstOrDefaultAsync(n => n.MaNhanVien == id);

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
            _service.Update(entity);
            await _service.SaveChangesAsync();

            return KetQua.Ok(new ThongBaoKetQua { Message = "Đã tạm khóa tài khoản nhân viên thành công (chuyển sang trạng thái Inactive, vô hiệu hóa quyền đăng nhập)." });
        }
    }
}
