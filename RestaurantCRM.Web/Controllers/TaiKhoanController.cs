using RestaurantCRM.Web.Helpers;
using Microsoft.AspNetCore.Mvc;
using RestaurantCRM.Web.Models;
using RestaurantCRM.Web.Services;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace RestaurantCRM.Web.Controllers;

public class TaiKhoanController : Controller
{
    private readonly TaiKhoanService _taiKhoanService;
    private readonly GioHangService _gioHangService;
    private readonly KhaoSatService _khaoSatService;

    public TaiKhoanController(TaiKhoanService taiKhoanService, GioHangService gioHangService, KhaoSatService khaoSatService)
    {
        _taiKhoanService = taiKhoanService;
        _gioHangService = gioHangService;
        _khaoSatService = khaoSatService;
    }

    [HttpGet]
    public IActionResult DangNhap()
    {
        return View("Login");
    }

    [HttpGet]
    public IActionResult DangKy() => View("Register");

    [HttpGet]
    public async Task<IActionResult> Index(string tab = "profile")
    {
        // Check if user is logged in
        var token = HttpContext.Session.GetString("Token");
        var maKhachHang = HttpContext.Session.GetString("MaKhachHang");
        if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(maKhachHang))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập để xem thông tin tài khoản.";
            return RedirectToAction(nameof(DangNhap));
        }

        ViewBag.Tab = tab;
        var hoTen = HttpContext.Session.GetString("HoTen") ?? "Khách hàng";
        var email = HttpContext.Session.GetString("Email") ?? "";
        var soDienThoai = HttpContext.Session.GetString("SoDienThoai") ?? "";

        var model = new KhachHangViewModel
        {
            HoTen = hoTen,
            SoDienThoai = soDienThoai,
            Email = email,
            GioiTinh = "Không muốn tiết lộ",
            DiaChi = "Chưa cập nhật"
        };

        try
        {
            var thongTin = await _taiKhoanService.LayThongTinAsync(maKhachHang);
            if (thongTin != null)
            {
                if (thongTin.HoTen != null) model.HoTen = thongTin.HoTen;
                if (thongTin.SoDienThoai != null) model.SoDienThoai = thongTin.SoDienThoai;
                model.Email = !string.IsNullOrWhiteSpace(thongTin.Email) ? thongTin.Email : (HttpContext.Session.GetString("Email") ?? "");
                if (!string.IsNullOrWhiteSpace(model.Email)) HttpContext.Session.SetString("Email", model.Email);
                if (thongTin.GioiTinh != null) model.GioiTinh = thongTin.GioiTinh;
                if (DateTime.TryParse(thongTin.NgaySinh, out var dob)) model.NgaySinh = dob;
                if (!string.IsNullOrWhiteSpace(thongTin.DiaChi))
                {
                    model.DiaChi = thongTin.DiaChi;
                    HttpContext.Session.SetString("DiaChiGiaoHang", thongTin.DiaChi);
                }
                if (string.IsNullOrWhiteSpace(model.DiaChi))
                {
                    model.DiaChi = HttpContext.Session.GetString("DiaChiGiaoHang") ?? "";
                }
            }
        }
        catch
        {
            model.DiaChi = HttpContext.Session.GetString("DiaChiGiaoHang") ?? "";
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult DangXuat()
    {
        var customerId = HttpContext.Session.GetString("MaKhachHang");
        if (!string.IsNullOrWhiteSpace(customerId))
        {
            _gioHangService.PreserveCartBeforeLogout(HttpContext.Session, customerId);
        }
        HttpContext.Session.Clear();
        TempData["ThongBao"] = "Đã đăng xuất tài khoản thành công.";
        return RedirectToAction("Index", "TrangChu");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(string lienHe, string matKhau, [FromQuery] string? returnUrl = null)
    {
        if (String.IsNullOrWhiteSpace(lienHe) || String.IsNullOrEmpty(matKhau))
        {
            TempData["ThongBao"] = "Vui lòng nhập email/số điện thoại và mật khẩu.";
            return RedirectToAction(nameof(DangNhap), new { returnUrl });
        }

        try
        {
            var ketQua = await _taiKhoanService.DangNhapAsync(lienHe, matKhau);

            if (ketQua.ThanhCong)
            {
                if (ketQua.ThieuThongTin)
                {
                    TempData["ThongBao"] = "API trả về thông tin đăng nhập không hợp lệ.";
                    return RedirectToAction(nameof(DangNhap), new { returnUrl });
                }

                var customerId = ketQua.MaKhachHang;
                HttpContext.Session.SetString("Token", ketQua.Token);
                HttpContext.Session.SetString("MaKhachHang", customerId);
                HttpContext.Session.SetString("HoTen", ketQua.HoTen);

                if (ketQua.Email != null)
                {
                    HttpContext.Session.SetString("Email", ketQua.Email);
                }
                if (ketQua.SoDienThoai != null)
                {
                    HttpContext.Session.SetString("SoDienThoai", ketQua.SoDienThoai);
                }
                if (!string.IsNullOrWhiteSpace(ketQua.DiaChi))
                {
                    HttpContext.Session.SetString("DiaChiGiaoHang", ketQua.DiaChi);
                }

                // Khôi phục và hợp nhất các món trong giỏ hàng đã lưu của khách hàng
                _gioHangService.RestoreCartOnLogin(HttpContext.Session, customerId);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "TrangChu");
            }

            var error = ketQua.Loi;
            TempData["ThongBao"] = String.IsNullOrWhiteSpace(error)
                ? "Email/số điện thoại hoặc mật khẩu không đúng."
                : error.Trim('"');
            return RedirectToAction(nameof(DangNhap), new { returnUrl });
        }
        catch (HttpRequestException)
        {
            TempData["ThongBao"] = "Không kết nối được API. Hãy chạy RestaurantCRM.API rồi thử lại.";
            return RedirectToAction(nameof(DangNhap), new { returnUrl });
        }
        catch (JsonException)
        {
            TempData["ThongBao"] = "API trả về dữ liệu không hợp lệ.";
            return RedirectToAction(nameof(DangNhap), new { returnUrl });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangKy(string hoTen, string soDienThoai, string? email, string matKhau, DateTime? ngaySinh, string? gioiTinh)
    {
        if (String.IsNullOrWhiteSpace(hoTen) || String.IsNullOrWhiteSpace(soDienThoai) || String.IsNullOrWhiteSpace(matKhau))
        {
            TempData["ThongBao"] = "Vui lòng nhập họ tên, số điện thoại và mật khẩu.";
            return RedirectToAction(nameof(DangKy));
        }

        bool ok;
        string errorResponse;
        try
        {
            (ok, errorResponse) = await _taiKhoanService.DangKyAsync(hoTen, soDienThoai, email, matKhau, ngaySinh, gioiTinh);
        }
        catch (HttpRequestException)
        {
            TempData["ThongBao"] = "Không kết nối được API. Hãy đảm bảo RestaurantCRM.API đang chạy rồi thử lại.";
            return RedirectToAction(nameof(DangKy));
        }

        if (ok)
        {
            // Đăng nhập xong sẽ chuyển tới "Sở thích của tôi" (có nút "Để sau", không bắt buộc)
            TempData["ThongBao"] = "🎉 Tạo tài khoản thành công! Vui lòng đăng nhập bằng số điện thoại/email vừa đăng ký.";
            return RedirectToAction(nameof(DangNhap), new { returnUrl = Url.Action(nameof(SoThich), new { moi = true }) });
        }
        else
        {
            TempData["ThongBao"] = "Đăng ký không thành công: " + (string.IsNullOrWhiteSpace(errorResponse) ? "Vui lòng kiểm tra lại thông tin." : errorResponse.Trim('"'));
            return RedirectToAction(nameof(DangKy));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhat(KhachHangViewModel model)
    {
        var maKhachHang = HttpContext.Session.GetString("MaKhachHang");
        if (string.IsNullOrEmpty(maKhachHang))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập lại.";
            return RedirectToAction(nameof(DangNhap));
        }

        if (!ModelState.IsValid)
        {
            var loi = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));
            TempData["ThongBao"] = "Cập nhật thất bại: " + (loi ?? "Dữ liệu không hợp lệ.");
            return RedirectToAction(nameof(Index), new { tab = "profile" });
        }

        var cleanEmail = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        var cleanSoDienThoai = string.IsNullOrWhiteSpace(model.SoDienThoai) ? null : model.SoDienThoai.Trim();
        var cleanGioiTinh = string.IsNullOrWhiteSpace(model.GioiTinh) ? null : model.GioiTinh.Trim();

        try
        {
            // Gửi đủ các trường; ô nào để trống là xóa giá trị đó (form đã điền sẵn giá trị cũ).
            // Địa chỉ sửa ở form riêng nên lấy từ dữ liệu hiện có của khách trên hệ thống (không lấy từ Session).
            if (cleanEmail == null && cleanSoDienThoai == null)
            {
                TempData["ThongBao"] = "Cập nhật thất bại: Vui lòng nhập ít nhất email hoặc số điện thoại.";
                return RedirectToAction(nameof(Index), new { tab = "profile" });
            }
            TaiKhoanService.ThongTinKhachHang? hienTai;
            try
            {
                hienTai = await _taiKhoanService.LayThongTinAsync(maKhachHang);
            }
            catch (HttpRequestException)
            {
                hienTai = null; // không lấy được thông tin hiện có: vẫn thử gửi cập nhật như trước
            }

            var (ok, err) = await _taiKhoanService.CapNhatThongTinAsync(maKhachHang, model.HoTen?.Trim(), cleanSoDienThoai, cleanEmail,
                model.NgaySinh, cleanGioiTinh, hienTai?.DiaChi);

            if (ok)
            {
                HttpContext.Session.SetString("HoTen", model.HoTen?.Trim() ?? "");
                // Ô trống đã bị xóa trên hệ thống → bỏ khỏi Session
                if (cleanEmail != null) HttpContext.Session.SetString("Email", cleanEmail); else HttpContext.Session.Remove("Email");
                if (cleanSoDienThoai != null) HttpContext.Session.SetString("SoDienThoai", cleanSoDienThoai); else HttpContext.Session.Remove("SoDienThoai");

                TempData["ThongBao"] = "🎉 Cập nhật thông tin thành công!";
            }
            else
            {
                if (TaiKhoanBiKhoaHelper.LaTaiKhoanBiKhoa(err)) return this.DangXuatVaVeDangNhap();
                TempData["ThongBao"] = "Cập nhật thất bại: " + (string.IsNullOrWhiteSpace(err) ? "Lỗi không xác định." : err.Trim('"'));
            }
        }
        catch (HttpRequestException)
        {
            TempData["ThongBao"] = "Không kết nối được đến máy chủ API.";
        }

        return RedirectToAction(nameof(Index), new { tab = "profile" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiMatKhau(string matKhauCu, string matKhauMoi, string? matKhauXacNhan)
    {
        var maKhachHang = HttpContext.Session.GetString("MaKhachHang");
        if (string.IsNullOrEmpty(maKhachHang))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập lại để đổi mật khẩu.";
            return RedirectToAction(nameof(DangNhap));
        }

        if (string.IsNullOrWhiteSpace(matKhauCu))
        {
            TempData["ThongBao"] = "Vui lòng nhập mật khẩu hiện tại.";
            return RedirectToAction(nameof(Index), new { tab = "profile" });
        }

        if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
        {
            TempData["ThongBao"] = "Mật khẩu mới phải có ít nhất 6 ký tự.";
            return RedirectToAction(nameof(Index), new { tab = "profile" });
        }

        if (!string.IsNullOrEmpty(matKhauXacNhan) && matKhauMoi != matKhauXacNhan)
        {
            TempData["ThongBao"] = "Mật khẩu xác nhận không khớp.";
            return RedirectToAction(nameof(Index), new { tab = "profile" });
        }

        try
        {
            var (ok, err) = await _taiKhoanService.DoiMatKhauAsync(maKhachHang, matKhauCu, matKhauMoi);

            if (ok)
            {
                TempData["ThongBao"] = "🎉 Đổi mật khẩu thành công!";
            }
            else
            {
                if (TaiKhoanBiKhoaHelper.LaTaiKhoanBiKhoa(err)) return this.DangXuatVaVeDangNhap();
                TempData["ThongBao"] = "Đổi mật khẩu thất bại: " + (string.IsNullOrWhiteSpace(err) ? "Mật khẩu cũ không chính xác." : err.Trim('"'));
            }
        }
        catch (HttpRequestException)
        {
            TempData["ThongBao"] = "Không kết nối được đến máy chủ API.";
        }

        return RedirectToAction(nameof(Index), new { tab = "profile" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LuuDiaChi(string diaChi)
    {
        var maKhachHang = HttpContext.Session.GetString("MaKhachHang");
        if (string.IsNullOrEmpty(maKhachHang))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập lại.";
            return RedirectToAction(nameof(DangNhap));
        }

        var cleanAddress = (diaChi ?? "").Trim();
        if (cleanAddress.Length == 0)
        {
            TempData["ThongBao"] = "Vui lòng nhập địa chỉ giao hàng.";
            return RedirectToAction(nameof(Index), new { tab = "addresses" });
        }
        if (cleanAddress.Length > 255)
        {
            TempData["ThongBao"] = "Địa chỉ giao hàng tối đa 255 ký tự.";
            return RedirectToAction(nameof(Index), new { tab = "addresses" });
        }

        try
        {
            var (ok, err) = await _taiKhoanService.LuuDiaChiAsync(maKhachHang, cleanAddress);

            if (ok)
            {
                HttpContext.Session.SetString("DiaChiGiaoHang", cleanAddress);
                TempData["ThongBao"] = "🎉 Cập nhật địa chỉ giao hàng thành công!";
            }
            else
            {
                if (TaiKhoanBiKhoaHelper.LaTaiKhoanBiKhoa(err)) return this.DangXuatVaVeDangNhap();
                TempData["ThongBao"] = "Cập nhật địa chỉ thất bại: " + (string.IsNullOrWhiteSpace(err) ? "Lỗi không xác định." : err.Trim('"'));
            }
        }
        catch (HttpRequestException)
        {
            TempData["ThongBao"] = "Không kết nối được đến máy chủ API.";
        }

        return RedirectToAction(nameof(Index), new { tab = "addresses" });
    }

    // GET: /TaiKhoan/SoThich - "Sở thích của tôi"
    [HttpGet]
    public async Task<IActionResult> SoThich(bool moi = false)
    {
        var maKhachHang = HttpContext.Session.GetString("MaKhachHang");
        if (string.IsNullOrEmpty(maKhachHang))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập để khai báo sở thích.";
            return RedirectToAction(nameof(DangNhap), new { returnUrl = Url.Action(nameof(SoThich)) });
        }

        SoThichViewModel model;
        try
        {
            model = await _khaoSatService.GetSoThichAsync(maKhachHang);
        }
        catch (HttpRequestException)
        {
            TempData["ThongBao"] = "Không kết nối được đến máy chủ API.";
            return RedirectToAction(nameof(Index));
        }
        model.KhachMoi = moi;
        return View(model);
    }

    // POST: /TaiKhoan/SoThich - Lưu (ghi đè) hồ sơ sở thích
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SoThich(SoThichFormInput input)
    {
        var maKhachHang = HttpContext.Session.GetString("MaKhachHang");
        if (string.IsNullOrEmpty(maKhachHang))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập lại.";
            return RedirectToAction(nameof(DangNhap));
        }

        try
        {
            var (ok, message) = await _khaoSatService.LuuSoThichAsync(maKhachHang, input ?? new SoThichFormInput());
            if (!ok && TaiKhoanBiKhoaHelper.LaTaiKhoanBiKhoa(message)) return this.DangXuatVaVeDangNhap();
            TempData["ThongBao"] = ok ? "🎉 " + message : "Lưu sở thích thất bại: " + message;
        }
        catch (HttpRequestException)
        {
            TempData["ThongBao"] = "Không kết nối được đến máy chủ API.";
        }
        return RedirectToAction(nameof(SoThich));
    }

}
