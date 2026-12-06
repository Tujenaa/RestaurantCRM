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
    public class AdminMonAnController : ControllerBase
    {
        private readonly IAdminMonAnService _adminMonAnService;

        public AdminMonAnController(IAdminMonAnService adminMonAnService)
        {
            _adminMonAnService = adminMonAnService;
        }

        // GET: api/AdminMonAn - Lấy danh sách món ăn kèm định lượng, giá vốn ước tính và số suất khả dụng
        [HttpGet]
        [YeuCauQuyen(MaQuyen.MenuView, MaQuyen.OrderCreate, MaQuyen.CrmSurvey, MaQuyen.PromoView)]
        public async Task<ActionResult<IEnumerable<object>>> GetMonAns()
        {
            return Ok(await _adminMonAnService.DanhSachAsync());
        }

        // GET: api/AdminMonAn/{id} - Xem chi tiết 1 món ăn cùng công thức định lượng (BOM)
        [HttpGet("{id}")]
        [YeuCauQuyen(MaQuyen.MenuView, MaQuyen.OrderCreate, MaQuyen.CrmSurvey, MaQuyen.PromoView)]
        public async Task<ActionResult<object>> GetMonAn(string id)
        {
            return this.ToActionResult(await _adminMonAnService.ChiTietAsync(id));
        }

        // POST: api/AdminMonAn - Thêm món ăn mới kèm bảng định lượng (Database Transaction)
        [HttpPost]
        [YeuCauQuyen(MaQuyen.MenuView)]
        public async Task<IActionResult> PostMonAn([FromBody] TaoMonAnRequest request)
        {
            var kq = await _adminMonAnService.ThemAsync(request);
            if (kq.Loai == KetQuaLoai.Created)
            {
                return CreatedAtAction(nameof(GetMonAn), new { id = kq.DuLieu!.MaMon }, kq.DuLieu);
            }
            return this.ToActionResult(kq);
        }

        // PUT: api/AdminMonAn/{id} - Sửa món ăn & cập nhật công thức định lượng (Database Transaction)
        [HttpPut("{id}")]
        [YeuCauQuyen(MaQuyen.MenuView)]
        public async Task<IActionResult> PutMonAn(string id, [FromBody] CapNhatMonAnRequest request)
        {
            return this.ToActionResult(await _adminMonAnService.CapNhatAsync(id, request));
        }

        // DELETE: api/AdminMonAn/{id} - Xóa món ăn (kiểm tra ràng buộc đơn hàng/đánh giá/khuyến mãi)
        [HttpDelete("{id}")]
        [YeuCauQuyen(MaQuyen.MenuView)]
        public async Task<IActionResult> DeleteMonAn(string id)
        {
            return this.ToActionResult(await _adminMonAnService.XoaAsync(id));
        }
    }
}
