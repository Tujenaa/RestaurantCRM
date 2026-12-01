using System.Collections.Concurrent;
using System.Net.Http.Json;
using System.Text.Json;
using RestaurantCRM.Web.Models;

namespace RestaurantCRM.Web.Services;

public class MonAnService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<MonAnService> _logger;

    // Thread-safe cache (chỉ dùng cho tra cứu nhanh ảnh/tên; thao tác thêm/sửa giỏ luôn gọi GetByIdAsync lấy tồn mới nhất)
    private readonly ConcurrentDictionary<string, MonAnViewModel> _cachedDishes = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, string> _cachedCategoryMap = new(StringComparer.OrdinalIgnoreCase);

    public MonAnService(IHttpClientFactory httpClientFactory, ILogger<MonAnService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<List<LoaiMonItemViewModel>> GetCategoriesAsync()
    {
        var categoryMap = await EnsureCategoriesLoadedAsync();
        var allDishes = await GetAllAsync();

        var result = new List<LoaiMonItemViewModel>
        {
            new() { MaLoaiMon = "all", TenLoaiMon = "Tất cả món", SoLuongMon = allDishes.Count }
        };

        foreach (var kvp in categoryMap)
        {
            var count = allDishes.Count(d => d.MaLoaiMon == kvp.Key || d.LoaiMon == kvp.Value);
            result.Add(new LoaiMonItemViewModel
            {
                MaLoaiMon = kvp.Key,
                TenLoaiMon = kvp.Value,
                SoLuongMon = count
            });
        }

        return result;
    }

    public async Task<List<MonAnViewModel>> GetAllAsync(string? maLoai = null, string? search = null, string? sort = null)
    {
        var categoryMap = await EnsureCategoriesLoadedAsync();

        try
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            string endpoint = "/api/MonAn";

            if (!string.IsNullOrWhiteSpace(maLoai) && maLoai != "all" && maLoai != "Tất cả")
            {
                string targetLoai = maLoai;
                // Nếu maLoai là tên loại, tìm mã loại tương ứng trong categoryMap
                var matched = categoryMap.FirstOrDefault(kvp => string.Equals(kvp.Value, maLoai, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrEmpty(matched.Key))
                {
                    targetLoai = matched.Key;
                }

                if (string.IsNullOrWhiteSpace(search))
                {
                    endpoint = $"/api/MonAn/TheoLoai/{Uri.EscapeDataString(targetLoai)}";
                }
                else
                {
                    endpoint = $"/api/MonAn?maLoai={Uri.EscapeDataString(targetLoai)}&search={Uri.EscapeDataString(search)}";
                }
            }
            else if (!string.IsNullOrWhiteSpace(search))
            {
                endpoint = $"/api/MonAn?search={Uri.EscapeDataString(search)}";
            }
            
            if (!string.IsNullOrWhiteSpace(sort))
            {
                endpoint += endpoint.Contains("?") ? $"&sort={sort}" : $"?sort={sort}";
            }

            var response = await client.GetAsync(endpoint);
            if (response.IsSuccessStatusCode)
            {
                var apiDishes = await response.Content.ReadFromJsonAsync<List<ApiMonAnDto>>();
                if (apiDishes != null)
                {
                    var viewModels = apiDishes
                        .Select(dto => MapToViewModel(dto, categoryMap))
                        .Where(d => d.ConHang)
                        .ToList();

                    if (string.IsNullOrWhiteSpace(maLoai) && string.IsNullOrWhiteSpace(search))
                    {
                        _cachedDishes.Clear();
                        foreach (var vm in viewModels)
                            _cachedDishes[vm.MaMon] = vm;
                    }
                    else
                    {
                        foreach (var vm in viewModels)
                            _cachedDishes[vm.MaMon] = vm;
                    }

                    return viewModels;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể kết nối đến API MonAn.");
        }

        return new List<MonAnViewModel>();
    }

    public async Task<MonAnViewModel?> GetByIdAsync(string id)
    {
        var categoryMap = await EnsureCategoriesLoadedAsync();

        try
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.GetAsync($"/api/MonAn/{Uri.EscapeDataString(id)}");
            if (response.IsSuccessStatusCode)
            {
                var apiDish = await response.Content.ReadFromJsonAsync<ApiMonAnDto>();
                if (apiDish != null)
                {
                    var vm = MapToViewModel(apiDish, categoryMap);
                    if (!string.IsNullOrWhiteSpace(vm.MaMon))
                    {
                        _cachedDishes[vm.MaMon] = vm;
                    }
                    return vm;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Lỗi khi lấy chi tiết món từ API.");
        }

        return null;
    }

    private async Task<Dictionary<string, string>> EnsureCategoriesLoadedAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.GetAsync("/api/LoaiMon");
            if (response.IsSuccessStatusCode)
            {
                var apiCategories = await response.Content.ReadFromJsonAsync<List<ApiLoaiMonDto>>();
                if (apiCategories != null)
                {
                    var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var c in apiCategories)
                    {
                        if (!string.IsNullOrEmpty(c.MaLoaiMon) && !string.IsNullOrEmpty(c.TenLoaiMon))
                        {
                            map[c.MaLoaiMon] = c.TenLoaiMon;
                        }
                    }
                    _cachedCategoryMap = map;
                    return map;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể kết nối đến API LoaiMon.");
        }

        return _cachedCategoryMap;
    }

    private static MonAnViewModel MapToViewModel(ApiMonAnDto dto, Dictionary<string, string> categoryMap)
    {
        string loaiTen = "Món ăn";
        if (!string.IsNullOrEmpty(dto.MaLoaiMon) && categoryMap.TryGetValue(dto.MaLoaiMon, out var name))
        {
            loaiTen = name;
        }

        string img = dto.DuongDanAnh ?? "";
        if (string.IsNullOrWhiteSpace(img))
        {
            img = "/images/default.jpg";
        }
        else if (!img.StartsWith("/") && !img.StartsWith("http"))
        {
            img = "/images/" + img;
        }

        return new MonAnViewModel
        {
            MaMon = dto.MaMon ?? "",
            MaLoaiMon = dto.MaLoaiMon,
            TenMon = dto.TenMon ?? "",
            LoaiMon = loaiTen,
            MoTa = dto.MoTa ?? "Món ăn thơm ngon, chuẩn bị nóng hổi mỗi ngày từ nhà hàng Lẩu Phố.",
            DuongDanAnh = img,
            DonGia = (decimal)(dto.DonGia ?? 0),
            DonGiaSauGiam = (decimal)(dto.DonGiaSauGiam ?? dto.DonGia ?? 0),
            SoLuong = dto.SoLuong ?? 0,
            TrangThai = dto.TrangThai ?? "InStock",
            DiemDanhGiaTrungBinh = 0,
            SoLuongDanhGia = 0
        };
    }

    public MonAnViewModel? Find(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        if (_cachedDishes.TryGetValue(id, out var item))
        {
            return item;
        }
        item = GetByIdAsync(id).GetAwaiter().GetResult();
        if (item != null && !string.IsNullOrWhiteSpace(item.MaMon))
        {
            _cachedDishes[item.MaMon] = item;
        }
        return item;
    }
}

// Internal DTOs for deserializing API responses safely
internal class ApiMonAnDto
{
    public string? MaMon { get; set; }
    public string? MaLoaiMon { get; set; }
    public string? TenMon { get; set; }
    public string? MoTa { get; set; }
    public string? DuongDanAnh { get; set; }
    public double? DonGia { get; set; }
    public double? DonGiaSauGiam { get; set; }
    public int? SoLuong { get; set; }
    public string? TrangThai { get; set; }
}

internal class ApiLoaiMonDto
{
    public string? MaLoaiMon { get; set; }
    public string? TenLoaiMon { get; set; }
}
