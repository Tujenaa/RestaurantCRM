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
    public class AdminNhaCungCapController : ControllerBase
    {
        private readonly INhaCungCapService _nhaCungCapService;

        public AdminNhaCungCapController(INhaCungCapService nhaCungCapService)
        {
            _nhaCungCapService = nhaCungCapService;
        }

        // GET: api/AdminNhaCungCap - Lấy danh sách nhà cung cấp
        [HttpGet]
        [YeuCauQuyen(MaQuyen.IngredientView, MaQuyen.ImportView)]
        public async Task<IActionResult> GetAll([FromQuery] string? trangThai = null)
        {
            return Ok(await _nhaCungCapService.DanhSachAsync(trangThai));
        }

        // POST: api/AdminNhaCungCap - Thêm nhà cung cấp mới
        [HttpPost]
        [YeuCauQuyen(MaQuyen.IngredientView)]
        public async Task<IActionResult> Create(NhaCungCap nhaCungCap)
        {
            return this.ToActionResult(await _nhaCungCapService.ThemAsync(nhaCungCap));
        }

        // PUT: api/AdminNhaCungCap/{id} - Cập nhật nhà cung cấp
        [HttpPut("{id}")]
        [YeuCauQuyen(MaQuyen.IngredientView)]
        public async Task<IActionResult> Update(string id, NhaCungCap nhaCungCap)
        {
            return this.ToActionResult(await _nhaCungCapService.CapNhatAsync(id, nhaCungCap));
        }

        // DELETE: api/AdminNhaCungCap/{id} - Xóa nhà cung cấp
        [HttpDelete("{id}")]
        [YeuCauQuyen(MaQuyen.IngredientView)]
        public async Task<IActionResult> Delete(string id)
        {
            return this.ToActionResult(await _nhaCungCapService.XoaAsync(id));
        }

        // PUT: api/AdminNhaCungCap/{id}/toggle-status - Ẩn / Hiện nhà cung cấp
        [HttpPut("{id}/toggle-status")]
        [YeuCauQuyen(MaQuyen.IngredientView)]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            return this.ToActionResult(await _nhaCungCapService.DoiTrangThaiAsync(id));
        }
    }
}
