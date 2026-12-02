using Microsoft.AspNetCore.Authorization;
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

        // POST: api/KhaoSat/TraLoi - Nhận phiếu trả lời khảo sát từ chính khách hàng đang đăng nhập
        [HttpPost("TraLoi")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> SubmitTraLoi(SurveyAnswerRequest request)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh)) return Forbid();

            // Bỏ qua MaKhachHang từ body, luôn lấy từ JWT để chống mạo danh
            request.MaKhachHang = maKh;
            return this.ToActionResult(await _khaoSatService.GuiTraLoiAsync(request));
        }

        // GET: api/KhaoSat/DanhSach - Khách vãng lai chỉ xem khảo sát công khai; khách đăng nhập lấy danh tính từ JWT (bỏ qua query)
        [HttpGet("DanhSach")]
        public async Task<IActionResult> GetDanhSach([FromQuery] string? maKhachHang)
        {
            var maKh = User.IsInRole(VaiTroToken.KhachHang) ? User.MaNguoiDung() : null;
            return Ok(await _khaoSatService.DanhSachAsync(maKh));
        }

        // GET: api/KhaoSat/LichSu - Lịch sử khảo sát của chính khách hàng đang đăng nhập
        [HttpGet("LichSu")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetLichSu([FromQuery] string? maKhachHang)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh)) return Forbid();

            return Ok(await _khaoSatService.LichSuAsync(maKh));
        }

        // GET: api/KhaoSat/{id} - Chi tiết khảo sát (bắt buộc đăng nhập, kiểm tra đối tượng bằng JWT)
        [HttpGet("{id}")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetById(string id, [FromQuery] string? maKhachHang)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh)) return Forbid();

            return this.ToActionResult(await _khaoSatService.ChiTietAsync(id, maKh));
        }

        // ── HỒ SƠ SỞ THÍCH (khách tự khai báo) ───────────────────────────────

        // GET: api/KhaoSat/SoThich - Danh mục sở thích + lựa chọn hiện tại của chính khách đang đăng nhập
        [HttpGet("SoThich")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetSoThich([FromQuery] string? maKhachHang)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh)) return Forbid();

            return Ok(await _soThichService.HoSoAsync(maKh));
        }

        // GET: api/KhaoSat/SoThich/MonYeuThich - Các món khách đang ♥ (vãng lai chỉ nhận CoMonYeuThich; đăng nhập lấy từ JWT, bỏ qua query)
        [HttpGet("SoThich/MonYeuThich")]
        public async Task<IActionResult> GetMonYeuThich([FromQuery] string? maKhachHang)
        {
            var maKh = User.IsInRole(VaiTroToken.KhachHang) ? User.MaNguoiDung() : null;
            return Ok(await _soThichService.MonYeuThichAsync(maKh));
        }

        // PUT: api/KhaoSat/SoThich - Lưu (ghi đè) hồ sơ sở thích của chính khách đang đăng nhập (R8, R9)
        [HttpPut("SoThich")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> LuuSoThich([FromBody] SoThichLuuRequest request)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh)) return Forbid();

            request.MaKhachHang = maKh;
            return this.ToActionResult(await _soThichService.LuuAsync(request));
        }

        // PUT: api/KhaoSat/SoThich/MonYeuThich/{maMon} - Bật / tắt ♥ một món của chính khách đang đăng nhập (R10)
        [HttpPut("SoThich/MonYeuThich/{maMon}")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> DatMonYeuThich(string maMon, [FromBody] MonYeuThichRequest request)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh)) return Forbid();

            request.MaKhachHang = maKh;
            return this.ToActionResult(await _soThichService.DatMonYeuThichAsync(maMon, request));
        }
    }
}
