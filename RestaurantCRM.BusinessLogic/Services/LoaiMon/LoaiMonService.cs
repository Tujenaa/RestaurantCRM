using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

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
        private readonly IRestaurantService _service;

        public LoaiMonService(IRestaurantService service)
        {
            _service = service;
        }

        // GET: api/LoaiMon - Lấy danh sách tất cả loại món ăn
        public async Task<List<LoaiMon>> DanhSachAsync()
        {
            return await _service.Query<LoaiMon>()
                .AsNoTracking()
                .ToListAsync();
        }

        // GET: api/AdminLoaiMon - Lấy danh sách toàn bộ loại món.
        public async Task<List<LoaiMon>> DanhSachQuanTriAsync()
        {
            return await _service.Query<LoaiMon>().OrderByDescending(l => l.MaLoaiMon).ToListAsync();
        }

        // POST: api/AdminLoaiMon - Thêm một loại món mới.
        public async Task<KetQua<LoaiMon>> ThemAsync(LoaiMon loaiMon)
        {
            if (string.IsNullOrWhiteSpace(loaiMon.MaLoaiMon))
            {
                loaiMon.MaLoaiMon = await RestaurantCRM.BusinessLogic.Helpers.CodeGenerator.GenerateMaLoaiMonAsync(_service);
            }
            else
            {
                loaiMon.MaLoaiMon = loaiMon.MaLoaiMon.Trim().ToUpper();
                if (await _service.AnyAsync<LoaiMon>(x => x.MaLoaiMon == loaiMon.MaLoaiMon))
                {
                    return KetQua.BadRequest($"Mã loại món '{loaiMon.MaLoaiMon}' đã tồn tại trong hệ thống.");
                }
            }

            _service.Add(loaiMon);
            await _service.SaveChangesAsync();

            return KetQua.Created(loaiMon);
        }

        // PUT: api/AdminLoaiMon/{id} - Cập nhật thông tin loại món.
        public async Task<KetQua<object?>> CapNhatAsync(string id, LoaiMon loaiMon)
        {
            if (id != loaiMon.MaLoaiMon)
            {
                return KetQua.BadRequest("Mã loại món không khớp.");
            }

            _service.Update(loaiMon);

            try
            {
                await _service.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LoaiMonExists(id))
                {
                    return KetQua.NotFound("Không tìm thấy loại món để cập nhật.");
                }
                else
                {
                    throw;
                }
            }

            return KetQua.NoContent();
        }

        // DELETE: api/AdminLoaiMon/{id} - Xóa vĩnh viễn loại món (Kiểm tra ràng buộc món ăn).
        public async Task<KetQua<XoaLoaiMonKetQua>> XoaAsync(string id)
        {
            var loaiMon = await _service.Query<LoaiMon>()
                .Include(lm => lm.MonAn)
                .FirstOrDefaultAsync(lm => lm.MaLoaiMon == id);

            if (loaiMon == null)
            {
                return KetQua.NotFound("Không tìm thấy loại món để xóa.");
            }

            if (loaiMon.MonAn.Any())
            {
                return KetQua.BadRequest("Không thể xóa loại món này vì vẫn còn các món ăn thuộc loại này. Vui lòng chuyển các món ăn sang loại khác trước khi xóa.");
            }

            _service.Remove(loaiMon);
            await _service.SaveChangesAsync();

            return KetQua.Ok(new XoaLoaiMonKetQua { Message = "Đã xóa vĩnh viễn loại món khỏi hệ thống." });
        }

        private bool LoaiMonExists(string id)
        {
            return _service.Query<LoaiMon>().Any(e => e.MaLoaiMon == id);
        }
    }
}
