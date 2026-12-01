using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using RestaurantCRM.AdminApp.Models;

namespace RestaurantCRM.AdminApp.Services {
    public class KhoService {
        private readonly HttpClient _httpClient;
        public KhoService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<List<TonKhoDto>> GetTonKhoAsync() {
            try {
                return await _httpClient.GetFromJsonAsync<List<TonKhoDto>>("api/AdminKho") ?? new List<TonKhoDto>();
            } catch {
                return new List<TonKhoDto>();
            }
        }

        /// <summary>Kiểm kê: đưa tồn theo sổ về đúng số đếm thực tế.</summary>
        public Task<(bool Success, string Message)> KiemKeAsync(KiemKeRequestDto request) {
            return PostAsync("api/AdminKho/KiemKe", request, "Đã ghi nhận kiểm kê.");
        }

        /// <summary>Thẻ kho: lịch sử biến động của 1 nguyên liệu (null nếu lỗi).</summary>
        public async Task<TheKhoDto> GetTheKhoAsync(string maNguyenLieu, DateTime? tuNgay = null, DateTime? denNgay = null) {
            try {
                var url = $"api/AdminKho/TheKho/{Uri.EscapeDataString(maNguyenLieu)}";
                var q = new List<string>();
                if (tuNgay.HasValue) q.Add("tuNgay=" + tuNgay.Value.ToString("yyyy-MM-dd"));
                if (denNgay.HasValue) q.Add("denNgay=" + denNgay.Value.ToString("yyyy-MM-dd"));
                if (q.Count > 0) url += "?" + string.Join("&", q);
                return await _httpClient.GetFromJsonAsync<TheKhoDto>(url);
            } catch {
                return null;
            }
        }

        /// <summary>Đối soát: tồn kho có khớp tổng sổ kho không (null nếu lỗi kết nối).</summary>
        public async Task<DoiSoatDto> DoiSoatAsync() {
            try {
                return await _httpClient.GetFromJsonAsync<DoiSoatDto>("api/AdminKho/DoiSoat");
            } catch {
                return null;
            }
        }

        private async Task<(bool Success, string Message)> PostAsync<T>(string url, T body, string okMessage) {
            try {
                var response = await _httpClient.PostAsJsonAsync(url, body);
                if (response.IsSuccessStatusCode) return (true, okMessage);
                var err = await response.Content.ReadAsStringAsync();
                return (false, string.IsNullOrWhiteSpace(err) ? "Thao tác thất bại." : err.Trim('"', '\r', '\n'));
            } catch (Exception ex) {
                return (false, "Lỗi kết nối API: " + ex.Message);
            }
        }
    }
}
