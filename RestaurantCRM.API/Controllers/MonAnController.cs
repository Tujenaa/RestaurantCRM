using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonAnController : ControllerBase
    {
        private readonly IMonAnService _monAnService;

        public MonAnController(IMonAnService monAnService)
        {
            _monAnService = monAnService;
        }

        // GET: api/MonAn - Lấy danh sách món ăn (hỗ trợ tìm kiếm theo tên và lọc theo loại món)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetMonAns([FromQuery] string? search = null, [FromQuery] string? maLoai = null, [FromQuery] string? sort = null)
        {
            return Ok(await _monAnService.DanhSachAsync(search, maLoai, sort));
        }

        // GET: api/MonAn/Trang?tuKhoa=&maLoai=&mucGia=&khuyenMai=&sapXep=&trang=&kichThuoc=
        // Thực đơn đã tìm (quy tắc chung không dấu), lọc, sắp xếp và phân trang ở server; kèm điểm đánh giá từng món.
        [HttpGet("Trang")]
        public async Task<IActionResult> GetTrang([FromQuery] TruyVanMonAn query)
        {
            return Ok(await _monAnService.TrangAsync(query));
        }

        // GET: api/MonAn/{id} - Lấy thông tin chi tiết một món ăn.
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetMonAn(string id)
        {
            return this.ToActionResult(await _monAnService.ChiTietAsync(id));
        }
    }
}
