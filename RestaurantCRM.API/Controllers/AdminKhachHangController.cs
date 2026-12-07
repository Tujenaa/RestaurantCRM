using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminKhachHangController : ControllerBase
    {
        private readonly IAdminKhachHangService _adminKhachHangService;

        public AdminKhachHangController(IAdminKhachHangService adminKhachHangService)
        {
            _adminKhachHangService = adminKhachHangService;
        }

        // GET: api/AdminKhachHang?search=&trangThai=
        // Danh sách khách hàng; tìm theo mã, tên, số điện thoại, email; lọc theo trạng thái (Active / Locked).
        [HttpGet]
        [YeuCauQuyen(MaQuyen.CrmCustomer, MaQuyen.CrmSurvey, MaQuyen.CrmAnalytics)]
        public async Task<IActionResult> GetKhachHangs([FromQuery] string? search, [FromQuery] string? trangThai)
        {
            return Ok(await _adminKhachHangService.DanhSachAsync(search, trangThai));
        }

        // GET: api/AdminKhachHang/TraCuuSdt?sdt= - Tra khách theo SĐT, chỉ trả mã + họ tên (form tạo đơn tự điền tên).
        // Luôn trả 200 kèm TimThay để App không coi "không tìm thấy" là lỗi.
        [HttpGet("TraCuuSdt")]
        [YeuCauQuyen(MaQuyen.OrderCreate, MaQuyen.CrmCustomer)]
        public async Task<IActionResult> TraCuuSdt([FromQuery] string? sdt)
        {
            return Ok(await _adminKhachHangService.TraCuuTheoSdtAsync(sdt));
        }

        // GET: api/AdminKhachHang/TraCuu?search= - Danh sách nhẹ khách Active cho popup nút "..." ở POS.
        [HttpGet("TraCuu")]
        [YeuCauQuyen(MaQuyen.OrderCreate, MaQuyen.CrmCustomer)]
        public async Task<IActionResult> TraCuu([FromQuery] string? search)
        {
            return Ok(await _adminKhachHangService.TraCuuNhanhAsync(search));
        }

        // GET: api/AdminKhachHang/{id} - Chi tiết khách hàng kèm lịch sử tương tác và sở thích món.
        [HttpGet("{id}")]
        [YeuCauQuyen(MaQuyen.CrmCustomer, MaQuyen.CrmSurvey, MaQuyen.CrmAnalytics)]
        public async Task<IActionResult> GetKhachHang(string id)
        {
            return this.ToActionResult(await _adminKhachHangService.ChiTietAsync(id));
        }

        // GET: api/AdminKhachHang/{id}/SoThich - Sở thích khách tự khai báo, nhóm theo câu hỏi (câu dị ứng đứng đầu).
        [HttpGet("{id}/SoThich")]
        [YeuCauQuyen(MaQuyen.CrmCustomer, MaQuyen.CrmSurvey, MaQuyen.CrmAnalytics)]
        public async Task<IActionResult> GetSoThich(string id)
        {
            return this.ToActionResult(await _adminKhachHangService.SoThichAsync(id));
        }

        // POST: api/AdminKhachHang - Thêm khách hàng mới.
        [HttpPost]
        [YeuCauQuyen(MaQuyen.CrmCustomer)]
        public async Task<IActionResult> CreateKhachHang(AdminCreateKhachHangRequest request)
        {
            return this.ToActionResult(await _adminKhachHangService.ThemAsync(request));
        }

        // PUT: api/AdminKhachHang/{id} - Cập nhật thông tin khách hàng.
        [HttpPut("{id}")]
        [YeuCauQuyen(MaQuyen.CrmCustomer)]
        public async Task<IActionResult> UpdateKhachHang(string id, AdminUpdateKhachHangRequest request)
        {
            return this.ToActionResult(await _adminKhachHangService.CapNhatAsync(id, request));
        }

        // PUT: api/AdminKhachHang/{id}/Status - Khóa / mở khóa tài khoản khách hàng.
        [HttpPut("{id}/Status")]
        [YeuCauQuyen(MaQuyen.CrmCustomer)]
        public async Task<IActionResult> UpdateStatus(string id, AdminLockKhachHangRequest request)
        {
            return this.ToActionResult(await _adminKhachHangService.CapNhatTrangThaiAsync(id, request));
        }

        // DELETE: api/AdminKhachHang/{id} - Khóa tài khoản nếu có dữ liệu liên quan, xóa vĩnh viễn nếu chưa có.
        [HttpDelete("{id}")]
        [YeuCauQuyen(MaQuyen.CrmCustomer)]
        public async Task<IActionResult> DeleteKhachHang(string id)
        {
            return this.ToActionResult(await _adminKhachHangService.XoaAsync(id));
        }

        // PUT: api/AdminKhachHang/{id}/DoiMatKhau - Đổi/đặt lại mật khẩu cho khách hàng từ quản trị
        [HttpPut("{id}/DoiMatKhau")]
        [YeuCauQuyen(MaQuyen.CrmCustomer)]
        public async Task<IActionResult> DoiMatKhau(string id, [FromBody] AdminDoiMatKhauKhachHangRequest request)
        {
            return this.ToActionResult(await _adminKhachHangService.DoiMatKhauAsync(id, request));
        }
    }
}
