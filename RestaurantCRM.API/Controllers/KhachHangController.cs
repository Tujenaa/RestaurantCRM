using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhachHangController : ControllerBase
    {
        private readonly IKhachHangService _khachHangService;

        public KhachHangController(IKhachHangService khachHangService)
        {
            _khachHangService = khachHangService;
        }

        // POST: api/KhachHang/DangKy - Đăng ký tài khoản khách hàng mới
        [HttpPost("DangKy")]
        public async Task<IActionResult> DangKy(RegisterRequest request)
        {
            return this.ToActionResult(await _khachHangService.DangKyAsync(request));
        }

        // POST: api/KhachHang/DangNhap - Xác thực đăng nhập khách hàng
        [HttpPost("DangNhap")]
        public async Task<IActionResult> DangNhap(LoginRequest request)
        {
            return this.ToActionResult(await _khachHangService.DangNhapAsync(request,
                khachHang => JwtHelper.TaoToken(khachHang.MaKhachHang, khachHang.HoTen, VaiTroToken.KhachHang, TimeSpan.FromDays(7))));
        }

        // GET: api/KhachHang/ThongTin/{id} - Lấy thông tin chi tiết của khách hàng
        // Lưu ý: Sau khi có JWT, ta sẽ lấy ID từ token thay vì truyền qua URL
        [HttpGet("ThongTin/{id}")]
        public async Task<IActionResult> ThongTin(string id)
        {
            return this.ToActionResult(await _khachHangService.ThongTinAsync(id));
        }

        // PUT: api/KhachHang/ThongTin/{id} - Cập nhật thông tin cá nhân khách hàng
        [HttpPut("ThongTin/{id}")]
        // Ghi đè toàn bộ hồ sơ theo dữ liệu gửi lên: HoTen bắt buộc; SoDienThoai, Email, NgaySinh, GioiTinh, DiaChi
        // để trống là xóa giá trị (form Web đã điền sẵn giá trị cũ). Phải còn ít nhất email hoặc số điện thoại.
        public async Task<IActionResult> CapNhatThongTin(string id, UpdateProfileRequest request)
        {
            return this.ToActionResult(await _khachHangService.CapNhatThongTinAsync(id, request));
        }

        // PUT: api/KhachHang/DiaChi/{id} - Chỉ cập nhật địa chỉ giao hàng
        [HttpPut("DiaChi/{id}")]
        public async Task<IActionResult> CapNhatDiaChi(string id, UpdateAddressRequest request)
        {
            return this.ToActionResult(await _khachHangService.CapNhatDiaChiAsync(id, request));
        }

        // PUT: api/KhachHang/DoiMatKhau/{id} - Đổi mật khẩu
        [HttpPut("DoiMatKhau/{id}")]
        public async Task<IActionResult> DoiMatKhau(string id, ChangePasswordRequest request)
        {
            return this.ToActionResult(await _khachHangService.DoiMatKhauAsync(id, request));
        }
    }
}
