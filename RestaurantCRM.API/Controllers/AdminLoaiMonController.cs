using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminLoaiMonController : ControllerBase
    {
        private readonly ILoaiMonService _loaiMonService;

        public AdminLoaiMonController(ILoaiMonService loaiMonService)
        {
            _loaiMonService = loaiMonService;
        }

        // GET: api/AdminLoaiMon - Lấy danh sách toàn bộ loại món.
        [HttpGet]
        [YeuCauQuyen(MaQuyen.MenuView, MaQuyen.OrderCreate, MaQuyen.PromoView)]
        public async Task<ActionResult<IEnumerable<LoaiMon>>> GetLoaiMons()
        {
            return await _loaiMonService.DanhSachQuanTriAsync();
        }

        // POST: api/AdminLoaiMon - Thêm một loại món mới.
        [HttpPost]
        [YeuCauQuyen(MaQuyen.MenuView)]
        public async Task<ActionResult<LoaiMon>> PostLoaiMon(LoaiMon loaiMon)
        {
            return this.ToActionResult(await _loaiMonService.ThemAsync(loaiMon));
        }

        // PUT: api/AdminLoaiMon/{id} - Cập nhật thông tin loại món.
        [HttpPut("{id}")]
        [YeuCauQuyen(MaQuyen.MenuView)]
        public async Task<IActionResult> PutLoaiMon(string id, LoaiMon loaiMon)
        {
            return this.ToActionResult(await _loaiMonService.CapNhatAsync(id, loaiMon));
        }

        // DELETE: api/AdminLoaiMon/{id} - Xóa vĩnh viễn loại món (Kiểm tra ràng buộc món ăn).
        [HttpDelete("{id}")]
        [YeuCauQuyen(MaQuyen.MenuView)]
        public async Task<IActionResult> DeleteLoaiMon(string id)
        {
            return this.ToActionResult(await _loaiMonService.XoaAsync(id));
        }
    }
}
