using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.Shared;
using RestaurantCRM.BusinessLogic.Common;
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
        private readonly IKiemTraQuyenService _kiemTraQuyen;

        public HoaDonController(IHoaDonService hoaDonService, IKiemTraQuyenService kiemTraQuyen)
        {
            _hoaDonService = hoaDonService;
            _kiemTraQuyen = kiemTraQuyen;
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
            var maKh = User.IsInRole(VaiTroToken.KhachHang) ? User.MaNguoiDung() : null;
            return Ok(await _hoaDonService.TinhTienGioHangAsync(request, maKh));
        }

        // POST: api/HoaDon - Tạo đơn hàng mới (bắt buộc đăng nhập)
        //  * Nhân viên (App): đơn tại quầy, mã nhân viên lấy từ token.
        //  * Khách hàng (Web): đơn đặt online, mã khách lấy từ token; không thể tự gán nhân viên để bỏ qua thanh toán.
        [HttpPost]
        [Authorize(Roles = VaiTroToken.NhanVien + "," + VaiTroToken.KhachHang)]
        public async Task<IActionResult> CreateOrder(OrderRequest request)
        {
            bool laNhanVien = User.IsInRole(VaiTroToken.NhanVien);
            var maNguoiDung = User.MaNguoiDung();
            if (laNhanVien)
            {
                // Nhân viên tạo đơn tại quầy bắt buộc đang Active và có quyền ORDER_CREATE trong VAI_TRO_QUYEN
                var quyen = await _kiemTraQuyen.LayTrangThaiVaQuyenAsync(maNguoiDung);
                if (!quyen.CoQuyen(MaQuyen.OrderCreate)) return Forbid();
            }

            // Danh tính chỉ tin token, bỏ qua MaNhanVien / MaKhachHang client gửi lên
            return this.ToActionResult(await _hoaDonService.TaoDonAsync(request, maNguoiDung, laNhanVien));
        }

        // PUT: api/HoaDon/{id}/HuyDon - Khách hàng hủy đơn của chính mình (chỉ khi Pending)
        [HttpPut("{id}/HuyDon")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> CancelOrder(string id)
        {
            // Mã khách lấy từ token (không nhận qua query string), nên không hủy được đơn của người khác
            return this.ToActionResult(await _hoaDonService.HuyDonAsync(id, User.MaNguoiDung()));
        }

        // GET: api/HoaDon/LichSu/{maKhachHang}/Trang?tuKhoa=&trangThai=active|done|cancel&thoiGian=7days|30days|thisyear&trang=&kichThuoc=
        // Lịch sử đơn kèm chi tiết từng đơn, đã lọc + phân trang (một lời gọi cho cả trang "Đơn hàng của tôi").
        [HttpGet("LichSu/{maKhachHang}/Trang")]
        [Authorize(Roles = VaiTroToken.NhanVien + "," + VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetLichSuTrang(string maKhachHang, [FromQuery] TruyVanLichSuDon query)
        {
            bool laNhanVien = User.IsInRole(VaiTroToken.NhanVien);
            var maNguoiDung = User.MaNguoiDung();
            if (laNhanVien)
            {
                var quyen = await _kiemTraQuyen.LayTrangThaiVaQuyenAsync(maNguoiDung);
                if (!quyen.CoQuyen(MaQuyen.OrderView, MaQuyen.CrmCustomer)) return Forbid();
            }

            return this.ToActionResult(await _hoaDonService.LichSuTrangAsync(maKhachHang, laNhanVien, maNguoiDung, query));
        }

        // GET: api/HoaDon/{id} - Lấy chi tiết một đơn hàng
        [HttpGet("{id}")]
        [Authorize(Roles = VaiTroToken.NhanVien + "," + VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetChiTietHoaDon(string id)
        {
            bool laNhanVien = User.IsInRole(VaiTroToken.NhanVien);
            var maNguoiDung = User.MaNguoiDung();
            if (laNhanVien)
            {
                var quyen = await _kiemTraQuyen.LayTrangThaiVaQuyenAsync(maNguoiDung);
                if (!quyen.CoQuyen(MaQuyen.OrderView, MaQuyen.CrmCustomer)) return Forbid();
            }

            // Khách chỉ xem được đơn của mình (đơn người khác trả 404 như không tồn tại, tránh dò mã đơn)
            return this.ToActionResult(await _hoaDonService.ChiTietAsync(id, laNhanVien, maNguoiDung));
        }
    }
}
