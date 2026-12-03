using System.Net.Http.Json;
using System.Text.Json;
using RestaurantCRM.Web.Models;

namespace RestaurantCRM.Web.Services;

public class DonHangService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<DonHangService> _logger;
    private readonly MonAnService _monAnService;

    public DonHangService(IHttpClientFactory httpClientFactory, ILogger<DonHangService> logger, MonAnService monAnService)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _monAnService = monAnService;
    }

    public async Task<(bool Success, string? OrderId, string? ErrorMessage)> CreateOrderAsync(
        DatHangViewModel customer,
        string? maKhachHang,
        string? voucherCode,
        IReadOnlyList<GioHangItemViewModel> items,
        decimal? tongThanhToanDaXem = null)
    {
        if (items == null || items.Count == 0)
        {
            return (false, null, "Giỏ hàng đang trống, vui lòng chọn ít nhất 1 món ăn.");
        }

        if (string.IsNullOrWhiteSpace(maKhachHang))
        {
            return (false, null, "Vui lòng đăng nhập tài khoản trước khi đặt hàng.");
        }

        string customerId = maKhachHang.Trim();
        string diaChi = (customer.DiaChiGiao ?? string.Empty).Trim().Trim(',');
        string tinhThanh = (customer.TinhThanh ?? string.Empty).Trim().Trim(',');
        string address = string.IsNullOrWhiteSpace(tinhThanh) || diaChi.Contains(tinhThanh, StringComparison.OrdinalIgnoreCase)
            ? diaChi
            : $"{diaChi}, {tinhThanh}".Trim().Trim(',');

        var payload = new
        {
            MaKhachHang = customerId,
            TenKhachHang = customer.HoTen,
            SoDienThoai = customer.SoDienThoai,
            DiaChiGiao = address,
            MaKmvoucher = string.IsNullOrWhiteSpace(voucherCode) ? null : voucherCode.Trim(),
            PhuongThucThanhToan = customer.PhuongThucThanhToan,
            TongThanhToanDuKien = (double?)tongThanhToanDaXem,
            Items = items.Select(i => new
            {
                MaMon = i.MaMon,
                SoLuong = i.SoLuong
            }).ToList()
        };

        try
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PostAsJsonAsync("/api/HoaDon", payload);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiOrderCreateResponse>();
                string orderId = result?.MaHoaDon ?? ("DH" + DateTime.Now.ToString("yyMMddHHmmss"));
                return (true, orderId, null);
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("API HoaDon trả về lỗi đặt hàng: {Error}", errorBody);
                return (false, null, string.IsNullOrWhiteSpace(errorBody) ? "Đặt hàng không thành công. Vui lòng thử lại." : errorBody.Trim('"'));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi gọi API HoaDon tạo đơn hàng.");
            return (false, null, "Không thể kết nối đến máy chủ API để tạo đơn hàng. Vui lòng kiểm tra kết nối và thử lại.");
        }
    }

    public async Task<List<DonHangViewModel>> GetOrdersForCustomerAsync(string? maKhachHang, string filter = "all")
    {
        if (string.IsNullOrWhiteSpace(maKhachHang))
        {
            return new List<DonHangViewModel>();
        }

        string customerId = maKhachHang.Trim();

        try
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.GetAsync($"/api/HoaDon/LichSu/{Uri.EscapeDataString(customerId)}");

            if (response.IsSuccessStatusCode)
            {
                var list = await response.Content.ReadFromJsonAsync<List<ApiOrderSummaryDto>>();
                if (list == null || list.Count == 0)
                {
                    return new List<DonHangViewModel>();
                }

                var orders = new List<DonHangViewModel>();

                foreach (var s in list)
                {
                    var detail = await GetOrderDetailAsync(s.MaHoaDon);
                    if (detail != null)
                    {
                        orders.Add(detail);
                    }
                    else
                    {
                        var statusLoc = MapStatusLoc(s.TrangThai);
                        orders.Add(new DonHangViewModel
                        {
                            MaDonHang = s.MaHoaDon,
                            MaKhachHang = customerId,
                            NgayDat = s.NgayDat,
                            TongThanhToan = (decimal)s.TongThanhToan,
                            TrangThai = MapStatusText(s.TrangThai),
                            TrangThaiLoc = statusLoc,
                            BuocHienTai = MapStep(s.TrangThai),
                            TienTrinh = Steps()
                        });
                    }
                }

                                // Cập nhật trạng thái đã đánh giá cho các đơn hàng
                try
                {
                    var revRes = await client.GetAsync($"/api/DanhGia/DaDanhGia/{Uri.EscapeDataString(customerId)}");
                    if (revRes.IsSuccessStatusCode)
                    {
                        var revList = await revRes.Content.ReadFromJsonAsync<List<string>>();
                        if (revList != null && revList.Count > 0)
                        {
                            var revSet = new HashSet<string>(revList, StringComparer.OrdinalIgnoreCase);
                            foreach (var o in orders)
                            {
                                o.DaDanhGia = revSet.Contains(o.MaDonHang);
                            }
                        }
                    }
                }
                catch { }

                return FilterOrders(orders, filter);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Lỗi khi lấy lịch sử đơn hàng từ API cho khách hàng {CustomerId}.", customerId);
        }

        return new List<DonHangViewModel>();
    }

    public async Task<DonHangViewModel?> GetOrderDetailAsync(string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId)) return null;

        try
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.GetAsync($"/api/HoaDon/{Uri.EscapeDataString(orderId)}");

            if (response.IsSuccessStatusCode)
            {
                var dto = await response.Content.ReadFromJsonAsync<ApiOrderDetailDto>();
                if (dto != null)
                {
                    var statusLoc = MapStatusLoc(dto.TrangThai);
                    var result = new DonHangViewModel
                    {
                        MaDonHang = dto.MaHoaDon,
                        NgayDat = dto.NgayDat,
                        DiaChiGiao = dto.DiaChiGiao ?? "",
                        TrangThai = MapStatusText(dto.TrangThai),
                        TrangThaiLoc = statusLoc,
                        TongTienHang = (decimal)dto.TongTienHang,
                        TienGiamVoucher = (decimal)dto.TienGiamVoucher,
                        TongThanhToan = (decimal)dto.TongThanhToan,
                        PhuongThucThanhToan = MapPaymentMethodText(dto.PhuongThucThanhToan),
                        BuocHienTai = MapStep(dto.TrangThai),
                        TienTrinh = Steps(),
                        ChiTiet = (dto.ChiTiet ?? new()).Select(c =>
                        {
                            string img = c.DuongDanAnh ?? "";
                            if (string.IsNullOrWhiteSpace(img))
                            {
                                img = _monAnService.Find(c.MaMon)?.DuongDanAnh ?? "/images/default.jpg";
                            }
                            else if (!img.StartsWith("/") && !img.StartsWith("http"))
                            {
                                img = "/images/" + img;
                            }

                            return new DonHangChiTietViewModel
                            {
                                MaMon = c.MaMon,
                                TenMon = c.TenMon ?? "Món lẩu",
                                DuongDanAnh = img,
                                SoLuong = c.SoLuong,
                                DonGiaGoc = (decimal)c.DonGiaGoc,
                                DonGiaSauGiam = (decimal)c.DonGiaSauGiam,
                                TienGiamMon = (decimal)c.TienGiamMon,
                                ThanhTien = (decimal)c.ThanhTien
                            };
                        }).ToList()
                    };

                    try
                    {
                        var chkRes = await client.GetAsync($"/api/DanhGia/KiemTraDonHang/{Uri.EscapeDataString(orderId)}");
                        if (chkRes.IsSuccessStatusCode)
                        {
                            var chkDto = await chkRes.Content.ReadFromJsonAsync<ApiKiemTraDto>();
                            result.DaDanhGia = chkDto?.daDanhGia ?? false;
                        }
                    }
                    catch { }

                    return result;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Lỗi khi lấy chi tiết đơn hàng #{OrderId} từ API.", orderId);
        }

        return null;
    }

    public async Task<(bool Success, string Message)> CancelOrderAsync(string orderId, string? maKhachHang)
    {
        if (string.IsNullOrWhiteSpace(maKhachHang))
        {
            return (false, "Vui lòng đăng nhập tài khoản để thực hiện hủy đơn.");
        }

        string customerId = maKhachHang.Trim();

        try
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            // API xác định khách qua JWT (ApiTokenHandler), không nhận mã khách qua URL
            var response = await client.PutAsync($"/api/HoaDon/{Uri.EscapeDataString(orderId)}/HuyDon", null);

            if (response.IsSuccessStatusCode)
            {
                return (true, "Hủy đơn hàng thành công. Các món ăn đã được hoàn trả kho phục vụ.");
            }
            else
            {
                var msg = await response.Content.ReadAsStringAsync();
                return (false, string.IsNullOrWhiteSpace(msg) ? "Không thể hủy đơn hàng này." : msg.Trim('"'));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi gọi API hủy đơn hàng #{OrderId}", orderId);
            return (false, "Không thể kết nối đến hệ thống khi hủy đơn.");
        }
    }

    private static List<DonHangViewModel> FilterOrders(IEnumerable<DonHangViewModel> orders, string filter)
    {
        return orders
            .Where(x => filter == "all" || x.TrangThaiLoc == filter)
            .OrderByDescending(x => x.NgayDat)
            .ToList();
    }

    private static string MapPaymentMethodText(string? method)
    {
        if (string.IsNullOrWhiteSpace(method)) return "Thanh toán tiền mặt khi nhận hàng (COD)";
        var m = method.ToLowerInvariant();
        if (m.Contains("online") || m.Contains("transfer") || m.Contains("chuyển khoản") || m.Contains("vietqr") || m.Contains("thẻ"))
        {
            return "Chuyển khoản trực tuyến / VietQR (Đã thanh toán)";
        }
        return "Thanh toán tiền mặt khi nhận hàng (COD)";
    }

    private static string MapStatusLoc(string? status)
    {
        var s = (status ?? "").ToLowerInvariant();
        if (s == "completed" || s.Contains("hoàn tất") || s == "delivered") return "done";
        if (s == "cancelled" || s.Contains("hủy") || s == "rejected") return "cancel";
        return "active";
    }

    private static string MapStatusText(string? status)
    {
        var s = (status ?? "").ToLowerInvariant();
        if (s == "pending") return "Đang chờ xác nhận";
        if (s == "confirmed") return "Đã xác nhận";
        if (s == "preparing") return "Đang chuẩn bị";
        if (s == "shipping" || s == "delivering") return "Đang giao";
        if (s == "completed") return "Đã hoàn tất";
        if (s == "cancelled") return "Đã hủy đơn";
        return status ?? "Đang xử lý";
    }

    private static int MapStep(string? status)
    {
        var s = (status ?? "").ToLowerInvariant();
        if (s == "pending") return 1;
        if (s == "confirmed") return 2;
        if (s == "preparing") return 3;
        if (s == "shipping" || s == "delivering") return 4;
        if (s == "completed") return 5;
        if (s == "cancelled") return 0;
        return 1;
    }

    private static List<string> Steps() => new() { "Đã đặt", "Đã xác nhận", "Đang chuẩn bị", "Đang giao", "Hoàn tất" };
}

