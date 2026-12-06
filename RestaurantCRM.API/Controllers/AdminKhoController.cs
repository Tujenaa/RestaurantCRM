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
    [YeuCauQuyen(MaQuyen.InventoryView)]
    public class AdminKhoController : ControllerBase
    {
        private readonly IKhoService _khoService;

        public AdminKhoController(IKhoService khoService)
        {
            _khoService = khoService;
        }

        // GET: api/AdminKho - Danh sách tồn kho nguyên vật liệu
        //   CanhBao: HetHang (tồn <= 0) / SapHet (tồn <= tồn tối thiểu) / DuHang.
        [HttpGet]
        public async Task<IActionResult> GetTonKho()
        {
            return Ok(await _khoService.DanhSachTonKhoAsync());
        }

        // POST: api/AdminKho/KiemKe - Kiểm kê: đưa tồn theo sổ về đúng tồn thực tế
        [HttpPost("KiemKe")]
        public async Task<IActionResult> KiemKe([FromBody] KiemKeRequest request)
        {
            // Bỏ qua MaNhanVien từ body, luôn lấy đúng nhân viên đang đăng nhập từ JWT
            request.MaNhanVien = User.MaNguoiDung();
            return this.ToActionResult(await _khoService.LapPhieuKiemKeAsync(request));
        }

        // GET: api/AdminKho/TheKho/{maNguyenLieu}?tuNgay=2026-01-01&denNgay=2026-12-31 - Lịch sử biến động 1 nguyên liệu
        [HttpGet("TheKho/{maNguyenLieu}")]
        public async Task<IActionResult> TheKho(string maNguyenLieu, [FromQuery] DateTime? tuNgay = null, [FromQuery] DateTime? denNgay = null)
        {
            return this.ToActionResult(await _khoService.TheKhoAsync(maNguyenLieu, tuNgay, denNgay));
        }

        // GET: api/AdminKho/DoiSoat - Nguyên liệu có tồn kho khác tổng sổ kho (bình thường phải rỗng)
        [HttpGet("DoiSoat")]
        public async Task<IActionResult> DoiSoat()
        {
            return Ok(await _khoService.DoiSoatAsync());
        }
    }
}
