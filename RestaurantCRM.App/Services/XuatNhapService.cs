using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using RestaurantCRM.AdminApp.Models;

namespace RestaurantCRM.AdminApp.Services
{
    /// <summary>
    /// Gọi API xuất / nhập file. App chỉ gửi dữ liệu và nhận file — việc tạo file Excel/PDF,
    /// kiểm tra và lưu dữ liệu nhập đều do server (tầng nghiệp vụ) đảm nhận.
    /// </summary>
    public class XuatNhapService
    {
        public const string LoaiNguyenLieu = "nguyen-lieu";
        public const string LoaiMonAn = "mon-an";
        public const string LoaiNhaCungCap = "nha-cung-cap";

        private readonly HttpClient _http;

        public XuatNhapService(HttpClient http = null)
        {
            _http = http ?? ApiHttp.Create(TimeSpan.FromMinutes(3));
        }

        public Task<(bool Success, string Message, TepTaiVe File)> XuatExcelAsync(BangDuLieuDto bang)
            => TaiFileAsync(() => _http.PostAsJsonAsync("api/AdminXuatFile/excel", bang), "DuLieu.xlsx");

        public Task<(bool Success, string Message, TepTaiVe File)> XuatPdfAsync(BangDuLieuDto bang)
            => TaiFileAsync(() => _http.PostAsJsonAsync("api/AdminXuatFile/pdf", bang), "DuLieu.pdf");

        public Task<(bool Success, string Message, TepTaiVe File)> HoaDonPdfAsync(string maHoaDon)
            => TaiFileAsync(() => _http.GetAsync("api/AdminHoaDon/" + Uri.EscapeDataString(maHoaDon) + "/pdf"), "HoaDon_" + maHoaDon + ".pdf");

        public Task<(bool Success, string Message, TepTaiVe File)> TaiMauAsync(string loai)
            => TaiFileAsync(() => _http.GetAsync("api/AdminNhapExcel/" + loai + "/mau"), "Mau_nhap_" + loai + ".xlsx");

        public Task<(bool Success, string Message, NhapExcelXemTruocDto Data)> XemTruocAsync(string loai, string duongDan)
            => GuiFileAsync<NhapExcelXemTruocDto>("api/AdminNhapExcel/" + loai + "/xem-truoc", duongDan);

        public Task<(bool Success, string Message, NhapExcelKetQuaDto Data)> NhapAsync(string loai, string duongDan)
            => GuiFileAsync<NhapExcelKetQuaDto>("api/AdminNhapExcel/" + loai, duongDan);

        private static async Task<(bool, string, TepTaiVe)> TaiFileAsync(Func<Task<HttpResponseMessage>> goi, string tenMacDinh)
        {
            try
            {
                using (var res = await goi())
                {
                    if (!res.IsSuccessStatusCode) return (false, await DocLoiAsync(res), null);
                    var bytes = await res.Content.ReadAsByteArrayAsync();
                    var cd = res.Content.Headers.ContentDisposition;
                    var ten = (cd?.FileNameStar ?? cd?.FileName)?.Trim('"');
                    return (true, null, new TepTaiVe { NoiDung = bytes, TenFile = string.IsNullOrWhiteSpace(ten) ? tenMacDinh : ten });
                }
            }
            catch (Exception ex)
            {
                return (false, "Lỗi kết nối API: " + ex.Message, null);
            }
        }

        private async Task<(bool, string, T)> GuiFileAsync<T>(string url, string duongDan) where T : class
        {
            try
            {
                byte[] bytes;
                try { bytes = File.ReadAllBytes(duongDan); }
                catch (IOException) { return (false, "Không đọc được file. Hãy đóng file trong Excel rồi thử lại.", null); }

                using (var form = new MultipartFormDataContent())
                {
                    var content = new ByteArrayContent(bytes);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    form.Add(content, "file", Path.GetFileName(duongDan));
                    using (var res = await _http.PostAsync(url, form))
                    {
                        if (!res.IsSuccessStatusCode) return (false, await DocLoiAsync(res), null);
                        return (true, null, await res.Content.ReadFromJsonAsync<T>());
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, "Lỗi kết nối API: " + ex.Message, null);
            }
        }

        private static async Task<string> DocLoiAsync(HttpResponseMessage res)
        {
            if (res.StatusCode == HttpStatusCode.Forbidden) return "Bạn không có quyền thực hiện chức năng này.";
            if (res.StatusCode == HttpStatusCode.Unauthorized) return "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.";
            var body = (await res.Content.ReadAsStringAsync() ?? "").Trim();
            // Lỗi kiểm tra mô hình của ASP.NET trả JSON ProblemDetails → không hiển thị nguyên văn
            if (body.StartsWith("{")) return "Máy chủ từ chối yêu cầu (" + (int)res.StatusCode + ").";
            body = body.Trim('"', '\r', '\n');
            return string.IsNullOrWhiteSpace(body) ? "Máy chủ trả lỗi " + (int)res.StatusCode + "." : BoThoat(body);
        }

        /// <summary>Chuỗi JSON có ký tự thoát (ạ...) → chữ thường.</summary>
        private static string BoThoat(string s)
        {
            try { return System.Text.RegularExpressions.Regex.Unescape(s); } catch { return s; }
        }
    }
}
