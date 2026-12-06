using Microsoft.AspNetCore.Mvc;
using RestaurantCRM.Web.Models;
using RestaurantCRM.Web.Services;

namespace RestaurantCRM.Web.Controllers;

public class TrangChuController : Controller
{
    private readonly MonAnService _monAnService;

    public TrangChuController(MonAnService monAnService)
    {
        _monAnService = monAnService;
    }

    public async Task<IActionResult> Index(string? loai, string? q, bool menu = false)
    {
        if (menu)
        {
            return RedirectToAction("Index", "Menu", new { loai, q });
        }

        // Một lời gọi api/MonAn/Trang: 6 món nổi bật đã kèm điểm đánh giá (cùng quy tắc tìm với trang Thực đơn)
        var trangMon = await _monAnService.GetTrangAsync(loai, q, null, null, false, 1, 6);
        var categories = await _monAnService.GetCategoriesAsync();
        var monNoiBat = trangMon.Items;
        var all = monNoiBat;

        return View(new MonAnDanhSachViewModel
        {
            MonAns = all,
            MonNoiBat = monNoiBat,
            DanhSachLoaiMon = categories,
            LoaiDangChon = loai,
            TuKhoa = q
        });
    }
}
