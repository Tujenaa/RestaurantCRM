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
        [YeuCauQuyen(MaQuyen.PromoView, MaQuyen.OrderCreate)]
        public async Task<IActionResult> GetAllChuongTrinh()
        {
            return Ok(await _adminKhuyenMaiService.DanhSachChuongTrinhAsync());
        }

        [HttpPost("ChuongTrinh")]
        [YeuCauQuyen(MaQuyen.PromoView)]
        public async Task<IActionResult> CreateChuongTrinh([FromBody] ChuongTrinhCreateRequest request)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.ThemChuongTrinhAsync(request));
        }

        [HttpPut("ChuongTrinh/{id}")]
        [YeuCauQuyen(MaQuyen.PromoView)]
        public async Task<IActionResult> UpdateChuongTrinh(string id, [FromBody] ChuongTrinhUpdateRequest request)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.CapNhatChuongTrinhAsync(id, request));
        }

        [HttpDelete("ChuongTrinh/{id}")]
        [YeuCauQuyen(MaQuyen.PromoView)]
        public async Task<IActionResult> DeleteChuongTrinh(string id)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.XoaChuongTrinhAsync(id));
        }

        // ==============================================================
        // 2. QUẢN LÝ VOUCHER (ĐƠN HÀNG, THEO LOẠI, THEO MÓN)
        // ==============================================================

        [HttpGet("Voucher")]
        [YeuCauQuyen(MaQuyen.PromoView, MaQuyen.OrderCreate)]
        public async Task<IActionResult> GetAllVouchers()
        {
            return Ok(await _adminKhuyenMaiService.DanhSachVoucherAsync());
        }

        [HttpPost("Voucher")]
        [YeuCauQuyen(MaQuyen.PromoView)]
        public async Task<IActionResult> CreateVoucher([FromBody] VoucherCreateRequest req)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.ThemVoucherAsync(req));
        }

        [HttpPut("Voucher/{id}")]
        [YeuCauQuyen(MaQuyen.PromoView)]
        public async Task<IActionResult> UpdateVoucher(string id, [FromBody] VoucherCreateRequest req)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.CapNhatVoucherAsync(id, req));
        }

        [HttpDelete("Voucher/{id}")]
        [YeuCauQuyen(MaQuyen.PromoView)]
        public async Task<IActionResult> DeleteVoucher(string id)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.XoaVoucherAsync(id));
        }

        // GET: api/AdminKhuyenMai/LichSu?maChuongTrinh=&phamVi=&tuNgay=&denNgay=
        // Lịch sử sử dụng khuyến mãi: hóa đơn nào, khách nào, lúc nào, giảm bao nhiêu.
        [HttpGet("LichSu")]
        [YeuCauQuyen(MaQuyen.PromoView)]
        public async Task<IActionResult> GetLichSu([FromQuery] LichSuKhuyenMaiQuery query)
        {
            return this.ToActionResult(await _adminKhuyenMaiService.LichSuSuDungAsync(query));
        }

        // ==============================================================
        // 3. DANH SÁCH MÓN ĂN & LOẠI MÓN ĐỂ CHỌN ÁP DỤNG KHUYẾN MÃI
        // ==============================================================

        [HttpGet("AvailableDishes")]
        [YeuCauQuyen(MaQuyen.PromoView, MaQuyen.OrderCreate)]
        public async Task<IActionResult> GetAvailableDishes()
        {
            return Ok(await _adminKhuyenMaiService.DanhSachMonApDungAsync());
        }

        [HttpGet("LoaiMon")]
        [YeuCauQuyen(MaQuyen.PromoView, MaQuyen.OrderCreate)]
        public async Task<IActionResult> GetLoaiMon()
        {
            return Ok(await _adminKhuyenMaiService.DanhSachLoaiMonAsync());
        }
    }
}
