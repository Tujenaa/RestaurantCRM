using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Phiếu nhập: chỉ lập và xem. Lập phiếu là cộng kho; phiếu không sửa / hủy được.
    // Nhập sai thì điều chỉnh tồn bằng kiểm kê (api/AdminKho/KiemKe).
    public class AdminPhieuNhapController : ControllerBase
    {
        /// <summary>Số lượng tối đa 1 dòng (cột DECIMAL(10, 2) và tồn kho cùng kiểu).</summary>
        private const decimal SoLuongToiDa = 1_000_000m;

        private readonly RestaurantCRM.BusinessLogic.Services.IRestaurantService _service;

        public AdminPhieuNhapController(RestaurantCRM.BusinessLogic.Services.IRestaurantService service)
        {
            _service = service;
        }

        // GET: api/AdminPhieuNhap - Lấy danh sách phiếu nhập (chỉ đọc)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var phieuNhaps = await _service.Query<PhieuNhapHang>()
                .AsNoTracking()
                .OrderByDescending(p => p.NgayNhap)
                .Select(p => new
                {
                    p.MaPhieuNhap,
                    p.MaNhaCungCap,
                    TenNhaCungCap = p.MaNhaCungCapNavigation != null ? p.MaNhaCungCapNavigation.TenNhaCungCap : null,
                    p.MaNhanVien,
                    TenNhanVien = p.MaNhanVienNavigation != null ? p.MaNhanVienNavigation.HoTen : (p.MaNhanVien ?? "Không rõ"),
                    p.NgayNhap,
                    p.TongTien,
                    p.GhiChu
                })
                .ToListAsync();

            return Ok(phieuNhaps);
        }

        // GET: api/AdminPhieuNhap/{id} - Lấy chi tiết phiếu nhập
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var phieuNhap = await _service.Query<PhieuNhapHang>()
                .AsNoTracking()
                .Include(p => p.MaNhaCungCapNavigation)
                .Include(p => p.MaNhanVienNavigation)
                .Include(p => p.ChiTietPhieuNhap)
                    .ThenInclude(c => c.MaNguyenLieuNavigation)
                .FirstOrDefaultAsync(p => p.MaPhieuNhap == id);

            if (phieuNhap == null)
            {
                return NotFound("Không tìm thấy phiếu nhập.");
            }

            var result = new
            {
                phieuNhap.MaPhieuNhap,
                phieuNhap.MaNhaCungCap,
                TenNhaCungCap = phieuNhap.MaNhaCungCapNavigation?.TenNhaCungCap,
                phieuNhap.MaNhanVien,
                TenNhanVien = phieuNhap.MaNhanVienNavigation?.HoTen ?? phieuNhap.MaNhanVien ?? "Không rõ",
                phieuNhap.NgayNhap,
                phieuNhap.TongTien,
                phieuNhap.GhiChu,
                ChiTiet =phieuNhap.ChiTietPhieuNhap.OrderBy(c => c.MaChiTiet).Select(c => new
                {
                    c.MaChiTiet,
                    c.MaNguyenLieu,
                    TenNguyenLieu = c.MaNguyenLieuNavigation?.TenNguyenLieu,
                    DonViTinh = c.MaNguyenLieuNavigation?.DonViTinh,
                    c.SoLuong,
                    c.DonGiaNhap,
                    c.ThanhTien,
                    // Tương thích ngược với client cũ
                    MaMon = c.MaNguyenLieu,
                    TenMon = c.MaNguyenLieuNavigation?.TenNguyenLieu
                })
            };

            return Ok(result);
        }

        // POST: api/AdminPhieuNhap - Lập phiếu nhập và cộng tồn kho nguyên liệu (qua sổ kho)
        [HttpPost]
        public async Task<IActionResult> Create(PhieuNhapCreateRequest request)
        {
            if (request == null || request.ChiTiet == null || !request.ChiTiet.Any())
            {
                return BadRequest("Phiếu nhập phải có ít nhất một mặt hàng nguyên liệu.");
            }

            // 1. Kiểm tra toàn bộ dữ liệu trước khi mở transaction, gom mọi lỗi để trả về 1 lần
            var loi = new List<string>();

            var maNhanVien = await KhoService.TimMaNhanVienAsync(_service, request.MaNhanVien);
            if (maNhanVien == null)
            {
                loi.Add(string.IsNullOrWhiteSpace(request.MaNhanVien)
                    ? "Thiếu nhân viên lập phiếu."
                    : $"Không tìm thấy nhân viên '{request.MaNhanVien}'.");
            }

            if (string.IsNullOrWhiteSpace(request.MaNhaCungCap))
            {
                loi.Add("Vui lòng chọn nhà cung cấp.");
            }
            else
            {
                var ncc = await _service.Query<NhaCungCap>().AsNoTracking()
                    .Where(n => n.MaNhaCungCap == request.MaNhaCungCap)
                    .Select(n => new { n.TenNhaCungCap, n.TrangThai })
                    .FirstOrDefaultAsync();
                if (ncc == null)
                    loi.Add($"Không tìm thấy nhà cung cấp '{request.MaNhaCungCap}'.");
                else if (!string.IsNullOrEmpty(ncc.TrangThai) && !string.Equals(ncc.TrangThai, "Active", StringComparison.OrdinalIgnoreCase))
                    loi.Add($"Nhà cung cấp '{ncc.TenNhaCungCap}' đã ngừng hợp tác, không thể lập phiếu nhập.");
            }

            var dsMaNl = request.ChiTiet.Select(c => c.TargetMaNguyenLieu.Trim()).Where(m => m != "").Distinct().ToList();
            var dsNguyenLieu = await _service.Query<NguyenLieu>().AsNoTracking()
                .Where(nl => dsMaNl.Contains(nl.MaNguyenLieu))
                .Select(nl => new { nl.MaNguyenLieu, nl.TenNguyenLieu, nl.TrangThai })
                .ToListAsync();

            int dong = 0;
            foreach (var item in request.ChiTiet)
            {
                dong++;
                var maNl = item.TargetMaNguyenLieu.Trim();
                var nl = dsNguyenLieu.FirstOrDefault(x => string.Equals(x.MaNguyenLieu, maNl, StringComparison.OrdinalIgnoreCase));
                var ten = nl?.TenNguyenLieu ?? maNl;

                if (maNl == "")
                    loi.Add($"Dòng {dong}: chưa chọn nguyên liệu.");
                else if (nl == null)
                    loi.Add($"Dòng {dong}: không tìm thấy nguyên liệu '{maNl}'.");
                else if (string.Equals(nl.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase))
                    loi.Add($"Dòng {dong}: nguyên liệu '{ten}' đã ngừng sử dụng, không nhập kho được.");

                if (item.SoLuong <= 0)
                    loi.Add($"Dòng {dong}: số lượng nhập '{ten}' phải lớn hơn 0.");
                else if (item.SoLuong >= SoLuongToiDa)
                    loi.Add($"Dòng {dong}: số lượng nhập '{ten}' quá lớn.");
                else if (decimal.Truncate(item.SoLuong) != item.SoLuong)
                    loi.Add($"Dòng {dong}: số lượng nhập '{ten}' phải là số nguyên (nhập kho tính chẵn theo kg, thùng, lon...).");

                if (item.DonGiaNhap < 0 || double.IsNaN(item.DonGiaNhap) || double.IsInfinity(item.DonGiaNhap))
                    loi.Add($"Dòng {dong}: đơn giá nhập '{ten}' không hợp lệ.");
            }

            if (loi.Any())
            {
                return BadRequest(string.Join("\n", loi));
            }

            // 2. Lập phiếu + cộng kho trong 1 transaction
            using var transaction = await _service.BeginTransactionAsync();
            try
            {
                var maPN = await RestaurantCRM.BusinessLogic.Services.CodeGenerator.GenerateMaPhieuNhapAsync(_service);

                var phieuNhap = new PhieuNhapHang
                {
                    MaPhieuNhap = maPN,
                    MaNhaCungCap = request.MaNhaCungCap!.Trim(),
                    MaNhanVien = maNhanVien,
                    NgayNhap = DateTime.Now,
                    GhiChu = string.IsNullOrWhiteSpace(request.GhiChu) ? null : request.GhiChu.Trim(),
                    TongTien = 0
                };
                _service.Add(phieuNhap);

                double tongTien = 0;
                int stt = 0;
                var dongNhap = new List<(string MaNl, decimal SoLuong, double DonGia)>();

                foreach (var item in request.ChiTiet)
                {
                    stt++;
                    var maNl = dsNguyenLieu.First(x => string.Equals(x.MaNguyenLieu, item.TargetMaNguyenLieu.Trim(), StringComparison.OrdinalIgnoreCase)).MaNguyenLieu;
                    var thanhTien = Math.Round((double)item.SoLuong * item.DonGiaNhap, 0);
                    tongTien += thanhTien;

                    _service.Add(new ChiTietPhieuNhap
                    {
                        MaChiTiet = $"{maPN}-{stt:D2}",
                        MaPhieuNhap = maPN,
                        MaNguyenLieu = maNl,
                        SoLuong = item.SoLuong,
                        DonGiaNhap = item.DonGiaNhap,
                        ThanhTien = thanhTien
                    });
                    dongNhap.Add((maNl, item.SoLuong, item.DonGiaNhap));
                }

                phieuNhap.TongTien = tongTien;

                // Phiếu + chi tiết phải có trong CSDL trước (sổ kho tham chiếu tới chứng từ này)
                await _service.SaveChangesAsync();

                // Cộng kho theo thứ tự mã nguyên liệu (tránh deadlock với các giao dịch kho khác)
                foreach (var d in dongNhap.OrderBy(d => d.MaNl, StringComparer.Ordinal))
                {
                    var loiNhap = await KhoService.NhapAsync(_service, d.MaNl, d.SoLuong, d.DonGia, maPN, maNhanVien,
                        $"Nhập kho theo phiếu {maPN}");
                    if (loiNhap != null)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(loiNhap);
                    }
                }

                // Tự động mở bán lại các món đang OutOfStock nếu sau khi nhập kho đã đủ định lượng (>= 1 suất)
                var maNlDaNhap = dongNhap.Select(d => d.MaNl).Distinct().ToList();
                var monHetHang = await _service.Query<MonAn>()
                    .AsNoTracking()
                    .Include(m => m.DinhLuong)
                        .ThenInclude(dl => dl.MaNguyenLieuNavigation)
                    .Where(m => m.TrangThai == "OutOfStock" && m.DinhLuong.Any(dl => maNlDaNhap.Contains(dl.MaNguyenLieu)))
                    .ToListAsync();

                var maMonMoBanLai = monHetHang
                    .Where(m => KhoService.TinhSoSuatKhaDung(m.DinhLuong) > 0)
                    .Select(m => m.MaMon)
                    .ToList();

                if (maMonMoBanLai.Count > 0)
                {
                    await _service.Query<MonAn>()
                        .Where(m => maMonMoBanLai.Contains(m.MaMon))
                        .ExecuteUpdateAsync(s => s.SetProperty(m => m.TrangThai, "InStock"));
                }

                await _service.SaveChangesAsync();
                await transaction.CommitAsync();

                return CreatedAtAction(nameof(GetById), new { id = phieuNhap.MaPhieuNhap }, new { message = "Lập phiếu nhập thành công", MaPhieuNhap = phieuNhap.MaPhieuNhap });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, "Lỗi khi lập phiếu nhập: " + ex.Message);
            }
        }
    }
}
