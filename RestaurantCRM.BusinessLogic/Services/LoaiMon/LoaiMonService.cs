using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    public interface ILoaiMonService
    {
        /// <summary>LoaiMonController.GetLoaiMons</summary>
        Task<List<LoaiMon>> DanhSachAsync();

        /// <summary>AdminLoaiMonController.GetLoaiMons</summary>
        Task<List<LoaiMon>> DanhSachQuanTriAsync();

        /// <summary>AdminLoaiMonController.PostLoaiMon</summary>
        Task<KetQua<LoaiMon>> ThemAsync(LoaiMon loaiMon);

        /// <summary>AdminLoaiMonController.PutLoaiMon</summary>
        Task<KetQua<object?>> CapNhatAsync(string id, LoaiMon loaiMon);

        /// <summary>AdminLoaiMonController.DeleteLoaiMon</summary>
        Task<KetQua<XoaLoaiMonKetQua>> XoaAsync(string id);
    }

    public class LoaiMonService : ILoaiMonService
    {
        private readonly ILoaiMonRepository _loaiMon;
        private readonly IMaChungTuRepository _maChungTu;
        private readonly IUnitOfWork _uow;

        public LoaiMonService(ILoaiMonRepository loaiMon, IMaChungTuRepository maChungTu, IUnitOfWork uow)
        {
            _loaiMon = loaiMon;
            _maChungTu = maChungTu;
            _uow = uow;
        }

        // GET: api/LoaiMon - Lấy danh sách tất cả loại món ăn
        public async Task<List<LoaiMon>> DanhSachAsync()
        {
            return await _loaiMon.DanhSachAsync();
        }

        // GET: api/AdminLoaiMon - Lấy danh sách toàn bộ loại món.
        public async Task<List<LoaiMon>> DanhSachQuanTriAsync()
        {
            return await _loaiMon.DanhSachMaGiamDanAsync();
        }

        // POST: api/AdminLoaiMon - Thêm một loại món mới.
        public async Task<KetQua<LoaiMon>> ThemAsync(LoaiMon loaiMon)
        {
            await using var tx = await _uow.BatDauGiaoDichAsync();
            if (string.IsNullOrWhiteSpace(loaiMon.MaLoaiMon))
            {
                loaiMon.MaLoaiMon = await RestaurantCRM.BusinessLogic.Helpers.CodeGenerator.GenerateMaLoaiMonAsync(_maChungTu);
            }
            else
            {
                loaiMon.MaLoaiMon = loaiMon.MaLoaiMon.Trim().ToUpper();
                if (await _loaiMon.TrungMaAsync(loaiMon))
                {
                    await tx.RollbackAsync();
                    return KetQua.BadRequest($"Mã loại món '{loaiMon.MaLoaiMon}' đã tồn tại trong hệ thống.");
                }
            }

            _loaiMon.Them(loaiMon);
            await _uow.LuuAsync();
            await tx.CommitAsync();

            return KetQua.Created(loaiMon);
        }

        // PUT: api/AdminLoaiMon/{id} - Cập nhật thông tin loại món.
        public async Task<KetQua<object?>> CapNhatAsync(string id, LoaiMon loaiMon)
        {
            if (id != loaiMon.MaLoaiMon)
            {
                return KetQua.BadRequest("Mã loại món không khớp.");
            }

            _loaiMon.GhiDe(loaiMon);

            try
            {
                await _uow.LuuAsync();
            }
            catch (XungDotCapNhatException ex)
            {
                if (!LoaiMonExists(id))
                {
                    return KetQua.NotFound("Không tìm thấy loại món để cập nhật.");
                }
                else
                {
                    ex.NemLaiLoiGoc();
                }
            }

            return KetQua.NoContent();
        }

        // DELETE: api/AdminLoaiMon/{id} - Xóa vĩnh viễn loại món (Kiểm tra ràng buộc món ăn).
        public async Task<KetQua<XoaLoaiMonKetQua>> XoaAsync(string id)
        {
            var loaiMon = await _loaiMon.LayKemMonAnAsync(id);

            if (loaiMon == null)
            {
                return KetQua.NotFound("Không tìm thấy loại món để xóa.");
            }

            if (loaiMon.MonAn.Any())
            {
                return KetQua.BadRequest("Không thể xóa loại món này vì vẫn còn các món ăn thuộc loại này. Vui lòng chuyển các món ăn sang loại khác trước khi xóa.");
            }

            _loaiMon.Xoa(loaiMon);
            await _uow.LuuAsync();

            return KetQua.Ok(new XoaLoaiMonKetQua { Message = "Đã xóa vĩnh viễn loại món khỏi hệ thống." });
        }

        private bool LoaiMonExists(string id)
        {
            return _loaiMon.TonTai(id);
        }
    }
}
