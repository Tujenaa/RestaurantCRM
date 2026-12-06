using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanhGiaController : ControllerBase
    {
        private readonly IDanhGiaService _danhGiaService;
        private readonly IKiemTraQuyenService _kiemTraQuyen;

        public DanhGiaController(IDanhGiaService danhGiaService, IKiemTraQuyenService kiemTraQuyen)
        {
            _danhGiaService = danhGiaService;
            _kiemTraQuyen = kiemTraQuyen;
        }

        // GET: api/DanhGia/MonAn/{maMon} - Lấy danh sách đánh giá công khai của một món ăn
        // Chỉ lấy lượt khách chấm riêng món (có số sao) hoặc có nhận xét món, của đánh giá Hiển thị.
        [HttpGet("MonAn/{maMon}")]
        public async Task<IActionResult> GetDanhGiaByMonAn(string maMon)
        {
            return Ok(await _danhGiaService.TheoMonAsync(maMon));
        }

        // GET: api/DanhGia/KhachHang/{maKhachHang} - Lấy lịch sử đánh giá của chính khách hàng đang đăng nhập.
        // Gồm cả đánh giá bị ẩn (ẩn chỉ để không hiện công khai); HienThi cho Web gắn nhãn "Không hiển thị công khai".
        [HttpGet("KhachHang/{maKhachHang}")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetDanhGiaByKhachHang(string maKhachHang)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh) || !string.Equals(maKhachHang, maKh, StringComparison.OrdinalIgnoreCase))
                return Forbid();

            return Ok(await _danhGiaService.TheoKhachHangAsync(maKh));
        }

        // GET: api/DanhGia/DaDanhGia/{maKhachHang} - Danh sách mã đơn hàng mà chính khách đã đánh giá
        [HttpGet("DaDanhGia/{maKhachHang}")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetDonHangDaDanhGia(string maKhachHang)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh) || !string.Equals(maKhachHang, maKh, StringComparison.OrdinalIgnoreCase))
                return Forbid();

            return Ok(await _danhGiaService.DonHangDaDanhGiaAsync(maKh));
        }

        // GET: api/DanhGia/KiemTraDonHang/{maHoaDon} - Kiểm tra đơn hàng của chính khách đã có đánh giá chưa
        [HttpGet("KiemTraDonHang/{maHoaDon}")]
        [Authorize(Roles = VaiTroToken.KhachHang + "," + VaiTroToken.NhanVien)]
        public async Task<IActionResult> KiemTraDonHang(string maHoaDon)
        {
            bool laNhanVien = User.IsInRole(VaiTroToken.NhanVien);
            var maNguoiDung = User.MaNguoiDung();
            if (laNhanVien)
            {
                var quyen = await _kiemTraQuyen.LayTrangThaiVaQuyenAsync(maNguoiDung);
                if (!quyen.CoQuyen(MaQuyen.CrmReview, MaQuyen.OrderView, MaQuyen.CrmCustomer)) return Forbid();
            }

            return this.ToActionResult(await _danhGiaService.KiemTraDonHangAsync(maHoaDon, laNhanVien, maNguoiDung));
        }

        // GET: api/DanhGia/DonHang/{maHoaDon} - Lấy chi tiết đánh giá của 1 đơn hàng thuộc chính khách (hoặc nhân viên có quyền)
        [HttpGet("DonHang/{maHoaDon}")]
        [Authorize(Roles = VaiTroToken.KhachHang + "," + VaiTroToken.NhanVien)]
        public async Task<IActionResult> GetOrderReviewDetail(string maHoaDon)
        {
            bool laNhanVien = User.IsInRole(VaiTroToken.NhanVien);
            var maNguoiDung = User.MaNguoiDung();
            if (laNhanVien)
            {
                var quyen = await _kiemTraQuyen.LayTrangThaiVaQuyenAsync(maNguoiDung);
                if (!quyen.CoQuyen(MaQuyen.CrmReview, MaQuyen.OrderView, MaQuyen.CrmCustomer)) return Forbid();
            }

            return this.ToActionResult(await _danhGiaService.ChiTietDonHangAsync(maHoaDon, laNhanVien, maNguoiDung));
        }

        // POST: api/DanhGia/DonHang - Gửi đánh giá toàn bộ đơn hàng (chuẩn Master-Detail), danh tính lấy từ JWT
        [HttpPost("DonHang")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> CreateOrderReviewBatch(OrderReviewBatchRequest request)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh)) return Forbid();

            // Bỏ qua MaKhachHang từ body, luôn gắn đúng mã khách từ token để chống mạo danh
            request.MaKhachHang = maKh;
            return this.ToActionResult(await _danhGiaService.GuiDanhGiaAsync(request));
        }

        // PUT: api/DanhGia/DonHang - Chỉnh sửa đánh giá của đơn hàng (Master & Detail), danh tính lấy từ JWT
        [HttpPut("DonHang")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> UpdateOrderReviewBatch(UpdateOrderReviewRequest request)
        {
            var maKh = User.MaNguoiDung();
            if (string.IsNullOrWhiteSpace(maKh)) return Forbid();

            request.MaKhachHang = maKh;
            return this.ToActionResult(await _danhGiaService.CapNhatDanhGiaAsync(request));
        }
    }
}
