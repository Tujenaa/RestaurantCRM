using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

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
        private readonly INhaCungCapRepository _nhaCungCap;
        private readonly IMaChungTuRepository _maChungTu;
        private readonly IUnitOfWork _uow;

        public NhaCungCapService(INhaCungCapRepository nhaCungCap, IMaChungTuRepository maChungTu, IUnitOfWork uow)
        {
            _nhaCungCap = nhaCungCap;
            _maChungTu = maChungTu;
            _uow = uow;
        }

        // GET: api/AdminNhaCungCap - Lấy danh sách nhà cung cấp
        public async Task<List<NhaCungCap>> DanhSachAsync(string? trangThai)
        {
            var nhaCungCaps = await _nhaCungCap.DanhSachAsync(trangThai);
            return nhaCungCaps;
        }

        // POST: api/AdminNhaCungCap - Thêm nhà cung cấp mới
        public async Task<KetQua<NhaCungCap>> ThemAsync(NhaCungCap nhaCungCap)
        {
            await using var tx = await _uow.BatDauGiaoDichAsync();
            if (string.IsNullOrWhiteSpace(nhaCungCap.MaNhaCungCap))
            {
                nhaCungCap.MaNhaCungCap = await RestaurantCRM.BusinessLogic.Helpers.CodeGenerator.GenerateMaNhaCungCapAsync(_maChungTu);
            }
            if (string.IsNullOrWhiteSpace(nhaCungCap.TrangThai))
            {
                nhaCungCap.TrangThai = "Active";
            }
            _nhaCungCap.Them(nhaCungCap);
            await _uow.LuuAsync();
            await tx.CommitAsync();

            return KetQua.Created(nhaCungCap);
        }

        // PUT: api/AdminNhaCungCap/{id} - Cập nhật nhà cung cấp
        public async Task<KetQua<object?>> CapNhatAsync(string id, NhaCungCap nhaCungCap)
        {
            if (id != nhaCungCap.MaNhaCungCap)
            {
                return KetQua.BadRequest("ID không khớp.");
            }

            var existing = await _nhaCungCap.TimAsync(id);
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
                await _uow.LuuAsync();
            }
            catch (XungDotCapNhatException ex)
            {
                if (!NhaCungCapExists(id))
                {
                    return KetQua.NotFound();
                }
                else
                {
                    ex.NemLaiLoiGoc();
                }
            }

            return KetQua.NoContent();
        }

        // DELETE: api/AdminNhaCungCap/{id} - Xóa nhà cung cấp
        public async Task<KetQua<XoaNhaCungCapKetQua>> XoaAsync(string id)
        {
            var nhaCungCap = await _nhaCungCap.TimAsync(id);
            if (nhaCungCap == null)
            {
                return KetQua.NotFound("Không tìm thấy nhà cung cấp.");
            }

            var hasPhieuNhap = await _nhaCungCap.CoPhieuNhapAsync(id);
            if (hasPhieuNhap)
            {
                nhaCungCap.TrangThai = "Hidden";
                _nhaCungCap.GhiDe(nhaCungCap);
                await _uow.LuuAsync();

                return KetQua.Ok(new XoaNhaCungCapKetQua { Message = "Nhà cung cấp đã có lịch sử phiếu nhập hàng. Hệ thống đã tự động chuyển sang trạng thái 'Ẩn' để bảo toàn dữ liệu nhập kho.", IsHidden = true });
            }

            _nhaCungCap.Xoa(nhaCungCap);
            await _uow.LuuAsync();

            return KetQua.Ok(new XoaNhaCungCapKetQua { Message = "Đã xóa vĩnh viễn nhà cung cấp khỏi hệ thống.", IsHidden = false });
        }

        // PUT: api/AdminNhaCungCap/{id}/toggle-status - Ẩn / Hiện nhà cung cấp
        public async Task<KetQua<DoiTrangThaiNhaCungCapKetQua>> DoiTrangThaiAsync(string id)
        {
            var nhaCungCap = await _nhaCungCap.TimAsync(id);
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

            _nhaCungCap.GhiDe(nhaCungCap);
            await _uow.LuuAsync();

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
            return _nhaCungCap.TonTai(id);
        }
    }
}
