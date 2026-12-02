using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminKhuyenMaiController : ControllerBase
    {
        private readonly IAdminKhuyenMaiService _adminKhuyenMaiService;

        public AdminKhuyenMaiController(IAdminKhuyenMaiService adminKhuyenMaiService)
        {
            _adminKhuyenMaiService = adminKhuyenMaiService;
        }

        // ==============================================================
        // 1. QUẢN LÝ CHƯƠNG TRÌNH KHUYẾN MÃI (CAMPAIGN)
        // ==============================================================

        [HttpGet("ChuongTrinh")]
        public async Task<IActionResult> GetAllChuongTrinh()
        {
            return Ok(await _adminKhuyenMaiService.DanhSachChuongTrinhAsync());
        }

        [HttpPost("ChuongTrinh")]
        public async Task<IActionResult> CreateChuongTrinh([FromBody] ChuongTrinhCreateRequest request)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.ThemChuongTrinhAsync(request));
        }

        [HttpPut("ChuongTrinh/{id}")]
        public async Task<IActionResult> UpdateChuongTrinh(string id, [FromBody] ChuongTrinhUpdateRequest request)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.CapNhatChuongTrinhAsync(id, request));
        }

        [HttpDelete("ChuongTrinh/{id}")]
        public async Task<IActionResult> DeleteChuongTrinh(string id)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.XoaChuongTrinhAsync(id));
        }

        // ==============================================================
        // 2. QUẢN LÝ VOUCHER (ĐƠN HÀNG, THEO LOẠI, THEO MÓN)
        // ==============================================================

        [HttpGet("Voucher")]
        public async Task<IActionResult> GetAllVouchers()
        {
            return Ok(await _adminKhuyenMaiService.DanhSachVoucherAsync());
        }

        [HttpPost("Voucher")]
        public async Task<IActionResult> CreateVoucher([FromBody] VoucherCreateRequest req)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.ThemVoucherAsync(req));
        }

        [HttpPut("Voucher/{id}")]
        public async Task<IActionResult> UpdateVoucher(string id, [FromBody] VoucherCreateRequest req)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.CapNhatVoucherAsync(id, req));
        }

        [HttpDelete("Voucher/{id}")]
        public async Task<IActionResult> DeleteVoucher(string id)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.XoaVoucherAsync(id));
        }

        // ==============================================================
        // 3. DANH SÁCH MÓN ĂN & LOẠI MÓN ĐỂ CHỌN ÁP DỤNG KHUYẾN MÃI
        // ==============================================================

        [HttpGet("AvailableDishes")]
        public async Task<IActionResult> GetAvailableDishes()
        {
            return Ok(await _adminKhuyenMaiService.DanhSachMonApDungAsync());
        }

        [HttpGet("LoaiMon")]
        public async Task<IActionResult> GetLoaiMon()
        {
            return Ok(await _adminKhuyenMaiService.DanhSachLoaiMonAsync());
        }
    }
}
