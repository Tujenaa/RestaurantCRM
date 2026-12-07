using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ThongKeController : ControllerBase
    {
        private readonly IThongKeService _thongKeService;

        public ThongKeController(IThongKeService thongKeService)
        {
            _thongKeService = thongKeService;
        }

        // GET: api/ThongKe/DoanhThuTheoThang - Lấy dữ liệu vẽ biểu đồ doanh thu theo năm
        [HttpGet("DoanhThuTheoThang")]
        public async Task<IActionResult> GetDoanhThuTheoThang([FromQuery] int nam)
        {
            return Ok(await _thongKeService.DoanhThuTheoThangAsync(nam));
        }

        // GET: api/ThongKe/MonBanChay - Lấy danh sách các món ăn bán chạy nhất
        [HttpGet("MonBanChay")]
        public async Task<IActionResult> GetMonBanChay([FromQuery] int top = 5)
        {
            return Ok(await _thongKeService.MonBanChayAsync(top));
        }

        // GET: api/ThongKe/DashboardMetrics - Lấy tổng hợp số liệu theo thời gian thực cho Dashboard
        [HttpGet("DashboardMetrics")]
        public async Task<IActionResult> GetDashboardMetrics()
        {
            return Ok(await _thongKeService.DashboardMetricsAsync());
        }

        // GET: api/ThongKe/PhanTichKhachHang - Báo cáo phân tích cơ cấu độ tuổi, giới tính và sở thích món ăn
        [HttpGet("PhanTichKhachHang")]
        [YeuCauQuyen(MaQuyen.CrmAnalytics)]
        public async Task<IActionResult> GetPhanTichKhachHang()
        {
            return Ok(await _thongKeService.PhanTichKhachHangAsync());
        }

        // GET: api/ThongKe/BaoCaoDoanhThuTheoQuy - Báo cáo tổng hợp chu kỳ Quý/Năm
        [HttpGet("BaoCaoDoanhThuTheoQuy")]
        [YeuCauQuyen(MaQuyen.ReportView)]
        public async Task<IActionResult> GetBaoCaoDoanhThuTheoQuy([FromQuery] int nam)
        {
            return Ok(await _thongKeService.BaoCaoDoanhThuTheoQuyAsync(nam));
        }

        // GET: api/ThongKe/BaoCaoTongHop?nam=2026&ky=Quy|Thang|Nam - Báo cáo đa kỳ cho Thu-Chi, Món ăn, Nhân viên, Khách hàng
        [HttpGet("BaoCaoTongHop")]
        [YeuCauQuyen(MaQuyen.ReportView)]
        public async Task<IActionResult> GetBaoCaoTongHop([FromQuery] int nam, [FromQuery] string? ky = "Quy")
        {
            return Ok(await _thongKeService.BaoCaoTongHopAsync(nam, ky));
        }
    }
}
