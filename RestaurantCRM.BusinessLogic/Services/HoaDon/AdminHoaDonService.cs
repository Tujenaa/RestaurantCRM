using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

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
        private readonly IHoaDonRepository _hoaDon;
        private readonly IUnitOfWork _uow;
        private readonly IKhoService _khoService;

        public AdminHoaDonService(IHoaDonRepository hoaDon, IUnitOfWork uow, IKhoService khoService)
        {
            _hoaDon = hoaDon;
            _uow = uow;
            _khoService = khoService;
        }

        // GET: api/AdminHoaDon - Lấy toàn bộ danh sách đơn hàng
        public async Task<List<HoaDonQuanTriDto>> DanhSachAsync()
        {
            var hoaDons = await _hoaDon.DanhSachQuanTriAsync();

            return hoaDons;
        }

        // GET: api/AdminHoaDon/{id} - Lấy chi tiết đơn hàng
        public async Task<KetQua<HoaDonQuanTriChiTietDto>> ChiTietAsync(string id)
        {
            var hoaDon = await _hoaDon.LayChiTietQuanTriAsync(id);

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
                ChiTiet = hoaDon.ChiTietHoaDon.Select(c =>
                {
                    bool laKmMon = !string.IsNullOrEmpty(c.MaKmsp);
                    bool laKmLoai = !laKmMon && !string.IsNullOrEmpty(c.MaKmLoai);
                    return new ChiTietHoaDonQuanTriDto
                    {
                        MaMon = c.MaMon,
                        TenMon = c.MaMonNavigation?.TenMon ?? c.TenMon,
                        SoLuong = c.SoLuong,
                        DonGiaGoc = c.DonGiaGoc ?? c.DonGiaSauGiam ?? 0,
                        DonGiaSauGiam = c.DonGiaSauGiam,
                        TienGiamMon = c.TienGiamMon ?? Math.Max(0, ((c.DonGiaGoc ?? c.DonGiaSauGiam ?? 0) - (c.DonGiaSauGiam ?? 0)) * (c.SoLuong ?? 1)),
                        ThanhTien = c.ThanhTien ?? ((c.DonGiaSauGiam ?? c.DonGiaGoc ?? 0) * (c.SoLuong ?? 1)),
                        LoaiChietKhau = laKmMon ? "MON" : (laKmLoai ? "LOAI" : null),
                        MaKhuyenMai = laKmMon
                            ? (!string.IsNullOrWhiteSpace(c.MaKmspNavigation?.MaVoucher) ? c.MaKmspNavigation!.MaVoucher : c.MaKmsp)
                            : (laKmLoai
                                ? (!string.IsNullOrWhiteSpace(c.MaKmLoaiNavigation?.MaVoucher) ? c.MaKmLoaiNavigation!.MaVoucher : c.MaKmLoai)
                                : null),
                        TenChuongTrinh = laKmMon
                            ? c.MaKmspNavigation?.MaChuongTrinhNavigation?.TenChuongTrinh
                            : (laKmLoai ? c.MaKmLoaiNavigation?.MaChuongTrinhNavigation?.TenChuongTrinh : null),
                        TenLoaiMonKm = laKmLoai ? c.MaKmLoaiNavigation?.MaLoaiMonNavigation?.TenLoaiMon : null
                    };
                })
            };

            return KetQua.Ok(result);
        }

        // GET: api/AdminHoaDon/{id}/LichSuTrangThai - Xem chi tiết lịch sử cập nhật trạng thái của đơn hàng
        public async Task<List<LichSuTrangThaiDto>> LichSuTrangThaiAsync(string id)
        {
            var lichSu = await _hoaDon.LichSuTrangThaiAsync(id);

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

        /// <summary>Whitelist trạng thái đơn hàng khớp chính xác (không dò chuỗi con, không tự rơi về Pending).</summary>
        private static readonly Dictionary<string, string> StatusWhitelist = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Pending"] = "Pending",         ["Chờ xử lý"] = "Pending",
            ["Confirmed"] = "Confirmed",     ["Đã xác nhận"] = "Confirmed",
            ["Preparing"] = "Preparing",     ["Đang chuẩn bị"] = "Preparing",
            ["Delivering"] = "Delivering",   ["Đang giao"] = "Delivering",
            ["Completed"] = "Completed",     ["Hoàn thành"] = "Completed",
            ["Cancelled"] = "Cancelled",     ["Đã hủy"] = "Cancelled"
        };

        internal static bool TryNormalizeStatus(string? status, out string normalized)
        {
            if (!string.IsNullOrWhiteSpace(status) && StatusWhitelist.TryGetValue(status.Trim(), out var mapped))
            {
                normalized = mapped;
                return true;
            }
            normalized = string.Empty;
            return false;
        }

        // PUT: api/AdminHoaDon/{id}/TrangThai - Cập nhật trạng thái mới cho đơn hàng và lưu log
        public async Task<KetQua<CapNhatTrangThaiHoaDonKetQua>> CapNhatTrangThaiAsync(string id, UpdateOrderStatusRequest request)
        {
            if (request == null || !TryNormalizeStatus(request.TrangThaiMoi, out var newNorm))
            {
                return KetQua.BadRequest("Trạng thái đơn hàng không hợp lệ. Chỉ chấp nhận: Pending, Confirmed, Preparing, Delivering, Completed, Cancelled.");
            }

            var hoaDon = await _hoaDon.LayKemThanhToanAsync(id);

            if (hoaDon == null)
            {
                return KetQua.NotFound("Không tìm thấy đơn hàng.");
            }

            var trangThaiCu = hoaDon.TrangThai ?? "Pending";
            var curNorm = TryNormalizeStatus(trangThaiCu, out var curMapped) ? curMapped : "Pending";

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

            using var transaction = await _uow.BatDauGiaoDichAsync();

            // Khóa đơn rồi so trạng thái mới nhất trong CSDL: 2 người cùng xử lý 1 đơn thì người sau phải tải lại
            var trangThaiMoiNhat = await _khoService.KhoaHoaDonAsync(id);
            var moiNhatNorm = TryNormalizeStatus(trangThaiMoiNhat, out var mn) ? mn : "Pending";
            if (moiNhatNorm != curNorm)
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
                await _hoaDon.NapNhanVienAsync(hoaDon);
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

            _hoaDon.ThemLichSu(lichSu);
            await _uow.LuuAsync();
            await transaction.CommitAsync();
            await _khoService.DongBoSauGiaoDichAsync(); // trạng thái món theo tồn kho (không ném lỗi)

            return KetQua.Ok(new CapNhatTrangThaiHoaDonKetQua { Message = "Cập nhật trạng thái thành công", TrangThai = newNorm, HoanKho = ghiChuKho });
        }
    }
}
