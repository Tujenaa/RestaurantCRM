using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhaoSatController : ControllerBase
    {
        private readonly IKhaoSatService _khaoSatService;
        private readonly ISoThichService _soThichService;

        public KhaoSatController(IKhaoSatService khaoSatService, ISoThichService soThichService)
        {
            _khaoSatService = khaoSatService;
            _soThichService = soThichService;
        }

        // POST: api/KhaoSat/TraLoi - Nhận phiếu trả lời khảo sát từ khách hàng
        [HttpPost("TraLoi")]
        public async Task<IActionResult> SubmitTraLoi(SurveyAnswerRequest request)
        {
            return this.ToActionResult(await _khaoSatService.GuiTraLoiAsync(request));
        }

        // GET: api/KhaoSat/DanhSach?maKhachHang=KH01
        [HttpGet("DanhSach")]
        public async Task<IActionResult> GetDanhSach([FromQuery] string? maKhachHang)
        {
            return Ok(await _khaoSatService.DanhSachAsync(maKhachHang));
        }

        // GET: api/KhaoSat/LichSu?maKhachHang=KH01
        [HttpGet("LichSu")]
        public async Task<IActionResult> GetLichSu([FromQuery] string maKhachHang)
        {
            return Ok(await _khaoSatService.LichSuAsync(maKhachHang));
        }

        // GET: api/KhaoSat/{id}?maKhachHang=
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id, [FromQuery] string? maKhachHang)
        {
            return this.ToActionResult(await _khaoSatService.ChiTietAsync(id, maKhachHang));
        }

        // ── HỒ SƠ SỞ THÍCH (khách tự khai báo) ───────────────────────────────

        // GET: api/KhaoSat/SoThich?maKhachHang= - Danh mục sở thích + lựa chọn hiện tại của khách
        [HttpGet("SoThich")]
        public async Task<IActionResult> GetSoThich([FromQuery] string? maKhachHang)
        {
            return Ok(await _soThichService.HoSoAsync(maKhachHang));
        }

        // GET: api/KhaoSat/SoThich/MonYeuThich?maKhachHang= - Các món khách đang ♥ (để tô nút ♥ trên trang món)
        [HttpGet("SoThich/MonYeuThich")]
        public async Task<IActionResult> GetMonYeuThich([FromQuery] string? maKhachHang)
        {
            return Ok(await _soThichService.MonYeuThichAsync(maKhachHang));
        }

        // PUT: api/KhaoSat/SoThich - Lưu (ghi đè) hồ sơ sở thích của khách (R8, R9)
        [HttpPut("SoThich")]
        public async Task<IActionResult> LuuSoThich([FromBody] SoThichLuuRequest request)
        {
            return this.ToActionResult(await _soThichService.LuuAsync(request));
        }

        // PUT: api/KhaoSat/SoThich/MonYeuThich/{maMon} - Bật / tắt ♥ một món (R10)
        [HttpPut("SoThich/MonYeuThich/{maMon}")]
        public async Task<IActionResult> DatMonYeuThich(string maMon, [FromBody] MonYeuThichRequest request)
        {
            return this.ToActionResult(await _soThichService.DatMonYeuThichAsync(maMon, request));
        }
    }
}
