using Microsoft.AspNetCore.Mvc;
using RestaurantCRM.Web.Models;
using RestaurantCRM.Web.Services;

namespace RestaurantCRM.Web.Controllers;

public class DonHangController : Controller
{
    private readonly DonHangService _donHangService;
    private readonly GioHangService _gioHangService;

    public DonHangController(DonHangService donHangService, GioHangService gioHangService)
    {
        _donHangService = donHangService;
        _gioHangService = gioHangService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string trangThai = "all", string? q = null, string thoiGian = "all")
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập để xem danh sách đơn hàng của bạn.";
            return RedirectToAction("DangNhap", "TaiKhoan");
        }

        var customerId = HttpContext.Session.GetString("MaKhachHang");
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return View(new DonHangDanhSachViewModel
            {
                DonHangs = new List<DonHangViewModel>(),
                TrangThaiDangChon = trangThai,
                TuKhoa = q,
                ThoiGianDangChon = thoiGian
            });
        }
        var orders = await _donHangService.GetOrdersForCustomerAsync(customerId, trangThai);

        if (!string.IsNullOrWhiteSpace(q))
        {
            orders = orders.Where(o =>
            {
                var dishNames = o.ChiTiet != null ? string.Join(" ", o.ChiTiet.Select(c => c.TenMon)) : "";
                return MenuController.MatchesSearch(q, o.MaDonHang, o.DiaChiGiao, o.TrangThai, dishNames);
            }).ToList();
        }

        if (!string.IsNullOrWhiteSpace(thoiGian) && thoiGian != "all")
        {
            DateTime today = DateTime.Today;
            orders = orders.Where(o => thoiGian switch
            {
                "7days" => o.NgayDat.Date >= today.AddDays(-7),
                "30days" => o.NgayDat.Date >= today.AddDays(-30),
                "thisyear" => o.NgayDat.Year == today.Year,
                _ => true
            }).ToList();
        }

        return View(new DonHangDanhSachViewModel
        {
            DonHangs = orders,
            TrangThaiDangChon = trangThai,
            TuKhoa = q,
            ThoiGianDangChon = thoiGian
        });
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(string id)
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập để xem chi tiết đơn hàng.";
            return RedirectToAction("DangNhap", "TaiKhoan");
        }

        if (string.IsNullOrWhiteSpace(id)) return RedirectToAction(nameof(Index));

        var order = await _donHangService.GetOrderDetailAsync(id);
        if (order == null)
        {
            TempData["ThongBao"] = "Không tìm thấy thông tin đơn hàng.";
            return RedirectToAction(nameof(Index));
        }

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HuyDon(string id)
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập để thực hiện thao tác này.";
            return RedirectToAction("DangNhap", "TaiKhoan");
        }

        var customerId = HttpContext.Session.GetString("MaKhachHang");
        if (string.IsNullOrWhiteSpace(customerId))
        {
            TempData["ThongBao"] = "Không tìm thấy thông tin tài khoản khách hàng.";
            return RedirectToAction(nameof(Index));
        }
        var result = await _donHangService.CancelOrderAsync(id, customerId);

        TempData["ThongBao"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MuaLai(string id)
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            TempData["ThongBao"] = "Vui lòng đăng nhập để đặt lại đơn hàng.";
            return RedirectToAction("DangNhap", "TaiKhoan");
        }

        var order = await _donHangService.GetOrderDetailAsync(id);
        if (order is null || order.ChiTiet.Count == 0)
        {
            TempData["ThongBao"] = "Không tìm thấy chi tiết đơn hàng để đặt lại.";
        }
        else
        {
            // Xóa sạch giỏ hàng cũ trước khi nạp món từ đơn trước để giữ nguyên đúng số lượng, không bị cộng dồn tăng thêm
            _gioHangService.Clear(HttpContext.Session);

            foreach (var item in order.ChiTiet)
            {
                await _gioHangService.AddAsync(HttpContext.Session, item.MaMon, item.SoLuong);
            }
            TempData["ThongBao"] = $"Đã tải lại đúng các món từ đơn #{id} vào giỏ hàng.";
        }
        return RedirectToAction("Index", "GioHang");
    }
}
