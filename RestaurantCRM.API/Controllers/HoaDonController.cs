using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoaDonController : ControllerBase
    {
        private readonly IHoaDonService _hoaDonService;

        public HoaDonController(IHoaDonService hoaDonService)
        {
            _hoaDonService = hoaDonService;
        }

        // POST: api/HoaDon/KiemTraGioHang - Kiểm tra tính khả dụng và số lượng món ăn trước khi vào thanh toán
        // (chỉ đọc, không giữ hàng: quyết định cuối cùng là lúc tạo đơn, khi kho bị khóa và trừ thật).
        [HttpPost("KiemTraGioHang")]
        public async Task<IActionResult> KiemTraGioHang([FromBody] CartCheckRequest request)
        {
            return Ok(await _hoaDonService.KiemTraGioHangAsync(request));
        }

        // POST: api/HoaDon/TinhTienGioHang - Tính tạm tính, phân bổ quỹ suất giảm món & voucher toàn đơn (kèm chốt chặn giá vốn BOM)
        [HttpPost("TinhTienGioHang")]
        public async Task<IActionResult> TinhTienGioHang([FromBody] CartPreviewRequest request)
        {
            return Ok(await _hoaDonService.TinhTienGioHangAsync(request));
        }

        // POST: api/HoaDon - Tạo đơn hàng mới (bắt buộc đăng nhập)
        //  * Nhân viên (App): đơn tại quầy, mã nhân viên lấy từ token.
        //  * Khách hàng (Web): đơn đặt online, mã khách lấy từ token; không thể tự gán nhân viên để bỏ qua thanh toán.
        [HttpPost]
        [Authorize(Roles = VaiTroToken.NhanVien + "," + VaiTroToken.KhachHang)]
        public async Task<IActionResult> CreateOrder(OrderRequest request)
        {
            // Danh tính chỉ tin token, bỏ qua MaNhanVien / MaKhachHang client gửi lên
            return this.ToActionResult(await _hoaDonService.TaoDonAsync(request, User.MaNguoiDung(), User.IsInRole(VaiTroToken.NhanVien)));
        }

        // PUT: api/HoaDon/{id}/HuyDon - Khách hàng hủy đơn của chính mình (chỉ khi Pending)
        [HttpPut("{id}/HuyDon")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> CancelOrder(string id)
        {
            // Mã khách lấy từ token (không nhận qua query string), nên không hủy được đơn của người khác
            return this.ToActionResult(await _hoaDonService.HuyDonAsync(id, User.MaNguoiDung()));
        }

        // GET: api/HoaDon/LichSu/{maKhachHang} - Lấy lịch sử đơn hàng của khách
        [HttpGet("LichSu/{maKhachHang}")]
        [Authorize(Roles = VaiTroToken.NhanVien + "," + VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetLichSuHoaDon(string maKhachHang)
        {
            // Khách chỉ xem được lịch sử của chính mình; nhân viên xem được của mọi khách
            return this.ToActionResult(await _hoaDonService.LichSuAsync(maKhachHang, User.IsInRole(VaiTroToken.NhanVien), User.MaNguoiDung()));
        }

        // GET: api/HoaDon/{id} - Lấy chi tiết một đơn hàng
        [HttpGet("{id}")]
        [Authorize(Roles = VaiTroToken.NhanVien + "," + VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetChiTietHoaDon(string id)
        {
            // Khách chỉ xem được đơn của mình (đơn người khác trả 404 như không tồn tại, tránh dò mã đơn)
            return this.ToActionResult(await _hoaDonService.ChiTietAsync(id, User.IsInRole(VaiTroToken.NhanVien), User.MaNguoiDung()));
        }
    }
}
