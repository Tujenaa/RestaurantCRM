using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Quản lý đơn hàng phía nhân viên (AdminHoaDonController).</summary>
    public interface IAdminHoaDonService
    {
        /// <summary>AdminHoaDonController.GetAllHoaDons</summary>
        Task<List<HoaDonQuanTriDto>> DanhSachAsync();

        /// <summary>AdminHoaDonController.GetChiTietHoaDon</summary>
        Task<KetQua<HoaDonQuanTriChiTietDto>> ChiTietAsync(string id);

        /// <summary>AdminHoaDonController.GetLichSuTrangThai</summary>
        Task<List<LichSuTrangThaiDto>> LichSuTrangThaiAsync(string id);

        /// <summary>AdminHoaDonController.UpdateTrangThaiHoaDon</summary>
        Task<KetQua<CapNhatTrangThaiHoaDonKetQua>> CapNhatTrangThaiAsync(string id, UpdateOrderStatusRequest request);
    }

    public class AdminHoaDonService : IAdminHoaDonService
    {
        private readonly IRestaurantService _service;
        private readonly IKhoService _khoService;

        public AdminHoaDonService(IRestaurantService service, IKhoService khoService)
        {
            _service = service;
            _khoService = khoService;
        }

        // GET: api/AdminHoaDon - Lấy toàn bộ danh sách đơn hàng
        public async Task<List<HoaDonQuanTriDto>> DanhSachAsync()
        {
            var hoaDons = await _service.Query<HoaDon>()
                .Include(d => d.MaKhachHangNavigation)
                .Include(d => d.MaNhanVienNavigation)
                .Include(d => d.ThanhToan)
                .OrderByDescending(d => d.NgayDat)
                .AsNoTracking()
                .Select(d => new HoaDonQuanTriDto
                {
                    MaHoaDon = d.MaHoaDon,
                    NgayDat = d.NgayDat,
                    MaKhachHang = d.MaKhachHang,
                    TenKhachHang = d.MaKhachHangNavigation != null ? d.MaKhachHangNavigation.HoTen : (!string.IsNullOrEmpty(d.TenKhachHang) ? d.TenKhachHang : "Khách vãng lai"),
                    SoDienThoai = d.MaKhachHangNavigation != null ? (d.MaKhachHangNavigation.SoDienThoai ?? "") : (d.SoDienThoai ?? ""),
                    DiaChiGiao = d.DiaChiGiao ?? "",
                    TrangThai = d.TrangThai,
                    TongTienHang = d.TongTienHang,
                    TongThanhToan = d.TongThanhToan,
                    MaNhanVien = d.MaNhanVien,
                    TenNhanVien = d.MaNhanVienNavigation != null ? d.MaNhanVienNavigation.HoTen : null,
                    PhuongThucThanhToan = d.ThanhToan.OrderByDescending(t => t.NgayThanhToan).Select(t => t.PhuongThuc).FirstOrDefault() ?? "Tiền mặt (Tại quầy)"
                })
                .ToListAsync();

            return hoaDons;
        }

        // GET: api/AdminHoaDon/{id} - Lấy chi tiết đơn hàng
        public async Task<KetQua<HoaDonQuanTriChiTietDto>> ChiTietAsync(string id)
        {
            var hoaDon = await _service.Query<HoaDon>()
                .Include(d => d.MaKhachHangNavigation)
                .Include(d => d.MaNhanVienNavigation)
                .Include(d => d.MaKMDonHangNavigation)
                    .ThenInclude(v => v.MaChuongTrinhNavigation)
                .Include(d => d.ThanhToan)
                .Include(d => d.ChiTietHoaDon)
                    .ThenInclude(c => c.MaMonNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.MaHoaDon == id);

            if (hoaDon == null)
            {
                return KetQua.NotFound("Không tìm thấy đơn hàng.");
            }

            var result = new HoaDonQuanTriChiTietDto
            {
                MaHoaDon = hoaDon.MaHoaDon,
                NgayDat = hoaDon.NgayDat,
                TrangThai = hoaDon.TrangThai,
                DiaChiGiao = hoaDon.DiaChiGiao,
                TongTienHang = hoaDon.TongTienHang,
                TienGiamVoucher = hoaDon.TienGiamVoucher,
                TongThanhToan = hoaDon.TongThanhToan,
                KhachHang = hoaDon.MaKhachHangNavigation != null 
                    ? new KhachHangHoaDonDto { HoTen = hoaDon.MaKhachHangNavigation.HoTen, SoDienThoai = hoaDon.MaKhachHangNavigation.SoDienThoai } 
                    : new KhachHangHoaDonDto { HoTen = !string.IsNullOrEmpty(hoaDon.TenKhachHang) ? hoaDon.TenKhachHang : "Khách vãng lai", SoDienThoai = hoaDon.SoDienThoai ?? "" },
                NhanVienPhuTrach = hoaDon.MaNhanVienNavigation != null ? hoaDon.MaNhanVienNavigation.HoTen : null,
                KhuyenMai = hoaDon.MaKMDonHangNavigation != null
                    ? (!string.IsNullOrWhiteSpace(hoaDon.MaKMDonHangNavigation.MaVoucher)
                        ? $"[{hoaDon.MaKMDonHangNavigation.MaVoucher}] {hoaDon.MaKMDonHangNavigation.MaChuongTrinhNavigation?.TenChuongTrinh}".Trim()
                        : hoaDon.MaKMDonHangNavigation.MaChuongTrinhNavigation?.TenChuongTrinh)
                    : null,
                ThanhToan = hoaDon.ThanhToan.Select(t => new ThanhToanHoaDonDto { PhuongThuc = t.PhuongThuc, NgayThanhToan = t.NgayThanhToan, SoTien = t.SoTien, TrangThai = t.TrangThai }),
                ChiTiet = hoaDon.ChiTietHoaDon.Select(c => new ChiTietHoaDonQuanTriDto
                {
                    MaMon = c.MaMon,
                    TenMon = c.MaMonNavigation?.TenMon ?? c.TenMon,
                    SoLuong = c.SoLuong,
                    DonGiaGoc = c.DonGiaGoc ?? c.DonGiaSauGiam ?? 0,
                    DonGiaSauGiam = c.DonGiaSauGiam,
                    TienGiamMon = c.TienGiamMon ?? Math.Max(0, ((c.DonGiaGoc ?? c.DonGiaSauGiam ?? 0) - (c.DonGiaSauGiam ?? 0)) * (c.SoLuong ?? 1)),
                    ThanhTien = c.ThanhTien ?? ((c.DonGiaSauGiam ?? c.DonGiaGoc ?? 0) * (c.SoLuong ?? 1))
                })
            };

            return KetQua.Ok(result);
        }

        // GET: api/AdminHoaDon/{id}/LichSuTrangThai - Xem chi tiết lịch sử cập nhật trạng thái của đơn hàng
        public async Task<List<LichSuTrangThaiDto>> LichSuTrangThaiAsync(string id)
        {
            var lichSu = await _service.Query<LichSuTrangThai>()
                .Where(l => l.MaHoaDon == id)
                .OrderByDescending(l => l.ThoiGian)
                .Select(l => new LichSuTrangThaiDto
                {
                    MaLichSu = l.MaLichSu,
                    TrangThai = l.TrangThai,
                    ThoiGian = l.ThoiGian,
                    GhiChu = l.GhiChu
                })
                .ToListAsync();

            return lichSu;
        }

        private static readonly Dictionary<string, int> StatusOrder = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Pending", 1 },
            { "Confirmed", 2 },
            { "Preparing", 3 },
            { "Delivering", 4 },
            { "Completed", 5 }
        };

        private static string NormalizeStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "Pending";
            var s = status.Trim().ToLower();
            if (s.Contains("cancel") || s.Contains("hủy")) return "Cancelled";
            if (s.Contains("complete") || s.Contains("hoàn thành")) return "Completed";
            if (s.Contains("deliver") || s.Contains("giao") || s.Contains("shipping")) return "Delivering";
            if (s.Contains("prepar") || s.Contains("chuẩn bị") || s.Contains("processing")) return "Preparing";
            if (s.Contains("confirm") || s.Contains("xác nhận")) return "Confirmed";
            return "Pending";
        }

        // PUT: api/AdminHoaDon/{id}/TrangThai - Cập nhật trạng thái mới cho đơn hàng và lưu log
        public async Task<KetQua<CapNhatTrangThaiHoaDonKetQua>> CapNhatTrangThaiAsync(string id, UpdateOrderStatusRequest request)
        {
            var hoaDon = await _service.Query<HoaDon>()
                .Include(d => d.ThanhToan)
                .FirstOrDefaultAsync(d => d.MaHoaDon == id);

            if (hoaDon == null)
            {
                return KetQua.NotFound("Không tìm thấy đơn hàng.");
            }

            var trangThaiCu = hoaDon.TrangThai ?? "Pending";
            var curNorm = NormalizeStatus(trangThaiCu);
            var newNorm = NormalizeStatus(request.TrangThaiMoi);

            // Kiểm tra trạng thái kết thúc
            if (curNorm == "Completed")
            {
                return KetQua.BadRequest("Đơn hàng đã ở trạng thái 'Completed' (Hoàn thành), không thể cập nhật thêm.");
            }
            if (curNorm == "Cancelled")
            {
                return KetQua.BadRequest("Đơn hàng đã ở trạng thái 'Cancelled' (Đã hủy), không thể cập nhật thêm.");
            }

            // Kiểm tra cập nhật 1 chiều
            if (newNorm != "Cancelled")
            {
                int curStep = StatusOrder.GetValueOrDefault(curNorm, 1);
                int newStep = StatusOrder.GetValueOrDefault(newNorm, 1);

                if (newStep <= curStep)
                {
                    return KetQua.BadRequest($"Trạng thái đơn hàng chỉ được phép cập nhật 1 chiều tiến tới: Pending -> Confirmed -> Preparing -> Delivering -> Completed. Không thể chuyển từ '{curNorm}' về '{newNorm}'.");
                }
            }

            string? maNhanVienXuLy = await _khoService.TimMaNhanVienAsync(request.MaNhanVien);
            if (!string.IsNullOrEmpty(request.MaNhanVien) && maNhanVienXuLy == null)
            {
                return KetQua.BadRequest($"Không tìm thấy nhân viên '{request.MaNhanVien}'.");
            }

            using var transaction = await _service.BeginTransactionAsync();

            // Khóa đơn rồi so trạng thái mới nhất trong CSDL: 2 người cùng xử lý 1 đơn thì người sau phải tải lại
            var trangThaiMoiNhat = await _khoService.KhoaHoaDonAsync(id);
            if (NormalizeStatus(trangThaiMoiNhat) != curNorm)
            {
                await transaction.RollbackAsync();
                return KetQua.Conflict($"Đơn hàng vừa được cập nhật sang '{trangThaiMoiNhat}' bởi người khác. Vui lòng tải lại danh sách.");
            }

            // Hoàn kho khi hủy đơn (theo sổ kho: cộng lại đúng số đã xuất cho đơn này):
            //  * Pending / Confirmed: chưa chế biến → luôn hoàn.
            //  * Preparing / Delivering: nguyên liệu thường đã dùng → chỉ hoàn khi người hủy xác nhận HoanKho = true.
            string? ghiChuKho = null;
            if (newNorm == "Cancelled")
            {
                bool chuaCheBien = curNorm == "Pending" || curNorm == "Confirmed";
                if (chuaCheBien || request.HoanKho == true)
                {
                    await _khoService.HoanTheoHoaDonAsync(id, maNhanVienXuLy,
                        $"Hoàn kho do hủy hóa đơn {id} (trạng thái trước khi hủy: {curNorm})");
                    ghiChuKho = "đã hoàn nguyên liệu về kho";
                }
                else
                {
                    ghiChuKho = "không hoàn kho, nguyên liệu đã chế biến (hao hụt)";
                }
            }

            // Gán nhân viên tiếp nhận đơn (người đầu tiên xác nhận/xử lý đơn)
            if (maNhanVienXuLy != null && string.IsNullOrEmpty(hoaDon.MaNhanVien))
            {
                hoaDon.MaNhanVien = maNhanVienXuLy;
            }

            // Nếu hoàn tất đơn hàng: lưu ngày hoàn tất và đồng bộ thanh toán Pending -> Paid
            if (newNorm == "Completed")
            {
                if (hoaDon.NgayHoanTat == null)
                {
                    hoaDon.NgayHoanTat = DateTime.Now;
                }
                foreach (var tt in hoaDon.ThanhToan)
                {
                    if (string.Equals(tt.TrangThai, "Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        tt.TrangThai = "Paid";
                        tt.NgayThanhToan = DateTime.Now;
                    }
                }
            }
            // Nếu hủy đơn hàng: đồng bộ trạng thái thanh toán (Pending -> Failed, Paid -> Refunded theo CK_THANH_TOAN_trangThai)
            else if (newNorm == "Cancelled")
            {
                foreach (var tt in hoaDon.ThanhToan)
                {
                    if (string.Equals(tt.TrangThai, "Paid", StringComparison.OrdinalIgnoreCase))
                    {
                        tt.TrangThai = "Refunded";
                    }
                    else if (string.Equals(tt.TrangThai, "Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        tt.TrangThai = "Failed";
                    }
                }
            }

            // Cập nhật trạng thái mới
            hoaDon.TrangThai = newNorm;

            // Load tên nhân viên để ghi log chi tiết
            if (hoaDon.MaNhanVienNavigation == null && !string.IsNullOrEmpty(hoaDon.MaNhanVien))
            {
                await _service.LoadReferenceAsync(hoaDon, h => h.MaNhanVienNavigation);
            }

            var tenNv = hoaDon.MaNhanVienNavigation?.HoTen;
            var defaultNote = !string.IsNullOrEmpty(tenNv)
                ? $"Nhân viên '{tenNv}' chuyển trạng thái: {trangThaiCu} -> {newNorm}"
                : $"Chuyển trạng thái: {trangThaiCu} -> {newNorm}";

            var note = !string.IsNullOrWhiteSpace(request.GhiChu)
                ? request.GhiChu
                : defaultNote;
            if (ghiChuKho != null)
            {
                note = $"{note} ({ghiChuKho})";
            }
            if (note.Length > 255) note = note.Substring(0, 255);

            var lichSu = new LichSuTrangThai
            {
                MaLichSu = "LS" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                MaHoaDon = id,
                TrangThai = newNorm,
                ThoiGian = DateTime.Now,
                GhiChu = note
            };

            _service.Add(lichSu);
            await _service.SaveChangesAsync();
            await transaction.CommitAsync();

            return KetQua.Ok(new CapNhatTrangThaiHoaDonKetQua { Message = "Cập nhật trạng thái thành công", TrangThai = newNorm, HoanKho = ghiChuKho });
        }
    }
}
