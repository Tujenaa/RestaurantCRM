using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhuyenMaiController : ControllerBase
    {
        private readonly IKhuyenMaiService _khuyenMaiService;

        public KhuyenMaiController(IKhuyenMaiService khuyenMaiService)
        {
            _khuyenMaiService = khuyenMaiService;
        }

        // GET: api/KhuyenMai/Vouchers - Lấy danh sách Voucher hợp lệ từ cả 3 bảng
        [HttpGet("Vouchers")]
        public async Task<IActionResult> GetVouchers()
        {
            return Ok(await _khuyenMaiService.DanhSachVoucherAsync());
        }

        // GET: api/KhuyenMai/KiemTraVoucher?code=...&subtotal=...
        [HttpGet("KiemTraVoucher")]
        public async Task<IActionResult> KiemTraVoucher([FromQuery] string code, [FromQuery] double subtotal)
        {
            var maKh = User.IsInRole(VaiTroToken.KhachHang) ? User.MaNguoiDung() : null;
            return this.ToActionResult(await _khuyenMaiService.KiemTraVoucherAsync(code, subtotal, maKh));
        }
    }
}
