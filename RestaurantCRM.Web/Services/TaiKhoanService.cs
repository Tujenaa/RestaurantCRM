using System.Text;
using System.Text.Json;

namespace RestaurantCRM.Web.Services;

/// <summary>
/// Gọi API tài khoản khách hàng (api/KhachHang): đăng nhập, đăng ký, thông tin, đổi mật khẩu, địa chỉ.
/// Lỗi kết nối (HttpRequestException) và dữ liệu sai định dạng (JsonException) được ném ra để controller
/// hiển thị thông báo phù hợp; API trả lỗi thì trả về nội dung lỗi thô của API.
/// </summary>
public class TaiKhoanService(IHttpClientFactory factory)
{
    private static readonly JsonSerializerOptions DocJson = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Thông tin khách hiện có trên hệ thống.</summary>
    public sealed class ThongTinKhachHang
    {
        public string? HoTen { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string? GioiTinh { get; set; }
        /// <summary>Ngày sinh dạng chuỗi như API trả (yyyy-MM-dd).</summary>
        public string? NgaySinh { get; set; }
        public string? DiaChi { get; set; }
    }

    public sealed class KetQuaDangNhap
    {
        /// <summary>API chấp nhận đăng nhập.</summary>
        public bool ThanhCong { get; init; }
        /// <summary>Đăng nhập được nhưng API trả thiếu token / thông tin khách.</summary>
        public bool ThieuThongTin { get; init; }
        /// <summary>Nội dung lỗi thô của API khi không thành công.</summary>
        public string? Loi { get; init; }
        public string Token { get; init; } = "";
        public string MaKhachHang { get; init; } = "";
        public string HoTen { get; init; } = "";
        /// <summary>null nếu API không trả email dạng chuỗi.</summary>
        public string? Email { get; init; }
        public string? SoDienThoai { get; init; }
        public string? DiaChi { get; init; }
    }

    private HttpClient Client() => factory.CreateClient("ApiClient");

    private static StringContent JsonBody(object payload) =>
        new(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

    private static async Task<(bool Ok, string Loi)> KetQuaAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return (true, "");
        return (false, await response.Content.ReadAsStringAsync());
    }

    /// <summary>Thông tin khách; null nếu API trả lỗi. Lỗi kết nối / JSON được ném ra.</summary>
    public async Task<ThongTinKhachHang?> LayThongTinAsync(string maKhachHang)
    {
        var response = await Client().GetAsync($"/api/KhachHang/ThongTin/{Uri.EscapeDataString(maKhachHang)}");
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ThongTinKhachHang>(json, DocJson);
    }

    public async Task<KetQuaDangNhap> DangNhapAsync(string lienHe, string matKhau)
    {
        var payload = new { EmailOrPhone = lienHe.Trim(), MatKhau = matKhau };
        var response = await Client().PostAsync("/api/KhachHang/DangNhap", JsonBody(payload));

        if (!response.IsSuccessStatusCode)
            return new KetQuaDangNhap { Loi = await response.Content.ReadAsStringAsync() };

        var responseString = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(responseString);
        var result = document.RootElement;

        if (!result.TryGetProperty("token", out var tokenProperty) ||
            !result.TryGetProperty("khachHang", out var khachHang) ||
            !khachHang.TryGetProperty("maKhachHang", out var idProperty) ||
            !khachHang.TryGetProperty("hoTen", out var nameProperty))
        {
            return new KetQuaDangNhap { ThanhCong = true, ThieuThongTin = true };
        }

        static string? ChuoiHoacNull(JsonElement obj, string ten) =>
            obj.TryGetProperty(ten, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() ?? "" : null;

        return new KetQuaDangNhap
        {
            ThanhCong = true,
            Token = tokenProperty.GetString() ?? "",
            MaKhachHang = idProperty.GetString() ?? "",
            HoTen = nameProperty.GetString() ?? "",
            Email = ChuoiHoacNull(khachHang, "email"),
            SoDienThoai = ChuoiHoacNull(khachHang, "soDienThoai"),
            DiaChi = ChuoiHoacNull(khachHang, "diaChi")
        };
    }

    public async Task<(bool Ok, string Loi)> DangKyAsync(string hoTen, string soDienThoai, string? email, string matKhau, DateTime? ngaySinh, string? gioiTinh)
    {
        DateOnly? ns = ngaySinh.HasValue ? DateOnly.FromDateTime(ngaySinh.Value) : null;
        var payload = new
        {
            HoTen = hoTen.Trim(),
            SoDienThoai = soDienThoai.Trim(),
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
            MatKhau = matKhau,
            NgaySinh = ns,
            GioiTinh = string.IsNullOrWhiteSpace(gioiTinh) ? null : gioiTinh.Trim()
        };
        var response = await Client().PostAsync("/api/KhachHang/DangKy", JsonBody(payload));
        return await KetQuaAsync(response);
    }

    /// <summary>Ghi đè thông tin khách (ô null là xóa giá trị đó).</summary>
    public async Task<(bool Ok, string Loi)> CapNhatThongTinAsync(string maKhachHang, string? hoTen, string? soDienThoai, string? email,
        DateTime? ngaySinh, string? gioiTinh, string? diaChi)
    {
        var payload = new
        {
            HoTen = hoTen,
            SoDienThoai = soDienThoai,
            Email = email,
            NgaySinh = ngaySinh.HasValue ? DateOnly.FromDateTime(ngaySinh.Value) : (DateOnly?)null,
            GioiTinh = gioiTinh,
            DiaChi = diaChi
        };
        var response = await Client().PutAsync($"/api/KhachHang/ThongTin/{Uri.EscapeDataString(maKhachHang)}", JsonBody(payload));
        return await KetQuaAsync(response);
    }

    public async Task<(bool Ok, string Loi)> DoiMatKhauAsync(string maKhachHang, string matKhauCu, string matKhauMoi)
    {
        var payload = new { matKhauCu = matKhauCu, matKhauMoi = matKhauMoi };
        var response = await Client().PutAsync($"/api/KhachHang/DoiMatKhau/{Uri.EscapeDataString(maKhachHang)}", JsonBody(payload));
        return await KetQuaAsync(response);
    }

    public async Task<(bool Ok, string Loi)> LuuDiaChiAsync(string maKhachHang, string diaChi)
    {
        var payload = new { DiaChi = diaChi };
        var response = await Client().PutAsync($"/api/KhachHang/DiaChi/{Uri.EscapeDataString(maKhachHang)}", JsonBody(payload));
        return await KetQuaAsync(response);
    }
}
