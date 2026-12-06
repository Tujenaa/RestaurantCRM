using RestaurantCRM.Shared;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Nghiệp vụ vai trò &amp; phân quyền (AdminVaiTroController).</summary>
    public interface IVaiTroService
    {
        /// <summary>AdminVaiTroController.GetAvailablePermissions</summary>
        Task<List<PermissionDefinitionDto>> DanhMucQuyenAsync();

        /// <summary>AdminVaiTroController.GetVaiTros</summary>
        Task<List<VaiTroDto>> DanhSachAsync();

        /// <summary>AdminVaiTroController.CreateVaiTro</summary>
        Task<KetQua<VaiTroMoiKetQua>> ThemAsync(SaveVaiTroRequest request);

        /// <summary>AdminVaiTroController.UpdateVaiTro</summary>
        Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, SaveVaiTroRequest request);

        /// <summary>AdminVaiTroController.DeleteVaiTro</summary>
        Task<KetQua<ThongBaoKetQua>> XoaAsync(string id);
    }

    public class VaiTroService : IVaiTroService
    {
        private readonly IVaiTroRepository _vaiTro;
        private readonly IUnitOfWork _uow;

        public VaiTroService(IVaiTroRepository vaiTro, IUnitOfWork uow)
        {
            _vaiTro = vaiTro;
            _uow = uow;
        }

        // GET: api/AdminVaiTro/Permissions - Danh mục tất cả quyền có thể cấp
        public async Task<List<PermissionDefinitionDto>> DanhMucQuyenAsync()
        {
            // Danh mục quyền chỉ lấy từ bảng QUYEN
            var dbPermissions = await _vaiTro.DanhMucQuyenAsync();

            return dbPermissions.Select(p => new PermissionDefinitionDto
            {
                Code = p.MaQuyen,
                Name = p.TenQuyen,
                Group = p.NhomQuyen,
                Description = p.MoTa ?? ""
            }).ToList();
        }

        // GET: api/AdminVaiTro - Danh sách vai trò kèm số lượng nhân viên và permissions
        public async Task<List<VaiTroDto>> DanhSachAsync()
        {
            var vaiTros = await _vaiTro.DanhSachAsync();

            var result = vaiTros.Select(v => new VaiTroDto
            {
                MaVaiTro = v.MaVaiTro,
                TenVaiTro = v.TenVaiTro,
                MoTa = v.MoTa,
                SoLuongNhanVien = v.NhanVien.Count,
                // Quyền chỉ lấy từ VAI_TRO_QUYEN; không có dòng nào thì không có quyền nào
                Permissions = v.VaiTroQuyen?.Select(q => q.MaQuyen).Distinct().ToList() ?? new List<string>()
            }).ToList();

            return result;
        }

        // POST: api/AdminVaiTro - Tạo vai trò mới
        public async Task<KetQua<VaiTroMoiKetQua>> ThemAsync(SaveVaiTroRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.MaVaiTro) || string.IsNullOrWhiteSpace(request.TenVaiTro))
            {
                return KetQua.BadRequest("Mã vai trò và tên vai trò không được để trống.");
            }

            var ma = request.MaVaiTro.Trim().ToUpperInvariant();
            var exists = await _vaiTro.TonTaiMaAsync(ma);
            if (exists)
            {
                return KetQua.BadRequest($"Mã vai trò '{ma}' đã tồn tại trong hệ thống.");
            }

            var entity = new VaiTro
            {
                MaVaiTro = ma,
                TenVaiTro = request.TenVaiTro.Trim(),
                MoTa = string.IsNullOrWhiteSpace(request.MoTa) ? null : request.MoTa.Trim()
            };

            _vaiTro.Them(entity);

            // Thêm các quyền vào bảng VAI_TRO_QUYEN
            if (request.Permissions != null && request.Permissions.Count > 0)
            {
                foreach (var p in request.Permissions.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct())
                {
                    _vaiTro.ThemQuyen(new VaiTroQuyen
                    {
                        MaVaiTro = ma,
                        MaQuyen = p.Trim().ToUpperInvariant(),
                        NgayTao = DateTime.Now
                    });
                }
            }

            await _uow.LuuAsync();
            return KetQua.Ok(new VaiTroMoiKetQua { Message = "Tạo vai trò thành công", MaVaiTro = entity.MaVaiTro });
        }

        // PUT: api/AdminVaiTro/{id} - Cập nhật vai trò & danh sách quyền
        public async Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, SaveVaiTroRequest request)
        {
            var entity = await _vaiTro.LayKemQuyenAsync(id);

            if (entity == null) return KetQua.NotFound("Không tìm thấy vai trò cần cập nhật.");

            entity.TenVaiTro = request.TenVaiTro.Trim();
            // Cột mô tả giữ đúng nghĩa: chỉ đổi khi client gửi mô tả mới
            if (request.MoTa != null)
            {
                entity.MoTa = string.IsNullOrWhiteSpace(request.MoTa) ? null : request.MoTa.Trim();
            }

            // Đồng bộ quan hệ trong bảng VAI_TRO_QUYEN
            var existingPerms = entity.VaiTroQuyen.ToList();
            var newPermCodes = new HashSet<string>(
                (request.Permissions ?? new List<string>())
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Select(p => p.Trim().ToUpperInvariant()),
                StringComparer.OrdinalIgnoreCase
            );

            // Bảo vệ vai trò quản trị mặc định (VT01 / admin) không bị gỡ mất 3 quyền hệ thống cốt lõi
            bool laVaiTroAdmin = string.Equals(entity.MaVaiTro, "VT01", StringComparison.OrdinalIgnoreCase)
                || string.Equals(entity.TenVaiTro, "admin", StringComparison.OrdinalIgnoreCase);
            if (laVaiTroAdmin)
            {
                var quyenCotLoi = new[] { MaQuyen.AdminAccount, MaQuyen.AdminRole, MaQuyen.AdminBackup };
                if (quyenCotLoi.Any(q => !newPermCodes.Contains(q)))
                {
                    return KetQua.BadRequest("Không thể gỡ quyền quản trị cốt lõi (ADMIN_ACCOUNT, ADMIN_ROLE, ADMIN_BACKUP) khỏi vai trò Quản trị viên mặc định.");
                }
            }

            // 1. Xóa những quyền bị bỏ chọn
            foreach (var ep in existingPerms)
            {
                if (!newPermCodes.Contains(ep.MaQuyen))
                {
                    _vaiTro.XoaQuyen(ep);
                }
            }

            // 2. Thêm những quyền mới được chọn
            var existingCodes = new HashSet<string>(existingPerms.Select(p => p.MaQuyen), StringComparer.OrdinalIgnoreCase);
            foreach (var np in newPermCodes)
            {
                if (!existingCodes.Contains(np))
                {
                    _vaiTro.ThemQuyen(new VaiTroQuyen
                    {
                        MaVaiTro = entity.MaVaiTro,
                        MaQuyen = np,
                        NgayTao = DateTime.Now
                    });
                }
            }

            _vaiTro.GhiDe(entity);
            await _uow.LuuAsync();
            return KetQua.Ok(new ThongBaoKetQua { Message = "Cập nhật vai trò và phân quyền thành công" });
        }

        // DELETE: api/AdminVaiTro/{id} - Xóa vai trò (nếu không có nhân viên)
        public async Task<KetQua<ThongBaoKetQua>> XoaAsync(string id)
        {
            var entity = await _vaiTro.LayKemNhanVienVaQuyenAsync(id);

            if (entity == null) return KetQua.NotFound("Không tìm thấy vai trò.");

            if (entity.NhanVien.Count > 0)
            {
                return KetQua.BadRequest($"Không thể xóa vai trò này vì đang có {entity.NhanVien.Count} nhân viên được gán.");
            }

            if (entity.MaVaiTro == "VT01" || string.Equals(entity.TenVaiTro, "admin", StringComparison.OrdinalIgnoreCase) || string.Equals(entity.TenVaiTro, "Hệ thống", StringComparison.OrdinalIgnoreCase))
            {
                return KetQua.BadRequest("Không thể xóa vai trò Quản trị viên (Hệ thống) mặc định của hệ thống.");
            }

            _vaiTro.Xoa(entity);
            await _uow.LuuAsync();
            return KetQua.Ok(new ThongBaoKetQua { Message = "Đã xóa vĩnh viễn vai trò khỏi hệ thống." });
        }
    }
}
