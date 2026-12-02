using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoaiMonController : ControllerBase
    {
        private readonly ILoaiMonService _loaiMonService;

        public LoaiMonController(ILoaiMonService loaiMonService)
        {
            _loaiMonService = loaiMonService;
        }

        // GET: api/LoaiMon - Lấy danh sách tất cả loại món ăn
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoaiMon>>> GetLoaiMons()
        {
            return await _loaiMonService.DanhSachAsync();
        }
    }
}
