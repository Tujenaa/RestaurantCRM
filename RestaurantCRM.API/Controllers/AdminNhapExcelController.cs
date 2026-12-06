using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    /// <summary>
    /// Nhập danh mục từ file Excel: {loai} = nguyen-lieu | mon-an | nha-cung-cap.
    /// Quyền theo từng loại, giống endpoint thêm mới tương ứng (AdminNguyenLieu / AdminMonAn / AdminNhaCungCap).
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AdminNhapExcelController : ControllerBase
    {
        private const long ToiDaKichThuoc = 5 * 1024 * 1024;

        private static readonly Dictionary<string, string> QuyenTheoLoai = new(StringComparer.OrdinalIgnoreCase)
        {
            [NhapExcelService.LoaiNguyenLieu] = MaQuyen.IngredientView,
            [NhapExcelService.LoaiMonAn] = MaQuyen.MenuView,
            [NhapExcelService.LoaiNhaCungCap] = MaQuyen.IngredientView,
        };

        private readonly INhapExcelService _nhapExcel;
        private readonly IAuthorizationService _auth;

        public AdminNhapExcelController(INhapExcelService nhapExcel, IAuthorizationService auth)
        {
            _nhapExcel = nhapExcel;
            _auth = auth;
        }

        // GET: api/AdminNhapExcel/{loai}/mau - Tải file Excel mẫu
        [HttpGet("{loai}/mau")]
        public async Task<IActionResult> TaiMau(string loai)
        {
            var chan = await KiemTraQuyenAsync(loai);
            if (chan != null) return chan;
            return this.ToFileResult(await _nhapExcel.TaiMauAsync(loai));
        }

        // POST: api/AdminNhapExcel/{loai}/xem-truoc - Đọc thử file, trả từng dòng kèm lỗi (chưa lưu gì)
        [HttpPost("{loai}/xem-truoc")]
        [RequestSizeLimit(ToiDaKichThuoc + 64 * 1024)]
        public async Task<IActionResult> XemTruoc(string loai, IFormFile? file)
        {
            var chan = await KiemTraQuyenAsync(loai) ?? KiemTraFile(file);
            if (chan != null) return chan;
            await using var s = file!.OpenReadStream();
            return this.ToActionResult(await _nhapExcel.XemTruocAsync(loai, s));
        }

        // POST: api/AdminNhapExcel/{loai} - Nhập các dòng hợp lệ trong file
        [HttpPost("{loai}")]
        [RequestSizeLimit(ToiDaKichThuoc + 64 * 1024)]
        public async Task<IActionResult> Nhap(string loai, IFormFile? file)
        {
            var chan = await KiemTraQuyenAsync(loai) ?? KiemTraFile(file);
            if (chan != null) return chan;
            await using var s = file!.OpenReadStream();
            return this.ToActionResult(await _nhapExcel.NhapAsync(loai, s));
        }

        private async Task<IActionResult?> KiemTraQuyenAsync(string loai)
        {
            if (!QuyenTheoLoai.TryGetValue(loai ?? "", out var quyen))
                return NotFound("Loại dữ liệu nhập không hợp lệ.");
            var kq = await _auth.AuthorizeAsync(User, QuyenPolicyProvider.TaoTenPolicy(quyen));
            return kq.Succeeded ? null : Forbid();
        }

        private IActionResult? KiemTraFile(IFormFile? file)
        {
            if (file == null || file.Length == 0) return BadRequest("Vui lòng chọn file Excel.");
            if (file.Length > ToiDaKichThuoc) return BadRequest("File quá lớn (tối đa 5 MB).");
            if (!string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Chỉ nhận file Excel .xlsx.");
            return null;
        }
    }
}
