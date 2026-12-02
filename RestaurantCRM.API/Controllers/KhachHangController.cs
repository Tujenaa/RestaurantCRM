using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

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
        [EnableRateLimiting(GioiHanTanSuat.DangNhap)]
        public async Task<IActionResult> DangNhap(LoginRequest request)
        {
            return this.ToActionResult(await _khachHangService.DangNhapAsync(request,
                khachHang => JwtHelper.TaoToken(khachHang.MaKhachHang, khachHang.HoTen, VaiTroToken.KhachHang, TimeSpan.FromDays(7))));
        }

        // GET: api/KhachHang/ThongTin/{id} - Lấy thông tin chi tiết của chính khách hàng đang đăng nhập
        [HttpGet("ThongTin/{id}")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> ThongTin(string id)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh) || !string.Equals(id, maKh, StringComparison.OrdinalIgnoreCase))
                return Forbid();

            return this.ToActionResult(await _khachHangService.ThongTinAsync(maKh));
        }

        // PUT: api/KhachHang/ThongTin/{id} - Cập nhật thông tin cá nhân của chính khách hàng đang đăng nhập
        [HttpPut("ThongTin/{id}")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        // Ghi đè toàn bộ hồ sơ theo dữ liệu gửi lên: HoTen bắt buộc; SoDienThoai, Email, NgaySinh, GioiTinh, DiaChi
        // để trống là xóa giá trị (form Web đã điền sẵn giá trị cũ). Phải còn ít nhất email hoặc số điện thoại.
        public async Task<IActionResult> CapNhatThongTin(string id, UpdateProfileRequest request)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh) || !string.Equals(id, maKh, StringComparison.OrdinalIgnoreCase))
                return Forbid();

            return this.ToActionResult(await _khachHangService.CapNhatThongTinAsync(maKh, request));
        }

        // PUT: api/KhachHang/DiaChi/{id} - Chỉ cập nhật địa chỉ giao hàng của chính khách hàng đang đăng nhập
        [HttpPut("DiaChi/{id}")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> CapNhatDiaChi(string id, UpdateAddressRequest request)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh) || !string.Equals(id, maKh, StringComparison.OrdinalIgnoreCase))
                return Forbid();

            return this.ToActionResult(await _khachHangService.CapNhatDiaChiAsync(maKh, request));
        }

        // PUT: api/KhachHang/DoiMatKhau/{id} - Đổi mật khẩu của chính khách hàng đang đăng nhập
        [HttpPut("DoiMatKhau/{id}")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        [EnableRateLimiting(GioiHanTanSuat.DoiMatKhau)]
        public async Task<IActionResult> DoiMatKhau(string id, ChangePasswordRequest request)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh) || !string.Equals(id, maKh, StringComparison.OrdinalIgnoreCase))
                return Forbid();

            return this.ToActionResult(await _khachHangService.DoiMatKhauAsync(maKh, request));
        }
    }
}