internal class ApiOrderCreateResponse
{
    public string? Message { get; set; }
    public string? MaHoaDon { get; set; }
}

internal class ApiOrderSummaryDto
{
    public string MaHoaDon { get; set; } = "";
    public DateTime NgayDat { get; set; }
    public string TrangThai { get; set; } = "";
    public double TongThanhToan { get; set; }
    public int SoMon { get; set; }
}

internal class ApiOrderDetailDto
{
    public string MaHoaDon { get; set; } = "";
    public DateTime NgayDat { get; set; }
    public string TrangThai { get; set; } = "";
    public string? DiaChiGiao { get; set; }
    public double TongTienHang { get; set; }
    public double TienGiamVoucher { get; set; }
    public double TongThanhToan { get; set; }
    public string? PhuongThucThanhToan { get; set; }
    public List<ApiOrderDetailItemDto>? ChiTiet { get; set; }
}

internal class ApiOrderDetailItemDto
{
    public string MaMon { get; set; } = "";
    public string? TenMon { get; set; }
    public string? DuongDanAnh { get; set; }
    public int SoLuong { get; set; }
    public double DonGiaGoc { get; set; }
    public double DonGiaSauGiam { get; set; }
    public double TienGiamMon { get; set; }
    public double ThanhTien { get; set; }
}


internal class ApiKiemTraDto
{
    public string? maHoaDon { get; set; }
    public bool daDanhGia { get; set; }
}
