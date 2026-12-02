using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Voucher phía khách (KhuyenMaiController).</summary>
    public interface IKhuyenMaiService
    {
        /// <summary>KhuyenMaiController.GetVouchers</summary>
        Task<List<VoucherCongKhaiDto>> DanhSachVoucherAsync();

        /// <summary>KhuyenMaiController.KiemTraVoucher (DuLieu: KiemTraVoucherLoi / KiemTraVoucherHopLe / KiemTraVoucherMonHopLe)</summary>
        Task<KetQua<object>> KiemTraVoucherAsync(string code, double subtotal);
    }

    public class KhuyenMaiService : IKhuyenMaiService
    {
        private readonly IRestaurantService _service;

        public KhuyenMaiService(IRestaurantService service)
        {
            _service = service;
        }

        // GET: api/KhuyenMai/Vouchers - Lấy danh sách Voucher hợp lệ từ cả 3 bảng
        public async Task<List<VoucherCongKhaiDto>> DanhSachVoucherAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            // 1. Voucher toàn đơn hàng
            var vDon = await _service.Query<KmTheoDonHang>()
                .Include(v => v.MaChuongTrinhNavigation)
                .Include(v => v.HoaDon)
                .Where(v => v.MaChuongTrinhNavigation != null
                         
                         && (v.MaVoucher == null || !v.MaVoucher.StartsWith("[DA_HUY]_"))
                         && ((v.PhanTramGiam.HasValue && v.PhanTramGiam > 0) || (v.TienGiam.HasValue && v.TienGiam > 0))
                         && (!v.SoLuongToiThieu.HasValue || v.SoLuongToiThieu <= 0 || v.HoaDon.Count(h => h.TrangThai != "Cancelled") < v.SoLuongToiThieu.Value)
                         && (v.MaChuongTrinhNavigation.NgayBatDau == null || v.MaChuongTrinhNavigation.NgayBatDau <= today)
                         && (v.MaChuongTrinhNavigation.NgayKetThuc == null || v.MaChuongTrinhNavigation.NgayKetThuc >= today))
                .Select(v => new VoucherCongKhaiDto
                {
                    MaKmvoucher = v.MaKMDonHang,
                    MaVoucher = v.MaVoucher,
                    TenChuongTrinh = v.MaChuongTrinhNavigation!.TenChuongTrinh,
                    PhanTramGiam = v.PhanTramGiam,
                    TienGiam = v.TienGiam,
                    GiaTriDonToiThieu = v.GiaTriDonToiThieu,
                    GiamToiDa = v.GiamToiDa,
                    PhamViApDung = "TOAN_DON",
                    MaLoaiMon = (string?)null,
                    TenLoaiMon = (string?)null,
                    MaMon = (string?)null,
                    TenMon = (string?)null,
                    SoLuongToiThieu = v.SoLuongToiThieu,
                    NgayBatDau = v.MaChuongTrinhNavigation.NgayBatDau,
                    NgayKetThuc = v.MaChuongTrinhNavigation.NgayKetThuc,
                    MaChuongTrinh = v.MaChuongTrinh,
                    TrangThai = "Đang áp dụng",
                    HinhThuc = v.PhanTramGiam.HasValue ? "Giảm " + v.PhanTramGiam.Value + "%" : "Giảm " + (v.TienGiam ?? 0) + " đ"
                })
                .ToListAsync();

            // 2. Voucher theo loại món
            var vLoai = await _service.Query<KmTheoLoai>()
                .Include(v => v.MaChuongTrinhNavigation)
                .Include(v => v.MaLoaiMonNavigation)
                .Include(v => v.ChiTietHoaDon)
                .Where(v => v.MaChuongTrinhNavigation != null
                         
                         && (v.MaVoucher == null || !v.MaVoucher.StartsWith("[DA_HUY]_"))
                         && ((v.PhanTramGiam.HasValue && v.PhanTramGiam > 0) || (v.TienGiam.HasValue && v.TienGiam > 0))
                         && (!v.SoLuongToiThieu.HasValue || v.SoLuongToiThieu <= 0 || v.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0) < v.SoLuongToiThieu.Value)
                         && (v.MaChuongTrinhNavigation.NgayBatDau == null || v.MaChuongTrinhNavigation.NgayBatDau <= today)
                         && (v.MaChuongTrinhNavigation.NgayKetThuc == null || v.MaChuongTrinhNavigation.NgayKetThuc >= today))
                .Select(v => new VoucherCongKhaiDto
                {
                    MaKmvoucher = v.MaKMLoai,
                    MaVoucher = v.MaVoucher,
                    TenChuongTrinh = v.MaChuongTrinhNavigation.TenChuongTrinh,
                    PhanTramGiam = v.PhanTramGiam,
                    TienGiam = v.TienGiam,
                    GiaTriDonToiThieu = v.GiaTriDonToiThieu,
                    GiamToiDa = v.GiamToiDa,
                    PhamViApDung = "THEO_LOAI",
                    MaLoaiMon = v.MaLoaiMon,
                    TenLoaiMon = v.MaLoaiMonNavigation != null ? v.MaLoaiMonNavigation.TenLoaiMon : null,
                    MaMon = (string?)null,
                    TenMon = (string?)null,
                    SoLuongToiThieu = v.SoLuongToiThieu,
                    NgayBatDau = v.MaChuongTrinhNavigation.NgayBatDau,
                    NgayKetThuc = v.MaChuongTrinhNavigation.NgayKetThuc,
                    MaChuongTrinh = v.MaChuongTrinh,
                    TrangThai = "Đang áp dụng",
                    HinhThuc = v.PhanTramGiam.HasValue ? "Giảm " + v.PhanTramGiam.Value + "%" : "Giảm " + (v.TienGiam ?? 0) + " đ"
                })
                .ToListAsync();

            // 3. Voucher theo món ăn
            var vMon = await _service.Query<KmTheoSp>()
                .Include(v => v.MaChuongTrinhNavigation)
                .Include(v => v.MaMonNavigation)
                .Include(v => v.ChiTietHoaDon)
                .Where(v => v.MaChuongTrinhNavigation != null
                         && !string.IsNullOrEmpty(v.MaVoucher)
                         
                         && !v.MaVoucher.StartsWith("[DA_HUY]_")
                         && ((v.PhanTramGiam.HasValue && v.PhanTramGiam > 0) || (v.TienGiam.HasValue && v.TienGiam > 0))
                         && (!v.SoLuongToiThieu.HasValue || v.SoLuongToiThieu <= 0 || v.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0) < v.SoLuongToiThieu.Value)
                         && (v.MaChuongTrinhNavigation.NgayBatDau == null || v.MaChuongTrinhNavigation.NgayBatDau <= today)
                         && (v.MaChuongTrinhNavigation.NgayKetThuc == null || v.MaChuongTrinhNavigation.NgayKetThuc >= today))
                .Select(v => new VoucherCongKhaiDto
                {
                    MaKmvoucher = v.MaKmsp,
                    MaVoucher = v.MaVoucher,
                    TenChuongTrinh = v.MaChuongTrinhNavigation.TenChuongTrinh,
                    PhanTramGiam = v.PhanTramGiam,
                    TienGiam = v.TienGiam,
                    GiaTriDonToiThieu = (double?)null,
                    GiamToiDa = v.GiamToiDa,
                    PhamViApDung = "THEO_MON",
                    MaLoaiMon = (string?)null,
                    TenLoaiMon = (string?)null,
                    MaMon = v.MaMon,
                    TenMon = v.MaMonNavigation != null ? v.MaMonNavigation.TenMon : null,
                    SoLuongToiThieu = v.SoLuongToiThieu,
                    NgayBatDau = v.MaChuongTrinhNavigation.NgayBatDau,
                    NgayKetThuc = v.MaChuongTrinhNavigation.NgayKetThuc,
                    MaChuongTrinh = v.MaChuongTrinh,
                    TrangThai = "Đang áp dụng",
                    HinhThuc = v.PhanTramGiam.HasValue ? "Giảm " + v.PhanTramGiam.Value + "%" : "Giảm " + (v.TienGiam ?? 0) + " đ"
                })
                .ToListAsync();

            var all = vDon.Concat(vLoai).Concat(vMon).ToList();
            return all;
        }

        // GET: api/KhuyenMai/KiemTraVoucher?code=...&subtotal=...
        public async Task<KetQua<object>> KiemTraVoucherAsync(string code, double subtotal)
        {
            if (string.IsNullOrWhiteSpace(code))
                return KetQua.BadRequest(new KiemTraVoucherLoi { Valid = false, Message = "Vui lòng nhập mã giảm giá." });

            var today = DateOnly.FromDateTime(DateTime.Now);
            var searchCode = code.Trim().ToUpper();

            // 1. Tìm trong KM_THEO_DON_HANG
            var vDon = await _service.Query<KmTheoDonHang>()
                .Include(v => v.MaChuongTrinhNavigation)
                .FirstOrDefaultAsync(v => v.MaVoucher == searchCode || v.MaKMDonHang == searchCode);

            if (vDon != null)
            {
                var ct = vDon.MaChuongTrinhNavigation;
                if (ct == null) return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Chương trình khuyến mãi không tồn tại." });
                if (vDon.MaVoucher != null && vDon.MaVoucher.StartsWith("[DA_HUY]_"))
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã bị ẩn hoặc hủy áp dụng." });

                if (vDon.SoLuongToiThieu.HasValue && vDon.SoLuongToiThieu.Value > 0)
                {
                    var maKmDon = vDon.MaKMDonHang;
                    int daDung = await _service.Query<HoaDon>()
                        .CountAsync(h => h.MaKMDonHang == maKmDon && h.TrangThai != "Cancelled");

                    if (daDung >= vDon.SoLuongToiThieu.Value)
                        return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã hết lượt sử dụng." });
                }

                if ((!vDon.PhanTramGiam.HasValue || vDon.PhanTramGiam <= 0) && (!vDon.TienGiam.HasValue || vDon.TienGiam <= 0))
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Voucher không còn hiệu lực giảm giá." });

                if (ct.NgayBatDau.HasValue && today < ct.NgayBatDau.Value)
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Chương trình khuyến mãi chưa bắt đầu." });

                if (ct.NgayKetThuc.HasValue && today > ct.NgayKetThuc.Value)
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher đã hết hạn sử dụng." });

                if (vDon.GiaTriDonToiThieu.HasValue && subtotal < vDon.GiaTriDonToiThieu.Value)
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = $"Mã này chỉ áp dụng cho đơn hàng từ {vDon.GiaTriDonToiThieu.Value:N0} đ trở lên." });

                double discount = 0;
                if (vDon.PhanTramGiam.HasValue && vDon.PhanTramGiam.Value > 0)
                {
                    discount = subtotal * vDon.PhanTramGiam.Value / 100.0;
                    if (vDon.GiamToiDa.HasValue && vDon.GiamToiDa.Value > 0 && discount > vDon.GiamToiDa.Value)
                        discount = vDon.GiamToiDa.Value;
                }
                else if (vDon.TienGiam.HasValue && vDon.TienGiam.Value > 0)
                {
                    discount = Math.Min(subtotal, vDon.TienGiam.Value);
                }

                return KetQua.Ok<object>(new KiemTraVoucherHopLe
                {
                    Valid = true,
                    MaVoucher = vDon.MaVoucher,
                    MaKmvoucher = vDon.MaKMDonHang,
                    TenChuongTrinh = ct.TenChuongTrinh,
                    PhanTramGiam = vDon.PhanTramGiam,
                    TienGiam = vDon.TienGiam,
                    GiaTriDonToiThieu = vDon.GiaTriDonToiThieu,
                    GiamToiDa = vDon.GiamToiDa,
                    PhamViApDung = "TOAN_DON",
                    MaLoaiMon = (string?)null,
                    TenLoaiMon = (string?)null,
                    MaMon = (string?)null,
                    TenMon = (string?)null,
                    SoLuongToiThieu = vDon.SoLuongToiThieu ?? 1,
                    GiaTriGiamThucTe = discount,
                    TongTienSauGiam = Math.Max(0, subtotal - discount),
                    Message = $"Áp dụng thành công! Giảm {discount:N0} đ."
                });
            }

            // 2. Tìm trong KM_THEO_LOAI
            var vLoai = await _service.Query<KmTheoLoai>()
                .Include(v => v.MaChuongTrinhNavigation)
                .Include(v => v.MaLoaiMonNavigation)
                .FirstOrDefaultAsync(v => v.MaVoucher == searchCode || v.MaKMLoai == searchCode);

            if (vLoai != null)
            {
                var ct = vLoai.MaChuongTrinhNavigation;
                if (ct == null) return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Chương trình khuyến mãi không tồn tại." });
                if (vLoai.MaVoucher != null && vLoai.MaVoucher.StartsWith("[DA_HUY]_"))
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã bị ẩn hoặc hủy áp dụng." });

                if (vLoai.SoLuongToiThieu.HasValue && vLoai.SoLuongToiThieu.Value > 0)
                {
                    var maKmLoai = vLoai.MaKMLoai;
                    int daDung = await _service.Query<ChiTietHoaDon>()
                        .Where(c => c.MaKmLoai == maKmLoai && c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled")
                        .SumAsync(c => c.SoLuong ?? 0);

                    if (daDung >= vLoai.SoLuongToiThieu.Value)
                        return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã hết lượt sử dụng." });
                }

                if ((!vLoai.PhanTramGiam.HasValue || vLoai.PhanTramGiam <= 0) && (!vLoai.TienGiam.HasValue || vLoai.TienGiam <= 0))
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Voucher không còn hiệu lực giảm giá." });

                if (ct.NgayBatDau.HasValue && today < ct.NgayBatDau.Value)
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Chương trình khuyến mãi chưa bắt đầu." });

                if (ct.NgayKetThuc.HasValue && today > ct.NgayKetThuc.Value)
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher đã hết hạn sử dụng." });

                return KetQua.Ok<object>(new KiemTraVoucherHopLe
                {
                    Valid = true,
                    MaVoucher = vLoai.MaVoucher,
                    MaKmvoucher = vLoai.MaKMLoai,
                    TenChuongTrinh = ct.TenChuongTrinh,
                    PhanTramGiam = vLoai.PhanTramGiam,
                    TienGiam = vLoai.TienGiam,
                    GiaTriDonToiThieu = vLoai.GiaTriDonToiThieu,
                    GiamToiDa = vLoai.GiamToiDa,
                    PhamViApDung = "THEO_LOAI",
                    MaLoaiMon = vLoai.MaLoaiMon,
                    TenLoaiMon = vLoai.MaLoaiMonNavigation?.TenLoaiMon,
                    MaMon = (string?)null,
                    TenMon = (string?)null,
                    SoLuongToiThieu = vLoai.SoLuongToiThieu ?? 1,
                    GiaTriGiamThucTe = 0,
                    TongTienSauGiam = subtotal,
                    Message = $"Mã voucher hợp lệ áp dụng cho nhóm món '{vLoai.MaLoaiMonNavigation?.TenLoaiMon ?? vLoai.MaLoaiMon}'."
                });
            }

            // 3. Tìm trong KM_THEO_SP
            var vMonItem = await _service.Query<KmTheoSp>()
                .Include(v => v.MaChuongTrinhNavigation)
                .Include(v => v.MaMonNavigation)
                .FirstOrDefaultAsync(v => v.MaVoucher == searchCode || v.MaKmsp == searchCode);

            if (vMonItem != null)
            {
                var ct = vMonItem.MaChuongTrinhNavigation;
                if (ct == null) return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Chương trình khuyến mãi không tồn tại." });
                if (vMonItem.MaVoucher != null && vMonItem.MaVoucher.StartsWith("[DA_HUY]_"))
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã bị ẩn hoặc hủy áp dụng." });

                if (vMonItem.SoLuongToiThieu.HasValue && vMonItem.SoLuongToiThieu.Value > 0)
                {
                    var maKmSp = vMonItem.MaKmsp;
                    int daDung = await _service.Query<ChiTietHoaDon>()
                        .Where(c => c.MaKmsp == maKmSp && c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled")
                        .SumAsync(c => c.SoLuong ?? 0);

                    if (daDung >= vMonItem.SoLuongToiThieu.Value)
                        return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã hết lượt sử dụng." });
                }

                if ((!vMonItem.PhanTramGiam.HasValue || vMonItem.PhanTramGiam <= 0) && (!vMonItem.TienGiam.HasValue || vMonItem.TienGiam <= 0))
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Voucher không còn hiệu lực giảm giá." });

                if (ct.NgayBatDau.HasValue && today < ct.NgayBatDau.Value)
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Chương trình khuyến mãi chưa bắt đầu." });

                if (ct.NgayKetThuc.HasValue && today > ct.NgayKetThuc.Value)
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher đã hết hạn sử dụng." });

                return KetQua.Ok<object>(new KiemTraVoucherMonHopLe
                {
                    Valid = true,
                    MaVoucher = vMonItem.MaVoucher,
                    MaKmvoucher = vMonItem.MaKmsp,
                    TenChuongTrinh = ct.TenChuongTrinh,
                    PhanTramGiam = vMonItem.PhanTramGiam,
                    TienGiam = vMonItem.TienGiam,
                    GiamToiDa = vMonItem.GiamToiDa,
                    PhamViApDung = "THEO_MON",
                    MaLoaiMon = (string?)null,
                    TenLoaiMon = (string?)null,
                    MaMon = vMonItem.MaMon,
                    TenMon = vMonItem.MaMonNavigation?.TenMon,
                    SoLuongToiThieu = vMonItem.SoLuongToiThieu ?? 1,
                    GiaTriGiamThucTe = 0,
                    TongTienSauGiam = subtotal,
                    Message = $"Mã voucher hợp lệ áp dụng cho món '{vMonItem.MaMonNavigation?.TenMon ?? vMonItem.MaMon}'."
                });
            }

            return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher không tồn tại." });
        }
    }
}
