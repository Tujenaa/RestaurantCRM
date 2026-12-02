using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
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

        // GET: api/MonAn/TheoLoai/{maLoai} - Lấy danh sách món ăn theo loại
        [HttpGet("TheoLoai/{maLoai}")]
        public async Task<ActionResult<IEnumerable<object>>> GetMonAnsByLoai(string maLoai)
        {
            return Ok(await _monAnService.TheoLoaiAsync(maLoai));
        }

        // GET: api/MonAn/{id} - Lấy thông tin chi tiết một món ăn.
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetMonAn(string id)
        {
            return this.ToActionResult(await _monAnService.ChiTietAsync(id));
        }
    }
}
