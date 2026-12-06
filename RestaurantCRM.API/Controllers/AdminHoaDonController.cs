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
    public class AdminHoaDonController : ControllerBase
    {
        private readonly IAdminHoaDonService _adminHoaDonService;
        private readonly IXuatFileService _xuatFile;

        public AdminHoaDonController(IAdminHoaDonService adminHoaDonService, IXuatFileService xuatFile)
        {
            _adminHoaDonService = adminHoaDonService;
            _xuatFile = xuatFile;
        }

        // GET: api/AdminHoaDon - Lấy toàn bộ danh sách đơn hàng
        [HttpGet]
        [YeuCauQuyen(MaQuyen.OrderView, MaQuyen.OrderCreate, MaQuyen.ReportView)]
        public async Task<IActionResult> GetAllHoaDons()
        {
            return Ok(await _adminHoaDonService.DanhSachAsync());
        }

        // GET: api/AdminHoaDon/{id} - Lấy chi tiết đơn hàng
        [HttpGet("{id}")]
        [YeuCauQuyen(MaQuyen.OrderView)]
        public async Task<IActionResult> GetChiTietHoaDon(string id)
        {
            return this.ToActionResult(await _adminHoaDonService.ChiTietAsync(id));
        }

        // GET: api/AdminHoaDon/{id}/pdf - Tải hóa đơn khổ A4 dạng PDF
        [HttpGet("{id}/pdf")]
        [YeuCauQuyen(MaQuyen.OrderView)]
        public async Task<IActionResult> GetHoaDonPdf(string id)
        {
            return this.ToFileResult(await _xuatFile.XuatHoaDonPdfAsync(id));
        }

        // GET: api/AdminHoaDon/{id}/LichSuTrangThai - Xem chi tiết lịch sử cập nhật trạng thái của đơn hàng
        [HttpGet("{id}/LichSuTrangThai")]
        [YeuCauQuyen(MaQuyen.OrderView)]
        public async Task<IActionResult> GetLichSuTrangThai(string id)
        {
            return Ok(await _adminHoaDonService.LichSuTrangThaiAsync(id));
        }

        // PUT: api/AdminHoaDon/{id}/TrangThai - Cập nhật trạng thái mới cho đơn hàng và lưu log
        [HttpPut("{id}/TrangThai")]
        [YeuCauQuyen(MaQuyen.OrderView)]
        public async Task<IActionResult> UpdateTrangThaiHoaDon(string id, UpdateOrderStatusRequest request)
        {
            // Bỏ qua MaNhanVien từ body, luôn lấy đúng nhân viên từ JWT để chống mạo danh nhật ký
            request.MaNhanVien = User.MaNguoiDung();
            return this.ToActionResult(await _adminHoaDonService.CapNhatTrangThaiAsync(id, request));
        }
    }
}
