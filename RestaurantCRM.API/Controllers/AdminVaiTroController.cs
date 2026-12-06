using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Mvc;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminVaiTroController : ControllerBase
    {
        private readonly IVaiTroService _vaiTroService;

        public AdminVaiTroController(IVaiTroService vaiTroService)
        {
            _vaiTroService = vaiTroService;
        }

        // GET: api/AdminVaiTro/Permissions - Danh mục tất cả quyền có thể cấp
        [HttpGet("Permissions")]
        [YeuCauQuyen(MaQuyen.AdminRole)]
        public async Task<IActionResult> GetAvailablePermissions()
        {
            return Ok(await _vaiTroService.DanhMucQuyenAsync());
        }

        // GET: api/AdminVaiTro - Danh sách vai trò kèm số lượng nhân viên và permissions
        [HttpGet]
        [YeuCauQuyen(MaQuyen.AdminRole, MaQuyen.AdminAccount)]
        public async Task<IActionResult> GetVaiTros()
        {
            return Ok(await _vaiTroService.DanhSachAsync());
        }

        // POST: api/AdminVaiTro - Tạo vai trò mới
        [HttpPost]
        [YeuCauQuyen(MaQuyen.AdminRole)]
        public async Task<IActionResult> CreateVaiTro([FromBody] SaveVaiTroRequest request)
        {
            return this.ToActionResult(await _vaiTroService.ThemAsync(request));
        }

        // PUT: api/AdminVaiTro/{id} - Cập nhật vai trò & danh sách quyền
        [HttpPut("{id}")]
        [YeuCauQuyen(MaQuyen.AdminRole)]
        public async Task<IActionResult> UpdateVaiTro(string id, [FromBody] SaveVaiTroRequest request)
        {
            return this.ToActionResult(await _vaiTroService.CapNhatAsync(id, request));
        }

        // DELETE: api/AdminVaiTro/{id} - Xóa vai trò (nếu không có nhân viên)
        [HttpDelete("{id}")]
        [YeuCauQuyen(MaQuyen.AdminRole)]
        public async Task<IActionResult> DeleteVaiTro(string id)
        {
            return this.ToActionResult(await _vaiTroService.XoaAsync(id));
        }
    }
}
