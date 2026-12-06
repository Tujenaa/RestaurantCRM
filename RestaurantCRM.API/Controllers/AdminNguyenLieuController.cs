using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminNguyenLieuController : ControllerBase
    {
        private readonly INguyenLieuService _nguyenLieuService;

        public AdminNguyenLieuController(INguyenLieuService nguyenLieuService)
        {
            _nguyenLieuService = nguyenLieuService;
        }

        // GET: api/AdminNguyenLieu - Lấy danh sách tất cả nguyên vật liệu (có lọc theo trạng thái nếu có)
        [HttpGet]
        [YeuCauQuyen(MaQuyen.IngredientView, MaQuyen.InventoryView, MaQuyen.ImportView, MaQuyen.MenuView)]
        public async Task<ActionResult<IEnumerable<NguyenLieu>>> GetNguyenLieus([FromQuery] string? trangThai = null)
        {
            return await _nguyenLieuService.DanhSachAsync(trangThai);
        }

        // GET: api/AdminNguyenLieu/{id}
        [HttpGet("{id}")]
        [YeuCauQuyen(MaQuyen.IngredientView, MaQuyen.InventoryView, MaQuyen.ImportView, MaQuyen.MenuView)]
        public async Task<ActionResult<NguyenLieu>> GetNguyenLieu(string id)
        {
            var kq = await _nguyenLieuService.ChiTietAsync(id);
            if (kq.ThanhCong)
            {
                return kq.DuLieu!;
            }
            return this.ToActionResult(kq);
        }

        // POST: api/AdminNguyenLieu - Thêm nguyên vật liệu mới. Tồn kho luôn bắt đầu từ 0:
        // hàng chỉ vào kho qua phiếu nhập (api/AdminPhieuNhap).
        [HttpPost]
        [YeuCauQuyen(MaQuyen.IngredientView)]
        public async Task<ActionResult<NguyenLieu>> PostNguyenLieu([FromBody] NguyenLieuRequest req)
        {
            var kq = await _nguyenLieuService.ThemAsync(req);
            if (kq.Loai == KetQuaLoai.Created)
            {
                return CreatedAtAction(nameof(GetNguyenLieu), new { id = kq.DuLieu!.MaNguyenLieu }, kq.DuLieu);
            }
            return this.ToActionResult(kq);
        }

        // PUT: api/AdminNguyenLieu/{id} - Sửa thông tin nguyên liệu (KHÔNG sửa tồn kho: tồn chỉ đổi qua sổ kho)
        [HttpPut("{id}")]
        [YeuCauQuyen(MaQuyen.IngredientView)]
        public async Task<IActionResult> PutNguyenLieu(string id, [FromBody] NguyenLieuRequest req)
        {
            return this.ToActionResult(await _nguyenLieuService.CapNhatAsync(id, req));
        }

        // DELETE: api/AdminNguyenLieu/{id}
        [HttpDelete("{id}")]
        [YeuCauQuyen(MaQuyen.IngredientView)]
        public async Task<IActionResult> DeleteNguyenLieu(string id)
        {
            return this.ToActionResult(await _nguyenLieuService.XoaAsync(id));
        }
    }
}
