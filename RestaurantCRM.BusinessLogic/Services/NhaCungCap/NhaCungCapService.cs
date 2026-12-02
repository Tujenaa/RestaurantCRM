using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Nghiệp vụ nhà cung cấp (AdminNhaCungCapController).</summary>
    public interface INhaCungCapService
    {
        /// <summary>AdminNhaCungCapController.GetAll</summary>
        Task<List<NhaCungCap>> DanhSachAsync(string? trangThai);

        /// <summary>AdminNhaCungCapController.Create</summary>
        Task<KetQua<NhaCungCap>> ThemAsync(NhaCungCap nhaCungCap);

        /// <summary>AdminNhaCungCapController.Update</summary>
        Task<KetQua<object?>> CapNhatAsync(string id, NhaCungCap nhaCungCap);

        /// <summary>AdminNhaCungCapController.Delete</summary>
        Task<KetQua<XoaNhaCungCapKetQua>> XoaAsync(string id);

        /// <summary>AdminNhaCungCapController.ToggleStatus</summary>
        Task<KetQua<DoiTrangThaiNhaCungCapKetQua>> DoiTrangThaiAsync(string id);
    }

    public class NhaCungCapService : INhaCungCapService
    {
        private readonly IRestaurantService _service;

        public NhaCungCapService(IRestaurantService service)
        {
            _service = service;
        }

        // GET: api/AdminNhaCungCap - Lấy danh sách nhà cung cấp
        public async Task<List<NhaCungCap>> DanhSachAsync(string? trangThai)
        {
            var query = _service.Query<NhaCungCap>();
            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                if (string.Equals(trangThai, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(n => n.TrangThai == null || n.TrangThai == "" || n.TrangThai == "Active");
                }
                else
                {
                    query = query.Where(n => n.TrangThai == trangThai);
                }
            }
            var nhaCungCaps = await query.OrderByDescending(n => n.MaNhaCungCap).ToListAsync();
            return nhaCungCaps;
        }

        // POST: api/AdminNhaCungCap - Thêm nhà cung cấp mới
        public async Task<KetQua<NhaCungCap>> ThemAsync(NhaCungCap nhaCungCap)
        {
            if (string.IsNullOrWhiteSpace(nhaCungCap.MaNhaCungCap))
            {
                nhaCungCap.MaNhaCungCap = await RestaurantCRM.BusinessLogic.Helpers.CodeGenerator.GenerateMaNhaCungCapAsync(_service);
            }
            if (string.IsNullOrWhiteSpace(nhaCungCap.TrangThai))
            {
                nhaCungCap.TrangThai = "Active";
            }
            _service.Add(nhaCungCap);
            await _service.SaveChangesAsync();

            return KetQua.Created(nhaCungCap);
        }

        // PUT: api/AdminNhaCungCap/{id} - Cập nhật nhà cung cấp
        public async Task<KetQua<object?>> CapNhatAsync(string id, NhaCungCap nhaCungCap)
        {
            if (id != nhaCungCap.MaNhaCungCap)
            {
                return KetQua.BadRequest("ID không khớp.");
            }

            var existing = await _service.FindAsync<NhaCungCap>(id);
            if (existing == null)
            {
                return KetQua.NotFound("Không tìm thấy nhà cung cấp.");
            }

            existing.TenNhaCungCap = nhaCungCap.TenNhaCungCap;
            existing.SoDienThoai = nhaCungCap.SoDienThoai;
            existing.DiaChi = nhaCungCap.DiaChi;
            existing.Email = nhaCungCap.Email;
            if (!string.IsNullOrWhiteSpace(nhaCungCap.TrangThai))
            {
                existing.TrangThai = nhaCungCap.TrangThai;
            }

            try
            {
                await _service.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NhaCungCapExists(id))
                {
                    return KetQua.NotFound();
                }
                else
                {
                    throw;
                }
            }

            return KetQua.NoContent();
        }

        // DELETE: api/AdminNhaCungCap/{id} - Xóa nhà cung cấp
        public async Task<KetQua<XoaNhaCungCapKetQua>> XoaAsync(string id)
        {
            var nhaCungCap = await _service.FindAsync<NhaCungCap>(id);
            if (nhaCungCap == null)
            {
                return KetQua.NotFound("Không tìm thấy nhà cung cấp.");
            }

            var hasPhieuNhap = await _service.Query<PhieuNhapHang>().AnyAsync(p => p.MaNhaCungCap == id);
            if (hasPhieuNhap)
            {
                nhaCungCap.TrangThai = "Hidden";
                _service.Update(nhaCungCap);
                await _service.SaveChangesAsync();

                return KetQua.Ok(new XoaNhaCungCapKetQua { Message = "Nhà cung cấp đã có lịch sử phiếu nhập hàng. Hệ thống đã tự động chuyển sang trạng thái 'Ẩn' để bảo toàn dữ liệu nhập kho.", IsHidden = true });
            }

            _service.Remove(nhaCungCap);
            await _service.SaveChangesAsync();

            return KetQua.Ok(new XoaNhaCungCapKetQua { Message = "Đã xóa vĩnh viễn nhà cung cấp khỏi hệ thống.", IsHidden = false });
        }

        // PUT: api/AdminNhaCungCap/{id}/toggle-status - Ẩn / Hiện nhà cung cấp
        public async Task<KetQua<DoiTrangThaiNhaCungCapKetQua>> DoiTrangThaiAsync(string id)
        {
            var nhaCungCap = await _service.FindAsync<NhaCungCap>(id);
            if (nhaCungCap == null)
            {
                return KetQua.NotFound("Không tìm thấy nhà cung cấp.");
            }

            bool isCurrentlyHidden = string.Equals(nhaCungCap.TrangThai, "Hidden", StringComparison.OrdinalIgnoreCase)
                                  || string.Equals(nhaCungCap.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase);

            if (isCurrentlyHidden)
            {
                nhaCungCap.TrangThai = "Active";
            }
            else
            {
                nhaCungCap.TrangThai = "Hidden";
            }

            _service.Update(nhaCungCap);
            await _service.SaveChangesAsync();

            bool isHidden = nhaCungCap.TrangThai == "Hidden";
            return KetQua.Ok(new DoiTrangThaiNhaCungCapKetQua
            {
                Message = isHidden ? "Đã ẩn nhà cung cấp thành công." : "Đã hiển thị lại nhà cung cấp thành công.",
                IsHidden = isHidden,
                TrangThai = nhaCungCap.TrangThai
            });
        }

        private bool NhaCungCapExists(string id)
        {
            return _service.Query<NhaCungCap>().Any(e => e.MaNhaCungCap == id);
        }
    }
}
