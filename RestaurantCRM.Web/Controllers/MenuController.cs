using Microsoft.AspNetCore.Mvc;
using RestaurantCRM.Web.Helpers;
using RestaurantCRM.Web.Models;
using RestaurantCRM.Web.Services;

namespace RestaurantCRM.Web.Controllers;

[Route("[controller]")]
public class MenuController : Controller
{
    private readonly MonAnService _monAnService;
    private readonly PhanHoiService _phanHoiService;
    private readonly KhaoSatService _khaoSatService;

    public MenuController(MonAnService monAnService, PhanHoiService phanHoiService, KhaoSatService khaoSatService)
    {
        _monAnService = monAnService;
        _phanHoiService = phanHoiService;
        _khaoSatService = khaoSatService;
    }

    private string? MaKhachHang => HttpContext.Session.GetString("MaKhachHang");

    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index(
        [FromQuery] string? loai = null,
        [FromQuery] string? q = null,
        [FromQuery] string? sort = null,
        [FromQuery] string? mucGia = null,
        [FromQuery] bool khuyenMai = false,
        [FromQuery] int page = 1)
    {
        if (page < 1) page = 1;
        const int pageSize = 8;

        var categories = await _monAnService.GetCategoriesAsync();

        // Server (api/MonAn/Trang) tìm theo quy tắc chung, lọc giá / khuyến mãi, sắp xếp, phân trang và trả kèm điểm đánh giá.
        // Giá trị sort của URL cũ (price_asc, price_desc, name_asc) được API hiểu như gia_asc, gia_desc, ten_asc.
        var trangMon = await _monAnService.GetTrangAsync(loai, q, sort, mucGia, khuyenMai, page, pageSize);
        var pagedDishes = trangMon.Items;
        int totalDishes = trangMon.TongSo;
        int totalPages = trangMon.SoTrang;
        page = trangMon.Trang;

        // Xác định tên danh mục đang chọn (nếu có)
        string? tenLoaiHienTai = null;
        if (!string.IsNullOrWhiteSpace(loai) && loai != "all")
        {
            var matchedCat = categories.FirstOrDefault(c => string.Equals(c.MaLoaiMon, loai, StringComparison.OrdinalIgnoreCase) || string.Equals(c.TenLoaiMon, loai, StringComparison.OrdinalIgnoreCase));
            tenLoaiHienTai = matchedCat?.TenLoaiMon ?? loai;
        }

        var viewModel = new MonAnDanhSachViewModel
        {
            MonAns = pagedDishes,
            DanhSachLoaiMon = categories,
            LoaiDangChon = loai,
            TenLoaiHienTai = tenLoaiHienTai,
            TuKhoa = q,
            SortDangChon = sort,
            MucGiaDangChon = mucGia,
            ChiKhuyenMai = khuyenMai,
            CurrentPage = page,
            PageSize = pageSize,
            TotalDishes = totalDishes,
            TotalPages = totalPages
        };

        return View(viewModel);
    }

    [HttpGet("ChiTiet/{id}")]
    public async Task<IActionResult> ChiTiet(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToAction(nameof(Index));
        }

        var dish = await _monAnService.GetByIdAsync(id);
        if (dish == null)
        {
            TempData["ThongBao"] = "Không tìm thấy món ăn yêu cầu.";
            return RedirectToAction(nameof(Index));
        }

        // Lấy danh sách đánh giá thực tế và số sao trung bình của món
        var reviews = await _phanHoiService.GetByMonAnAsync(id);
        var summary = PhanHoiService.TinhTomTatDiem(reviews);
        dish.DiemDanhGiaTrungBinh = summary.AverageRating;
        dish.SoLuongDanhGia = summary.ReviewCount;

        // Món cùng loại (đã kèm điểm đánh giá – một lời gọi api/MonAn/Trang); lấy 5 để còn 4 sau khi bỏ món đang xem
        var related = await _monAnService.GetTrangAsync(dish.MaLoaiMon, null, null, null, false, 1, 5);
        var filteredRelated = related.Items.Where(d => d.ConHang && !string.Equals(d.MaMon, id, StringComparison.OrdinalIgnoreCase)).Take(4).ToList();

        // Nút ♥: chỉ hiện khi nhà hàng đã có câu "Món yêu thích" trong hồ sơ sở thích
        var yeuThich = new MonYeuThichViewModel();
        try
        {
            yeuThich = await _khaoSatService.GetMonYeuThichAsync(MaKhachHang);
        }
        catch (HttpRequestException)
        {
            // Không lấy được thì ẩn nút ♥, trang món vẫn hiển thị bình thường
        }

        var viewModel = new MonAnChiTietViewModel
        {
            MonAn = dish,
            MonLienQuan = filteredRelated,
            DanhGias = reviews,
            CoNutYeuThich = yeuThich.CoMonYeuThich,
            DaYeuThich = yeuThich.MaMons.Contains(dish.MaMon, StringComparer.OrdinalIgnoreCase),
            DaDangNhap = !string.IsNullOrEmpty(MaKhachHang)
        };

        return View(viewModel);
    }

    // POST: /Menu/YeuThich/{maMon} (AJAX) - Bật / tắt ♥ món. Chưa đăng nhập: 401 kèm đường dẫn đăng nhập.
    [HttpPost("YeuThich/{maMon}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> YeuThich(string maMon, [FromForm] bool yeuThich)
    {
        var maKh = MaKhachHang;
        if (string.IsNullOrEmpty(maKh))
        {
            var quayLai = Url.Action(nameof(ChiTiet), new { id = maMon });
            return StatusCode(401, new { dangNhapUrl = Url.Action("DangNhap", "TaiKhoan", new { returnUrl = quayLai }) });
        }

        try
        {
            var (ok, message) = await _khaoSatService.DatMonYeuThichAsync(maKh, maMon, yeuThich);
            if (!ok && TaiKhoanBiKhoaHelper.LaTaiKhoanBiKhoa(message))
            {
                HttpContext.Session.Clear();
                TempData["ThongBao"] = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ nhà hàng để được hỗ trợ.";
                return StatusCode(401, new { dangNhapUrl = Url.Action("DangNhap", "TaiKhoan") });
            }
            return ok ? Ok(new { yeuThich, message }) : BadRequest(new { message });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { message = "Không kết nối được đến máy chủ API." });
        }
    }

    [HttpGet("QuickView/{id}")]
    public async Task<IActionResult> QuickView(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest();
        }

        var dish = await _monAnService.GetByIdAsync(id);
        if (dish == null)
        {
            return NotFound();
        }

        var summary = await _phanHoiService.GetDishRatingSummaryAsync(id);
        dish.DiemDanhGiaTrungBinh = summary.AverageRating;
        dish.SoLuongDanhGia = summary.ReviewCount;

        return PartialView("_MonAnQuickView", dish);
    }
}
