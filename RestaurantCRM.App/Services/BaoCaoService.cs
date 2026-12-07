using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using RestaurantCRM.App.Config;
using RestaurantCRM.App.Models;

namespace RestaurantCRM.App.Services {
    public class BaoCaoService {
        private readonly HttpClient _httpClient;

        public BaoCaoService(HttpClient httpClient = null) {
            _httpClient = httpClient ?? ApiHttp.Create();
        }

        public async Task<BaoCaoDoanhThuTheoQuyDto> GetBaoCaoDoanhThuTheoQuyAsync(int nam) {
            try {
                var url = $"api/ThongKe/BaoCaoDoanhThuTheoQuy?nam={nam}";
                return await _httpClient.GetFromJsonAsync<BaoCaoDoanhThuTheoQuyDto>(url);
            } catch (Exception ex) {
                System.Diagnostics.Debug.WriteLine("Lỗi gọi API Báo cáo doanh thu theo quý: " + ex.Message);
                return null;
            }
        }

        public async Task<BaoCaoTongHopDto> GetBaoCaoTongHopAsync(int nam, string ky) {
            try {
                string k = string.IsNullOrWhiteSpace(ky) ? "Quy" : ky;
                var url = $"api/ThongKe/BaoCaoTongHop?nam={nam}&ky={Uri.EscapeDataString(k)}";
                return await _httpClient.GetFromJsonAsync<BaoCaoTongHopDto>(url);
            } catch (Exception ex) {
                System.Diagnostics.Debug.WriteLine("Lỗi gọi API Báo cáo tổng hợp: " + ex.Message);
                return null;
            }
        }

        // Các hàm dưới đây ném lỗi khi không gọi được API để màn hình tự quyết cách hiển thị (để trống / "Chưa kết nối API").

        /// <summary>Doanh thu từng tháng trong năm (api/ThongKe/DoanhThuTheoThang).</summary>
        public Task<List<DoanhThuThangDto>> GetDoanhThuTheoThangAsync(int nam) {
            return _httpClient.GetFromJsonAsync<List<DoanhThuThangDto>>("api/ThongKe/DoanhThuTheoThang?nam=" + nam);
        }

        /// <summary>Các món bán chạy nhất (api/ThongKe/MonBanChay).</summary>
        public Task<List<MonBanChayDto>> GetMonBanChayAsync(int top) {
            return _httpClient.GetFromJsonAsync<List<MonBanChayDto>>("api/ThongKe/MonBanChay?top=" + top);
        }

        /// <summary>Phân tích khách hàng: độ tuổi, giới tính, sở thích gọi món (api/ThongKe/PhanTichKhachHang).</summary>
        public Task<PhanTichKhachHangDto> GetPhanTichKhachHangAsync() {
            return _httpClient.GetFromJsonAsync<PhanTichKhachHangDto>("api/ThongKe/PhanTichKhachHang");
        }

        /// <summary>Số liệu thẻ tổng quan trên Dashboard (api/ThongKe/DashboardMetrics).</summary>
        public Task<DashboardMetricsDto> GetDashboardMetricsAsync() {
            return _httpClient.GetFromJsonAsync<DashboardMetricsDto>("api/ThongKe/DashboardMetrics");
        }
    }
}
