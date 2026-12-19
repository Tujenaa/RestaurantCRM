using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using RestaurantCRM.App.Config;
using RestaurantCRM.App.Models;

namespace RestaurantCRM.App.Services {
    public class HoaDonService {
        private readonly HttpClient _httpClient;

        public HoaDonService(HttpClient httpClient = null) {
            _httpClient = httpClient ?? ApiHttp.Create();
        }

        public async Task<List<HoaDonDto>> GetAllAsync() {
            try {
                return await _httpClient.GetFromJsonAsync<List<HoaDonDto>>("api/AdminHoaDon") ?? new List<HoaDonDto>();
            } catch {
                return new List<HoaDonDto>();
            }
        }

        public async Task<HoaDonDetailDto> GetByIdAsync(string id) {
            try {
                return await _httpClient.GetFromJsonAsync<HoaDonDetailDto>($"api/AdminHoaDon/{id}");
            } catch {
                return null;
            }
        }
    
        public async Task<List<LichSuTrangThaiDto>> GetLichSuTrangThaiAsync(string id) {
            try {
                return await _httpClient.GetFromJsonAsync<List<LichSuTrangThaiDto>>($"api/AdminHoaDon/{id}/LichSuTrangThai") ?? new List<LichSuTrangThaiDto>();
            } catch {
                return new List<LichSuTrangThaiDto>();
            }
        }
/// SỬA ĐƠN HÀNG 3
        public async Task<(bool Success, string Message)> UpdateTrangThaiAsync(string id, string trangThaiMoi, string ghiChu = null, string maNhanVien = null, bool? hoanKho = null) {
            try {
                var payload = new UpdateOrderStatusRequestDto {
                    TrangThaiMoi = trangThaiMoi,
                    GhiChu = ghiChu,
                    MaNhanVien = maNhanVien,
                    HoanKho = hoanKho
                };

                var response = await _httpClient.PutAsJsonAsync($"api/AdminHoaDon/{id}/TrangThai", payload);
                if (response.IsSuccessStatusCode) {
                    return (true, "Cập nhật trạng thái đơn hàng thành công!");
                }

                var err = await response.Content.ReadAsStringAsync();
                return (false, string.IsNullOrWhiteSpace(err) ? "Cập nhật trạng thái thất bại." : err.Trim('"', '\r', '\n'));
            } catch (Exception ex) {
                return (false, "Lỗi kết nối API: " + ex.Message);
            }
        }

        public async Task<(bool IsValid, string Message)> KiemTraGioHangAsync(List<CreateOrderItemDto> items) {
            try {
                var payload = new { items = items };
                var response = await _httpClient.PostAsJsonAsync("api/HoaDon/KiemTraGioHang", payload);
                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<CartCheckResponseDto>();
                    if (result != null && !result.HopLe) {
                        return (false, string.IsNullOrWhiteSpace(result.ThongBao)
                            ? "Một số món ăn không đủ nguyên liệu hoặc đã ngừng phục vụ."
                            : result.ThongBao);
                    }
                    return (true, null);
                }
                return (false, "Không thể kiểm tra tồn kho lúc này, vui lòng thử lại sau.");
            } catch (Exception ex) {
                return (false, "Không thể kiểm tra tồn kho lúc này: " + ex.Message);
            }
        }

        /// <summary>Server tính tiền giỏ hàng (ưu đãi món, voucher toàn đơn, chốt giá vốn). Data = null khi lỗi.</summary>
        public async Task<(CartPreviewResponseDto Data, string Error)> TinhTienGioHangAsync(List<CreateOrderItemDto> items, string maKmvoucher) {
            try {
                var payload = new { items = items, maKmvoucher = maKmvoucher };
                var response = await _httpClient.PostAsJsonAsync("api/HoaDon/TinhTienGioHang", payload);
                if (!response.IsSuccessStatusCode) {
                    var err = await response.Content.ReadAsStringAsync();
                    return (null, string.IsNullOrWhiteSpace(err) ? "Không thể tính tiền đơn hàng lúc này, vui lòng thử lại." : err.Trim('"', '\r', '\n'));
                }
                var result = await response.Content.ReadFromJsonAsync<CartPreviewResponseDto>();
                if (result == null) return (null, "Không đọc được kết quả tính tiền từ máy chủ.");
                return (result, null);
            } catch (Exception ex) {
                return (null, "Không thể tính tiền đơn hàng lúc này: " + ex.Message);
            }
        }
/// THÊM ĐƠN HÀNG 2
        public async Task<(bool Success, string Message, CreateOrderResponseDto Data)> CreateOrderAsync(CreateOrderRequestDto request) {
            try {
                var response = await _httpClient.PostAsJsonAsync("api/HoaDon", request);
                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<CreateOrderResponseDto>();
                    return (true, "Tạo đơn hàng thành công!", result);
                }

                var err = await response.Content.ReadAsStringAsync();
                return (false, string.IsNullOrWhiteSpace(err) ? "Tạo đơn hàng thất bại." : err.Trim('"', '\r', '\n'), null);
            } catch (Exception ex) {
                return (false, "Lỗi kết nối API: " + ex.Message, null);
            }
        }
    }
}
