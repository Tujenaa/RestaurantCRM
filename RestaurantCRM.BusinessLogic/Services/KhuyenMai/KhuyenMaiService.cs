using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Voucher phía khách (KhuyenMaiController).</summary>
    public interface IKhuyenMaiService
    {
        /// <summary>KhuyenMaiController.GetVouchers</summary>
        Task<List<VoucherCongKhaiDto>> DanhSachVoucherAsync();

        /// <summary>KhuyenMaiController.KiemTraVoucher (DuLieu: KiemTraVoucherLoi / KiemTraVoucherHopLe / KiemTraVoucherMonHopLe)</summary>
        Task<KetQua<object>> KiemTraVoucherAsync(string code, double subtotal, string? maKhachHang = null);
    }

    public class KhuyenMaiService : IKhuyenMaiService
    {
        private readonly IKhuyenMaiRepository _khuyenMai;

        public KhuyenMaiService(IKhuyenMaiRepository khuyenMai)
        {
            _khuyenMai = khuyenMai;
        }

        // GET: api/KhuyenMai/Vouchers - Lấy danh sách Voucher hợp lệ từ cả 3 bảng
        public async Task<List<VoucherCongKhaiDto>> DanhSachVoucherAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            // 1. Voucher toàn đơn hàng
            var vDon = await _khuyenMai.VoucherDonCongKhaiAsync(today);

            // 2. Voucher theo loại món
            var vLoai = await _khuyenMai.VoucherLoaiCongKhaiAsync(today);

            // 3. Voucher theo món ăn
            var vMon = await _khuyenMai.VoucherMonCongKhaiAsync(today);

            // Repository chỉ trả các mã đang hiệu lực (trong hạn, còn lượt, chưa hủy): gắn nhãn trạng thái tại tầng nghiệp vụ
            var all = vDon.Concat(vLoai).Concat(vMon)
                .Select(v => v with { TrangThai = TrangThaiKhuyenMai.DangApDung })
                .ToList();
            return all;
        }

        // GET: api/KhuyenMai/KiemTraVoucher?code=...&subtotal=...
        public async Task<KetQua<object>> KiemTraVoucherAsync(string code, double subtotal, string? maKhachHang = null)
        {
            if (string.IsNullOrWhiteSpace(code))
                return KetQua.BadRequest(new KiemTraVoucherLoi { Valid = false, Message = "Vui lòng nhập mã giảm giá." });

            var today = DateOnly.FromDateTime(DateTime.Now);
            var searchCode = code.Trim().ToUpper();

            // 1. Tìm trong KM_THEO_DON_HANG
            var vDon = await _khuyenMai.LayVoucherDonTheoMaAsync(searchCode);

            if (vDon != null)
            {
                var ct = vDon.MaChuongTrinhNavigation;
                if (ct == null) return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Chương trình khuyến mãi không tồn tại." });
                if (vDon.MaVoucher != null && vDon.MaVoucher.StartsWith("[DA_HUY]_"))
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã bị ẩn hoặc hủy áp dụng." });

                if (vDon.SoLuongToiDa.HasValue && vDon.SoLuongToiDa.Value > 0)
                {
                    var maKmDon = vDon.MaKMDonHang;
                    int daDung = await _khuyenMai.DemDonDungVoucherAsync(maKmDon);

                    if (daDung >= vDon.SoLuongToiDa.Value)
                        return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã hết lượt sử dụng." });
                }

                if (!string.IsNullOrWhiteSpace(maKhachHang)
                    && await _khuyenMai.KhachDaDungVoucherDonAsync(vDon.MaKMDonHang, maKhachHang))
                {
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Bạn đã sử dụng mã voucher này trước đó. Mỗi khách hàng chỉ được dùng tối đa 1 lần." });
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
                    SoLuongToiDa = vDon.SoLuongToiDa ?? 1,
                    GiaTriGiamThucTe = discount,
                    TongTienSauGiam = Math.Max(0, subtotal - discount),
                    Message = $"Áp dụng thành công! Giảm {discount:N0} đ."
                });
            }

            // 2. Tìm trong KM_THEO_LOAI
            var vLoai = await _khuyenMai.LayVoucherLoaiTheoMaAsync(searchCode);

            if (vLoai != null)
            {
                var ct = vLoai.MaChuongTrinhNavigation;
                if (ct == null) return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Chương trình khuyến mãi không tồn tại." });
                if (vLoai.MaVoucher != null && vLoai.MaVoucher.StartsWith("[DA_HUY]_"))
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã bị ẩn hoặc hủy áp dụng." });

                if (vLoai.SoLuongToiDa.HasValue && vLoai.SoLuongToiDa.Value > 0)
                {
                    var maKmLoai = vLoai.MaKMLoai;
                    int daDung = await _khuyenMai.DemSuatDungKmLoaiAsync(maKmLoai);

                    if (daDung >= vLoai.SoLuongToiDa.Value)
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
                    SoLuongToiDa = vLoai.SoLuongToiDa ?? 1,
                    GiaTriGiamThucTe = 0,
                    TongTienSauGiam = subtotal,
                    Message = $"Mã voucher hợp lệ áp dụng cho nhóm món '{vLoai.MaLoaiMonNavigation?.TenLoaiMon ?? vLoai.MaLoaiMon}'."
                });
            }

            // 3. Tìm trong KM_THEO_SP
            var vMonItem = await _khuyenMai.LayVoucherMonTheoMaAsync(searchCode);

            if (vMonItem != null)
            {
                var ct = vMonItem.MaChuongTrinhNavigation;
                if (ct == null) return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Chương trình khuyến mãi không tồn tại." });
                if (vMonItem.MaVoucher != null && vMonItem.MaVoucher.StartsWith("[DA_HUY]_"))
                    return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher này đã bị ẩn hoặc hủy áp dụng." });

                if (vMonItem.SoLuongToiDa.HasValue && vMonItem.SoLuongToiDa.Value > 0)
                {
                    var maKmSp = vMonItem.MaKmsp;
                    int daDung = await _khuyenMai.DemSuatDungKmSpAsync(maKmSp);

                    if (daDung >= vMonItem.SoLuongToiDa.Value)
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
                    SoLuongToiDa = vMonItem.SoLuongToiDa ?? 1,
                    GiaTriGiamThucTe = 0,
                    TongTienSauGiam = subtotal,
                    Message = $"Mã voucher hợp lệ áp dụng cho món '{vMonItem.MaMonNavigation?.TenMon ?? vMonItem.MaMon}'."
                });
            }

            return KetQua.Ok<object>(new KiemTraVoucherLoi { Valid = false, Message = "Mã voucher không tồn tại." });
        }
    }
}
