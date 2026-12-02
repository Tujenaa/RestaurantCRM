using Microsoft.AspNetCore.Mvc;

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

        public DanhGiaController(IDanhGiaService danhGiaService)
        {
            _danhGiaService = danhGiaService;
        }

        // GET: api/DanhGia/MonAn/{maMon} - Lấy danh sách đánh giá của một món ăn
        // Chỉ lấy lượt khách chấm riêng món (có số sao) hoặc có nhận xét món, của đánh giá Hiển thị.
        [HttpGet("MonAn/{maMon}")]
        public async Task<IActionResult> GetDanhGiaByMonAn(string maMon)
        {
            return Ok(await _danhGiaService.TheoMonAsync(maMon));
        }

        // GET: api/DanhGia/KhachHang/{maKhachHang} - Lấy lịch sử đánh giá của riêng một khách hàng.
        // Gồm cả đánh giá bị ẩn (ẩn chỉ để không hiện công khai); HienThi cho Web gắn nhãn "Không hiển thị công khai".
        [HttpGet("KhachHang/{maKhachHang}")]
        public async Task<IActionResult> GetDanhGiaByKhachHang(string maKhachHang)
        {
            return Ok(await _danhGiaService.TheoKhachHangAsync(maKhachHang));
        }

        // GET: api/DanhGia/DaDanhGia/{maKhachHang} - Danh sách mã đơn hàng mà khách đã đánh giá
        [HttpGet("DaDanhGia/{maKhachHang}")]
        public async Task<IActionResult> GetDonHangDaDanhGia(string maKhachHang)
        {
            return Ok(await _danhGiaService.DonHangDaDanhGiaAsync(maKhachHang));
        }

        // GET: api/DanhGia/KiemTraDonHang/{maHoaDon} - Kiểm tra đơn hàng cụ thể đã có đánh giá chưa
        [HttpGet("KiemTraDonHang/{maHoaDon}")]
        public async Task<IActionResult> KiemTraDonHang(string maHoaDon)
        {
            return Ok(await _danhGiaService.KiemTraDonHangAsync(maHoaDon));
        }

        // GET: api/DanhGia/DonHang/{maHoaDon} - Lấy chi tiết toàn bộ đánh giá của 1 đơn hàng (Master & Detail)
        [HttpGet("DonHang/{maHoaDon}")]
        public async Task<IActionResult> GetOrderReviewDetail(string maHoaDon)
        {
            return this.ToActionResult(await _danhGiaService.ChiTietDonHangAsync(maHoaDon));
        }

        // POST: api/DanhGia/DonHang - Gửi đánh giá toàn bộ đơn hàng (chuẩn Master-Detail)
        // Sao chung bắt buộc; chấm từng món là tùy chọn. Mỗi món trong đơn có đúng 1 dòng CHI_TIET_DANH_GIA,
        // món khách không đánh giá  có SoSao = NULL (không lấy sao chung gán cho món).
        [HttpPost("DonHang")]
        public async Task<IActionResult> CreateOrderReviewBatch(OrderReviewBatchRequest request)
        {
            return this.ToActionResult(await _danhGiaService.GuiDanhGiaAsync(request));
        }

        // PUT: api/DanhGia/DonHang - Chỉnh sửa đánh giá của đơn hàng (Master & Detail)
        // Món có trong ChiTietMon → cập nhật theo lựa chọn của khách; món không gửi kèm → không đánh giá  (NULL).
        [HttpPut("DonHang")]
        public async Task<IActionResult> UpdateOrderReviewBatch(UpdateOrderReviewRequest request)
        {
            return this.ToActionResult(await _danhGiaService.CapNhatDanhGiaAsync(request));
        }
    }
}
