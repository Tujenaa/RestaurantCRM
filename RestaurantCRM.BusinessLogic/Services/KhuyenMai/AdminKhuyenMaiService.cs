using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Quản trị chương trình khuyến mãi &amp; voucher (AdminKhuyenMaiController).</summary>
    public interface IAdminKhuyenMaiService
    {
        /// <summary>AdminKhuyenMaiController.GetAllChuongTrinh</summary>
        Task<List<ChuongTrinhKhuyenMaiDto>> DanhSachChuongTrinhAsync();

        /// <summary>AdminKhuyenMaiController.CreateChuongTrinh</summary>
        Task<KetQua<DuLieuKetQua<ChuongTrinhKhuyenMai>>> ThemChuongTrinhAsync(ChuongTrinhCreateRequest request);

        /// <summary>AdminKhuyenMaiController.UpdateChuongTrinh</summary>
        Task<KetQua<DuLieuKetQua<ChuongTrinhKhuyenMai>>> CapNhatChuongTrinhAsync(string id, ChuongTrinhUpdateRequest request);

        /// <summary>AdminKhuyenMaiController.DeleteChuongTrinh</summary>
        Task<KetQua<XoaMemKetQua>> XoaChuongTrinhAsync(string id);

        /// <summary>AdminKhuyenMaiController.GetAllVouchers</summary>
        Task<List<VoucherQuanTriDto>> DanhSachVoucherAsync();

        /// <summary>AdminKhuyenMaiController.CreateVoucher (DuLieu: DuLieuKetQua&lt;KmTheoSp | KmTheoLoai | KmTheoDonHang&gt;)</summary>
        Task<KetQua<object>> ThemVoucherAsync(VoucherCreateRequest req);

        /// <summary>AdminKhuyenMaiController.UpdateVoucher (DuLieu: DuLieuKetQua&lt;KmTheoDonHang | KmTheoLoai | KmTheoSp&gt;)</summary>
        Task<KetQua<object>> CapNhatVoucherAsync(string id, VoucherCreateRequest req);

        /// <summary>AdminKhuyenMaiController.DeleteVoucher</summary>
        Task<KetQua<XoaMemKetQua>> XoaVoucherAsync(string id);

        /// <summary>AdminKhuyenMaiController.GetAvailableDishes</summary>
        Task<List<MonApDungKhuyenMaiDto>> DanhSachMonApDungAsync();

        /// <summary>AdminKhuyenMaiController.GetLoaiMon</summary>
        Task<List<LoaiMonRutGonDto>> DanhSachLoaiMonAsync();
    }

    public class AdminKhuyenMaiService : IAdminKhuyenMaiService
    {
        private readonly IRestaurantService _service;

        public AdminKhuyenMaiService(IRestaurantService service)
        {
            _service = service;
        }

        // ==============================================================
        // 1. QUẢN LÝ CHƯƠNG TRÌNH KHUYẾN MÃI (CAMPAIGN)
        // ==============================================================

        public async Task<List<ChuongTrinhKhuyenMaiDto>> DanhSachChuongTrinhAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var list = await _service.Query<ChuongTrinhKhuyenMai>()
                .Include(k => k.KmTheoDonHang)
                .Include(k => k.KmTheoLoai)
                .Include(k => k.KmTheoSp)
                .OrderByDescending(k => k.NgayBatDau)
                .Select(k => new ChuongTrinhKhuyenMaiDto
                {
                    MaChuongTrinh = k.MaChuongTrinh,
                    TenChuongTrinh = k.TenChuongTrinh,
                    NgayBatDau = k.NgayBatDau,
                    NgayKetThuc = k.NgayKetThuc,
                    TrangThai = (k.NgayKetThuc != null && today > k.NgayKetThuc) ? "Đã kết thúc" :
                                (k.NgayBatDau != null && today < k.NgayBatDau) ? "Chưa diễn ra" : "Đang áp dụng",
                    SoLuongVoucher = k.KmTheoDonHang.Count 
                                   + k.KmTheoLoai.Count(l => !string.IsNullOrEmpty(l.MaVoucher)) 
                                   + k.KmTheoSp.Count(s => !string.IsNullOrEmpty(s.MaVoucher))
                })
                .ToListAsync();

            return list;
        }

        public async Task<KetQua<DuLieuKetQua<ChuongTrinhKhuyenMai>>> ThemChuongTrinhAsync(ChuongTrinhCreateRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.TenChuongTrinh))
            {
                return KetQua.BadRequest("Tên chương trình không được để trống.");
            }

            if (request.NgayBatDau.HasValue && request.NgayKetThuc.HasValue && request.NgayBatDau > request.NgayKetThuc)
            {
                return KetQua.BadRequest("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

            var ct = new ChuongTrinhKhuyenMai
            {
                MaChuongTrinh = "KM" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper(),
                TenChuongTrinh = request.TenChuongTrinh.Trim(),
                NgayBatDau = request.NgayBatDau,
                NgayKetThuc = request.NgayKetThuc
            };

            _service.Add(ct);
            await _service.SaveChangesAsync();

            return KetQua.Ok(new DuLieuKetQua<ChuongTrinhKhuyenMai> { Message = "Tạo chương trình khuyến mãi thành công.", Data = ct });
        }

        public async Task<KetQua<DuLieuKetQua<ChuongTrinhKhuyenMai>>> CapNhatChuongTrinhAsync(string id, ChuongTrinhUpdateRequest request)
        {
            var ct = await _service.FindAsync<ChuongTrinhKhuyenMai>(id);
            if (ct == null) return KetQua.NotFound("Không tìm thấy chương trình khuyến mãi.");

            if (string.IsNullOrWhiteSpace(request.TenChuongTrinh))
            {
                return KetQua.BadRequest("Tên chương trình không được để trống.");
            }

            if (request.NgayBatDau.HasValue && request.NgayKetThuc.HasValue && request.NgayBatDau > request.NgayKetThuc)
            {
                return KetQua.BadRequest("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

            ct.TenChuongTrinh = request.TenChuongTrinh.Trim();
            ct.NgayBatDau = request.NgayBatDau;
            ct.NgayKetThuc = request.NgayKetThuc;

            await _service.SaveChangesAsync();
            return KetQua.Ok(new DuLieuKetQua<ChuongTrinhKhuyenMai> { Message = "Cập nhật chương trình thành công.", Data = ct });
        }

        public async Task<KetQua<XoaMemKetQua>> XoaChuongTrinhAsync(string id)
        {
            var ct = await _service.Query<ChuongTrinhKhuyenMai>()
                .Include(k => k.KmTheoDonHang).ThenInclude(v => v.HoaDon)
                .Include(k => k.KmTheoLoai).ThenInclude(l => l.ChiTietHoaDon)
                .Include(k => k.KmTheoSp).ThenInclude(sp => sp.ChiTietHoaDon)
                .FirstOrDefaultAsync(k => k.MaChuongTrinh == id);

            if (ct == null) return KetQua.NotFound("Không tìm thấy chương trình.");

            var today = DateOnly.FromDateTime(DateTime.Now);

            bool hasDonInvoice = ct.KmTheoDonHang.Any(v => v.HoaDon.Any());
            bool hasLoaiInvoice = ct.KmTheoLoai.Any(l => l.ChiTietHoaDon.Any());
            bool hasSpInvoice = ct.KmTheoSp.Any(sp => sp.ChiTietHoaDon.Any());

            if (hasDonInvoice || hasLoaiInvoice || hasSpInvoice)
            {
                var ngayKetThuc = today.AddDays(-1);
                ct.NgayKetThuc = ngayKetThuc;
                if (ct.NgayBatDau.HasValue && ct.NgayBatDau.Value > ngayKetThuc)
                {
                    ct.NgayBatDau = ngayKetThuc;
                }
                if (!string.IsNullOrEmpty(ct.TenChuongTrinh) && !ct.TenChuongTrinh.StartsWith("[ĐÃ DỪNG]"))
                {
                    var tenMoi = "[ĐÃ DỪNG] " + ct.TenChuongTrinh;
                    ct.TenChuongTrinh = tenMoi.Length > 150 ? tenMoi.Substring(0, 150) : tenMoi;
                }

                await _service.SaveChangesAsync();
                return KetQua.Ok(new XoaMemKetQua
                {
                    Message = "Chương trình đã từng phát sinh hóa đơn. Hệ thống đã tự động ĐÓNG (kết thúc hiệu lực) chương trình để bảo toàn lịch sử thanh toán.",
                    SoftDeleted = true
                });
            }

            if (ct.KmTheoSp.Any()) _service.RemoveRange(ct.KmTheoSp);
            if (ct.KmTheoLoai.Any()) _service.RemoveRange(ct.KmTheoLoai);
            if (ct.KmTheoDonHang.Any()) _service.RemoveRange(ct.KmTheoDonHang);

            _service.Remove(ct);
            await _service.SaveChangesAsync();

            return KetQua.Ok(new XoaMemKetQua { Message = "Đã xóa chương trình thành công.", SoftDeleted = false });
        }

        // ==============================================================
        // 2. QUẢN LÝ VOUCHER (ĐƠN HÀNG, THEO LOẠI, THEO MÓN)
        // ==============================================================

        public async Task<List<VoucherQuanTriDto>> DanhSachVoucherAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            // 1. Voucher toàn đơn (KM_THEO_DON_HANG)
            var rawDon = await _service.Query<KmTheoDonHang>()
                .Include(v => v.MaChuongTrinhNavigation)
                .Include(v => v.HoaDon)
                .OrderByDescending(v => v.MaKMDonHang)
                .Select(v => new
                {
                    MaKmvoucher = v.MaKMDonHang,
                    v.MaVoucher,
                    v.MaChuongTrinh,
                    TenChuongTrinh = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.TenChuongTrinh : "",
                    NgayBatDau = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayBatDau : null,
                    NgayKetThuc = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayKetThuc : null,
                    SoLuongDaDung = v.HoaDon.Count(h => h.TrangThai != "Cancelled"),
                    SoLuongToiDa = v.SoLuongToiThieu,
                    IsDeleted = v.MaVoucher != null && v.MaVoucher.StartsWith("[DA_HUY]_"),
                    v.PhanTramGiam,
                    v.TienGiam,
                    v.GiaTriDonToiThieu,
                    v.GiamToiDa,
                    v.SoLuongToiThieu
                })
                .ToListAsync();

            var vDon = rawDon.Select(v => new VoucherQuanTriDto
            {
                MaKmvoucher = v.MaKmvoucher,
                MaVoucher = v.MaVoucher,
                MaChuongTrinh = v.MaChuongTrinh,
                TenChuongTrinh = v.TenChuongTrinh,
                NgayBatDau = v.NgayBatDau,
                NgayKetThuc = v.NgayKetThuc,
                SoLuongDaDung = v.SoLuongDaDung,
                SoLuongToiDa = v.SoLuongToiDa,
                TrangThai = v.IsDeleted ? "Đã kết thúc" :
                            (v.SoLuongToiThieu != null && v.SoLuongToiThieu > 0 && v.SoLuongDaDung >= v.SoLuongToiThieu.Value) ? "Đã kết thúc" :
                            (v.NgayKetThuc != null && today > v.NgayKetThuc) ? "Đã kết thúc" :
                            (v.NgayBatDau != null && today < v.NgayBatDau) ? "Chưa diễn ra" : "Đang áp dụng",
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
                HinhThuc = v.PhanTramGiam.HasValue ? $"Giảm {v.PhanTramGiam.Value}%" : $"Giảm {(v.TienGiam ?? 0):N0} đ"
            });

            // 2. Voucher theo loại món (KM_THEO_LOAI)
            var rawLoai = await _service.Query<KmTheoLoai>()
                .Include(v => v.MaChuongTrinhNavigation)
                .Include(v => v.MaLoaiMonNavigation)
                .Include(v => v.ChiTietHoaDon)
                .OrderByDescending(v => v.MaKMLoai)
                .Select(v => new
                {
                    MaKmvoucher = v.MaKMLoai,
                    v.MaVoucher,
                    v.MaChuongTrinh,
                    TenChuongTrinh = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.TenChuongTrinh : "",
                    NgayBatDau = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayBatDau : null,
                    NgayKetThuc = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayKetThuc : null,
                    SoLuongDaDung = v.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0),
                    SoLuongToiDa = v.SoLuongToiThieu,
                    IsDeleted = v.MaVoucher != null && v.MaVoucher.StartsWith("[DA_HUY]_"),
                    v.PhanTramGiam,
                    v.TienGiam,
                    v.GiaTriDonToiThieu,
                    v.GiamToiDa,
                    v.MaLoaiMon,
                    TenLoaiMon = v.MaLoaiMonNavigation != null ? v.MaLoaiMonNavigation.TenLoaiMon : null,
                    v.SoLuongToiThieu
                })
                .ToListAsync();

            var vLoai = rawLoai.Select(v => new VoucherQuanTriDto
            {
                MaKmvoucher = v.MaKmvoucher,
                MaVoucher = v.MaVoucher,
                MaChuongTrinh = v.MaChuongTrinh,
                TenChuongTrinh = v.TenChuongTrinh,
                NgayBatDau = v.NgayBatDau,
                NgayKetThuc = v.NgayKetThuc,
                SoLuongDaDung = v.SoLuongDaDung,
                SoLuongToiDa = v.SoLuongToiDa,
                TrangThai = v.IsDeleted ? "Đã kết thúc" :
                            (v.SoLuongToiThieu != null && v.SoLuongToiThieu > 0 && v.SoLuongDaDung >= v.SoLuongToiThieu.Value) ? "Đã kết thúc" :
                            (v.NgayKetThuc != null && today > v.NgayKetThuc) ? "Đã kết thúc" :
                            (v.NgayBatDau != null && today < v.NgayBatDau) ? "Chưa diễn ra" : "Đang áp dụng",
                PhanTramGiam = v.PhanTramGiam,
                TienGiam = v.TienGiam,
                GiaTriDonToiThieu = v.GiaTriDonToiThieu,
                GiamToiDa = v.GiamToiDa,
                PhamViApDung = "THEO_LOAI",
                MaLoaiMon = v.MaLoaiMon,
                TenLoaiMon = v.TenLoaiMon,
                MaMon = (string?)null,
                TenMon = (string?)null,
                SoLuongToiThieu = v.SoLuongToiThieu,
                HinhThuc = v.GiaTriDonToiThieu.HasValue && v.GiaTriDonToiThieu.Value > 0
                    ? $"Giảm {(v.PhanTramGiam.HasValue ? $"{v.PhanTramGiam.Value}%" : $"{(v.TienGiam ?? 0):N0} đ")} nhóm {v.TenLoaiMon ?? v.MaLoaiMon} (món ≥ {v.GiaTriDonToiThieu.Value:N0} đ)"
                    : $"Giảm {(v.PhanTramGiam.HasValue ? $"{v.PhanTramGiam.Value}%" : $"{(v.TienGiam ?? 0):N0} đ")} nhóm {v.TenLoaiMon ?? v.MaLoaiMon}"
            });

            // 3. Voucher theo món ăn (KM_THEO_SP có MaVoucher)
            var rawMon = await _service.Query<KmTheoSp>()
                .Include(v => v.MaChuongTrinhNavigation)
                .Include(v => v.MaMonNavigation)
                .Include(v => v.ChiTietHoaDon)
                .Where(v => !string.IsNullOrEmpty(v.MaVoucher))
                .OrderByDescending(v => v.MaKmsp)
                .Select(v => new
                {
                    MaKmvoucher = v.MaKmsp,
                    v.MaVoucher,
                    v.MaChuongTrinh,
                    TenChuongTrinh = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.TenChuongTrinh : "",
                    NgayBatDau = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayBatDau : null,
                    NgayKetThuc = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayKetThuc : null,
                    SoLuongDaDung = v.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0),
                    SoLuongToiDa = v.SoLuongToiThieu,
                    IsDeleted = v.MaVoucher != null && v.MaVoucher.StartsWith("[DA_HUY]_"),
                    v.PhanTramGiam,
                    v.TienGiam,
                    v.GiamToiDa,
                    v.MaMon,
                    TenMon = v.MaMonNavigation != null ? v.MaMonNavigation.TenMon : null,
                    v.SoLuongToiThieu
                })
                .ToListAsync();

            var vMon = rawMon.Select(v => new VoucherQuanTriDto
            {
                MaKmvoucher = v.MaKmvoucher,
                MaVoucher = v.MaVoucher,
                MaChuongTrinh = v.MaChuongTrinh,
                TenChuongTrinh = v.TenChuongTrinh,
                NgayBatDau = v.NgayBatDau,
                NgayKetThuc = v.NgayKetThuc,
                SoLuongDaDung = v.SoLuongDaDung,
                SoLuongToiDa = v.SoLuongToiDa,
                TrangThai = v.IsDeleted ? "Đã kết thúc" :
                            (v.SoLuongToiThieu != null && v.SoLuongToiThieu > 0 && v.SoLuongDaDung >= v.SoLuongToiThieu.Value) ? "Đã kết thúc" :
                            (v.NgayKetThuc != null && today > v.NgayKetThuc) ? "Đã kết thúc" :
                            (v.NgayBatDau != null && today < v.NgayBatDau) ? "Chưa diễn ra" : "Đang áp dụng",
                PhanTramGiam = v.PhanTramGiam,
                TienGiam = v.TienGiam,
                GiaTriDonToiThieu = (double?)null,
                GiamToiDa = v.GiamToiDa,
                PhamViApDung = "THEO_MON",
                MaLoaiMon = (string?)null,
                TenLoaiMon = (string?)null,
                MaMon = v.MaMon,
                TenMon = v.TenMon,
                SoLuongToiThieu = v.SoLuongToiThieu,
                HinhThuc = $"Giảm {(v.PhanTramGiam.HasValue ? $"{v.PhanTramGiam.Value}%" : $"{(v.TienGiam ?? 0):N0} đ")} món {v.TenMon ?? v.MaMon}"
            });

            var all = vDon.Concat(vLoai).Concat(vMon).ToList();
            return all;
        }

        public async Task<KetQua<object>> ThemVoucherAsync(VoucherCreateRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.MaChuongTrinh))
                return KetQua.BadRequest("Vui lòng chọn chương trình khuyến mãi.");

            if (string.IsNullOrWhiteSpace(req.MaVoucher))
                return KetQua.BadRequest("Vui lòng nhập mã Voucher.");

            var ct = await _service.FindAsync<ChuongTrinhKhuyenMai>(req.MaChuongTrinh);
            if (ct == null) return KetQua.NotFound("Chương trình khuyến mãi không tồn tại.");

            var maVoucherUpper = req.MaVoucher.Trim().ToUpper();
            var existsDon = await _service.Query<KmTheoDonHang>().AnyAsync(v => v.MaVoucher == maVoucherUpper);
            var existsLoai = await _service.Query<KmTheoLoai>().AnyAsync(v => v.MaVoucher == maVoucherUpper);
            var existsSp = await _service.Query<KmTheoSp>().AnyAsync(v => v.MaVoucher == maVoucherUpper);

            if (existsDon || existsLoai || existsSp)
                return KetQua.BadRequest($"Mã voucher '{maVoucherUpper}' đã tồn tại trong hệ thống. Vui lòng đặt mã khác.");

            if (req.LoaiGiam != "%" && req.LoaiGiam != "VND")
                return KetQua.BadRequest("Loại giảm giá phải là '%' hoặc 'VND'.");

            if (req.GiaTriGiam <= 0)
                return KetQua.BadRequest("Giá trị giảm giá phải lớn hơn 0.");

            if (req.LoaiGiam == "%" && req.GiaTriGiam > 100)
                return KetQua.BadRequest("Phần trăm giảm giá không được vượt quá 100%.");

            if (req.LoaiGiam == "%" && (!req.GiamToiDa.HasValue || req.GiamToiDa.Value <= 0))
                return KetQua.BadRequest("Vui lòng nhập mức giảm tối đa (VNĐ) lớn hơn 0 khi giảm theo phần trăm.");

            if (!req.SoLuongToiThieu.HasValue || req.SoLuongToiThieu.Value <= 0)
                return KetQua.BadRequest("Vui lòng nhập số lượng voucher áp dụng lớn hơn 0.");

            string phamVi = req.PhamViApDung?.ToUpper() ?? "TOAN_DON";
            if (phamVi == "THEO_LOAI" && string.IsNullOrWhiteSpace(req.MaLoaiMon))
                return KetQua.BadRequest("Vui lòng chọn loại món áp dụng cho voucher nhóm.");

            if (phamVi == "THEO_LOAI" && (!req.GiaTriDonToiThieu.HasValue || req.GiaTriDonToiThieu.Value <= 0))
                return KetQua.BadRequest("Vui lòng nhập giá tối thiểu được giảm (VNĐ) lớn hơn 0 cho voucher nhóm món.");

            if (phamVi == "TOAN_DON" && (!req.GiaTriDonToiThieu.HasValue || req.GiaTriDonToiThieu.Value <= 0))
                return KetQua.BadRequest("Vui lòng nhập giá trị đơn hàng tối thiểu (VNĐ) lớn hơn 0 cho voucher toàn đơn.");

            if (phamVi == "THEO_MON" && string.IsNullOrWhiteSpace(req.MaMon))
                return KetQua.BadRequest("Vui lòng chọn món ăn áp dụng cho voucher.");

            if (phamVi == "THEO_MON")
            {
                var monCheck = await _service.Query<MonAn>()
                    .Include(m => m.DinhLuong)
                        .ThenInclude(dl => dl.MaNguyenLieuNavigation)
                    .FirstOrDefaultAsync(m => m.MaMon == req.MaMon);

                if (monCheck != null && monCheck.DonGia.HasValue)
                {
                    double giaVon = Math.Round(RestaurantCRM.BusinessLogic.Services.KhoService.GiaVonMon(monCheck.DinhLuong), 0);
                    double donGia = monCheck.DonGia.Value;
                    double tienGiam = req.LoaiGiam == "%"
                        ? ((req.GiamToiDa.HasValue && req.GiamToiDa.Value > 0) ? Math.Min(donGia * req.GiaTriGiam / 100.0, req.GiamToiDa.Value) : donGia * req.GiaTriGiam / 100.0)
                        : req.GiaTriGiam;
                    double sauGiam = Math.Max(0, donGia - tienGiam);
                    if (giaVon > 0 && sauGiam < giaVon)
                    {
                        return KetQua.BadRequest($"Mức giảm này khiến giá bán sau giảm ({sauGiam:N0} đ) thấp hơn giá vốn định lượng của món '{monCheck.TenMon}' ({giaVon:N0} đ). Vui lòng điều chỉnh lại.");
                    }
                }

                var voucherSp = new KmTheoSp
                {
                    MaKmsp = "VCH" + Guid.NewGuid().ToString().Substring(0, 7).ToUpper(),
                    MaChuongTrinh = req.MaChuongTrinh,
                    MaMon = req.MaMon!,
                    MaVoucher = maVoucherUpper,
                    PhanTramGiam = req.LoaiGiam == "%" ? req.GiaTriGiam : null,
                    TienGiam = req.LoaiGiam == "VND" ? req.GiaTriGiam : null,
                    GiamToiDa = req.LoaiGiam == "%" && req.GiamToiDa > 0 ? req.GiamToiDa : null,
                    SoLuongToiThieu = req.SoLuongToiThieu.Value
                };

                _service.Add(voucherSp);
                await _service.SaveChangesAsync();
                return KetQua.Ok<object>(new DuLieuKetQua<KmTheoSp> { Message = "Tạo voucher theo món ăn thành công.", Data = voucherSp });
            }
            else if (phamVi == "THEO_LOAI")
            {
                var voucherLoai = new KmTheoLoai
                {
                    MaKMLoai = "VCH" + Guid.NewGuid().ToString().Substring(0, 7).ToUpper(),
                    MaChuongTrinh = req.MaChuongTrinh,
                    MaLoaiMon = req.MaLoaiMon!,
                    MaVoucher = maVoucherUpper,
                    GiaTriDonToiThieu = req.GiaTriDonToiThieu.Value,
                    PhanTramGiam = req.LoaiGiam == "%" ? req.GiaTriGiam : null,
                    TienGiam = req.LoaiGiam == "VND" ? req.GiaTriGiam : null,
                    GiamToiDa = req.LoaiGiam == "%" && req.GiamToiDa > 0 ? req.GiamToiDa : null,
                    SoLuongToiThieu = req.SoLuongToiThieu.Value
                };

                _service.Add(voucherLoai);
                await _service.SaveChangesAsync();
                return KetQua.Ok<object>(new DuLieuKetQua<KmTheoLoai> { Message = "Tạo voucher theo nhóm món thành công.", Data = voucherLoai });
            }
            else
            {
                var voucherDon = new KmTheoDonHang
                {
                    MaKMDonHang = "VCH" + Guid.NewGuid().ToString().Substring(0, 7).ToUpper(),
                    MaChuongTrinh = req.MaChuongTrinh,
                    MaVoucher = maVoucherUpper,
                    GiaTriDonToiThieu = req.GiaTriDonToiThieu.Value,
                    PhanTramGiam = req.LoaiGiam == "%" ? req.GiaTriGiam : null,
                    TienGiam = req.LoaiGiam == "VND" ? req.GiaTriGiam : null,
                    GiamToiDa = req.LoaiGiam == "%" && req.GiamToiDa > 0 ? req.GiamToiDa : null,
                    SoLuongToiThieu = req.SoLuongToiThieu.Value
                };

                _service.Add(voucherDon);
                await _service.SaveChangesAsync();
                return KetQua.Ok<object>(new DuLieuKetQua<KmTheoDonHang> { Message = "Tạo voucher toàn đơn thành công.", Data = voucherDon });
            }
        }

        public async Task<KetQua<object>> CapNhatVoucherAsync(string id, VoucherCreateRequest req)
        {
            if (req.LoaiGiam != "%" && req.LoaiGiam != "VND")
                return KetQua.BadRequest("Loại giảm giá phải là '%' hoặc 'VND'.");

            if (req.GiaTriGiam <= 0)
                return KetQua.BadRequest("Giá trị giảm giá phải lớn hơn 0.");

            if (req.LoaiGiam == "%" && req.GiaTriGiam > 100)
                return KetQua.BadRequest("Phần trăm giảm giá không được vượt quá 100%.");

            if (req.LoaiGiam == "%" && (!req.GiamToiDa.HasValue || req.GiamToiDa.Value <= 0))
                return KetQua.BadRequest("Vui lòng nhập mức giảm tối đa (VNĐ) lớn hơn 0 khi giảm theo phần trăm.");

            if (!req.SoLuongToiThieu.HasValue || req.SoLuongToiThieu.Value <= 0)
                return KetQua.BadRequest("Vui lòng nhập số lượng voucher áp dụng lớn hơn 0.");

            var maUpper = !string.IsNullOrWhiteSpace(req.MaVoucher) ? req.MaVoucher.Trim().ToUpper() : null;

            // 1. Kiểm tra KM_THEO_DON_HANG
            var vDon = await _service.Query<KmTheoDonHang>().FirstOrDefaultAsync(v => v.MaKMDonHang == id || v.MaVoucher == id);
            if (vDon != null)
            {
                if (!req.GiaTriDonToiThieu.HasValue || req.GiaTriDonToiThieu.Value <= 0)
                    return KetQua.BadRequest("Vui lòng nhập giá trị đơn hàng tối thiểu (VNĐ) lớn hơn 0 cho voucher toàn đơn.");

                if (maUpper != null && maUpper != vDon.MaVoucher)
                {
                    var exists = await _service.Query<KmTheoDonHang>().AnyAsync(v => v.MaVoucher == maUpper && v.MaKMDonHang != vDon.MaKMDonHang)
                              || await _service.Query<KmTheoLoai>().AnyAsync(v => v.MaVoucher == maUpper)
                              || await _service.Query<KmTheoSp>().AnyAsync(v => v.MaVoucher == maUpper);
                    if (exists) return KetQua.BadRequest($"Mã voucher '{maUpper}' đã được sử dụng. Vui lòng chọn mã khác.");
                    vDon.MaVoucher = maUpper;
                }

                if (!string.IsNullOrWhiteSpace(req.MaChuongTrinh))
                {
                    var ct = await _service.FindAsync<ChuongTrinhKhuyenMai>(req.MaChuongTrinh);
                    if (ct != null) vDon.MaChuongTrinh = req.MaChuongTrinh;
                }

                vDon.PhanTramGiam = req.LoaiGiam == "%" ? req.GiaTriGiam : null;
                vDon.TienGiam = req.LoaiGiam == "VND" ? req.GiaTriGiam : null;
                vDon.GiaTriDonToiThieu = req.GiaTriDonToiThieu.Value;
                vDon.GiamToiDa = req.LoaiGiam == "%" && req.GiamToiDa > 0 ? req.GiamToiDa : null;
                vDon.SoLuongToiThieu = req.SoLuongToiThieu.Value;

                await _service.SaveChangesAsync();
                return KetQua.Ok<object>(new DuLieuKetQua<KmTheoDonHang> { Message = "Cập nhật voucher thành công.", Data = vDon });
            }

            // 2. Kiểm tra KM_THEO_LOAI
            var vLoai = await _service.Query<KmTheoLoai>().FirstOrDefaultAsync(v => v.MaKMLoai == id || v.MaVoucher == id);
            if (vLoai != null)
            {
                if (!req.GiaTriDonToiThieu.HasValue || req.GiaTriDonToiThieu.Value <= 0)
                    return KetQua.BadRequest("Vui lòng nhập giá tối thiểu được giảm (VNĐ) lớn hơn 0 cho voucher nhóm món.");

                if (maUpper != null && maUpper != vLoai.MaVoucher)
                {
                    var exists = await _service.Query<KmTheoDonHang>().AnyAsync(v => v.MaVoucher == maUpper)
                              || await _service.Query<KmTheoLoai>().AnyAsync(v => v.MaVoucher == maUpper && v.MaKMLoai != vLoai.MaKMLoai)
                              || await _service.Query<KmTheoSp>().AnyAsync(v => v.MaVoucher == maUpper);
                    if (exists) return KetQua.BadRequest($"Mã voucher '{maUpper}' đã được sử dụng. Vui lòng chọn mã khác.");
                    vLoai.MaVoucher = maUpper;
                }

                if (!string.IsNullOrWhiteSpace(req.MaChuongTrinh))
                {
                    var ct = await _service.FindAsync<ChuongTrinhKhuyenMai>(req.MaChuongTrinh);
                    if (ct != null) vLoai.MaChuongTrinh = req.MaChuongTrinh;
                }

                if (!string.IsNullOrWhiteSpace(req.MaLoaiMon)) vLoai.MaLoaiMon = req.MaLoaiMon;

                vLoai.PhanTramGiam = req.LoaiGiam == "%" ? req.GiaTriGiam : null;
                vLoai.TienGiam = req.LoaiGiam == "VND" ? req.GiaTriGiam : null;
                vLoai.GiaTriDonToiThieu = req.GiaTriDonToiThieu.Value;
                vLoai.GiamToiDa = req.LoaiGiam == "%" && req.GiamToiDa > 0 ? req.GiamToiDa : null;
                vLoai.SoLuongToiThieu = req.SoLuongToiThieu.Value;

                await _service.SaveChangesAsync();
                return KetQua.Ok<object>(new DuLieuKetQua<KmTheoLoai> { Message = "Cập nhật voucher thành công.", Data = vLoai });
            }

            // 3. Kiểm tra KM_THEO_SP
            var vSp = await _service.Query<KmTheoSp>().FirstOrDefaultAsync(v => v.MaKmsp == id || v.MaVoucher == id);
            if (vSp != null)
            {
                if (maUpper != null && maUpper != vSp.MaVoucher)
                {
                    var exists = await _service.Query<KmTheoDonHang>().AnyAsync(v => v.MaVoucher == maUpper)
                              || await _service.Query<KmTheoLoai>().AnyAsync(v => v.MaVoucher == maUpper)
                              || await _service.Query<KmTheoSp>().AnyAsync(v => v.MaVoucher == maUpper && v.MaKmsp != vSp.MaKmsp);
                    if (exists) return KetQua.BadRequest($"Mã voucher '{maUpper}' đã được sử dụng. Vui lòng chọn mã khác.");
                    vSp.MaVoucher = maUpper;
                }

                if (!string.IsNullOrWhiteSpace(req.MaChuongTrinh))
                {
                    var ct = await _service.FindAsync<ChuongTrinhKhuyenMai>(req.MaChuongTrinh);
                    if (ct != null) vSp.MaChuongTrinh = req.MaChuongTrinh;
                }

                if (!string.IsNullOrWhiteSpace(req.MaMon)) vSp.MaMon = req.MaMon;

                var monCheck = await _service.Query<MonAn>()
                    .Include(m => m.DinhLuong)
                        .ThenInclude(dl => dl.MaNguyenLieuNavigation)
                    .FirstOrDefaultAsync(m => m.MaMon == vSp.MaMon);

                if (monCheck != null && monCheck.DonGia.HasValue)
                {
                    double giaVon = Math.Round(RestaurantCRM.BusinessLogic.Services.KhoService.GiaVonMon(monCheck.DinhLuong), 0);
                    double donGia = monCheck.DonGia.Value;
                    double tienGiam = req.LoaiGiam == "%"
                        ? ((req.GiamToiDa.HasValue && req.GiamToiDa.Value > 0) ? Math.Min(donGia * req.GiaTriGiam / 100.0, req.GiamToiDa.Value) : donGia * req.GiaTriGiam / 100.0)
                        : req.GiaTriGiam;
                    double sauGiam = Math.Max(0, donGia - tienGiam);
                    if (giaVon > 0 && sauGiam < giaVon)
                    {
                        return KetQua.BadRequest($"Mức giảm này khiến giá bán sau giảm ({sauGiam:N0} đ) thấp hơn giá vốn định lượng của món '{monCheck.TenMon}' ({giaVon:N0} đ). Vui lòng điều chỉnh lại.");
                    }
                }

                vSp.PhanTramGiam = req.LoaiGiam == "%" ? req.GiaTriGiam : null;
                vSp.TienGiam = req.LoaiGiam == "VND" ? req.GiaTriGiam : null;
                vSp.GiamToiDa = req.LoaiGiam == "%" && req.GiamToiDa > 0 ? req.GiamToiDa : null;
                vSp.SoLuongToiThieu = req.SoLuongToiThieu.Value;

                await _service.SaveChangesAsync();
                return KetQua.Ok<object>(new DuLieuKetQua<KmTheoSp> { Message = "Cập nhật voucher thành công.", Data = vSp });
            }

            return KetQua.NotFound("Không tìm thấy voucher cần cập nhật.");
        }

        public async Task<KetQua<XoaMemKetQua>> XoaVoucherAsync(string id)
        {
            // 1. Kiểm tra KM_THEO_DON_HANG
            var vDon = await _service.Query<KmTheoDonHang>()
                .Include(v => v.HoaDon)
                .FirstOrDefaultAsync(v => v.MaKMDonHang == id || v.MaVoucher == id);

            if (vDon != null)
            {
                if (vDon.HoaDon.Any())
                {
                    int daDung = vDon.HoaDon.Count(h => h.TrangThai != "Cancelled");
                    vDon.SoLuongToiThieu = Math.Max(1, daDung);

                    if (!string.IsNullOrEmpty(vDon.MaVoucher) && !vDon.MaVoucher.StartsWith("[DA_HUY]_"))
                    {
                        string prefix = "[DA_HUY]_";
                        int maxLen = 30 - prefix.Length;
                        string raw = vDon.MaVoucher;
                        vDon.MaVoucher = prefix + (raw.Length > maxLen ? raw.Substring(0, maxLen) : raw);
                    }

                    await _service.SaveChangesAsync();
                    return KetQua.Ok(new XoaMemKetQua
                    {
                        Message = "Voucher này đã có đơn hàng sử dụng nên không thể xóa khỏi CSDL. Hệ thống đã ẨN voucher (chuyển sang trạng thái Đã kết thúc) để bảo toàn lịch sử hóa đơn.",
                        SoftDeleted = true
                    });
                }

                _service.Remove(vDon);
                await _service.SaveChangesAsync();
                return KetQua.Ok(new XoaMemKetQua { Message = "Đã xóa voucher thành công khỏi hệ thống.", SoftDeleted = false });
            }

            // 2. Kiểm tra KM_THEO_LOAI
            var vLoai = await _service.Query<KmTheoLoai>()
                .Include(v => v.ChiTietHoaDon)
                    .ThenInclude(c => c.MaHoaDonNavigation)
                .FirstOrDefaultAsync(v => v.MaKMLoai == id || v.MaVoucher == id);

            if (vLoai != null)
            {
                if (vLoai.ChiTietHoaDon.Any())
                {
                    int daDung = vLoai.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0);
                    vLoai.SoLuongToiThieu = Math.Max(1, daDung);

                    if (!string.IsNullOrEmpty(vLoai.MaVoucher) && !vLoai.MaVoucher.StartsWith("[DA_HUY]_"))
                    {
                        string prefix = "[DA_HUY]_";
                        int maxLen = 30 - prefix.Length;
                        string raw = vLoai.MaVoucher;
                        vLoai.MaVoucher = prefix + (raw.Length > maxLen ? raw.Substring(0, maxLen) : raw);
                    }

                    await _service.SaveChangesAsync();
                    return KetQua.Ok(new XoaMemKetQua
                    {
                        Message = "Voucher này đã có đơn hàng sử dụng nên không thể xóa khỏi CSDL. Hệ thống đã ẨN voucher (chuyển sang trạng thái Đã kết thúc) để bảo toàn lịch sử hóa đơn.",
                        SoftDeleted = true
                    });
                }

                _service.Remove(vLoai);
                await _service.SaveChangesAsync();
                return KetQua.Ok(new XoaMemKetQua { Message = "Đã xóa voucher thành công khỏi hệ thống.", SoftDeleted = false });
            }

            // 3. Kiểm tra KM_THEO_SP
            var vSp = await _service.Query<KmTheoSp>()
                .Include(v => v.ChiTietHoaDon)
                    .ThenInclude(c => c.MaHoaDonNavigation)
                .FirstOrDefaultAsync(v => v.MaKmsp == id || v.MaVoucher == id);

            if (vSp != null)
            {
                if (vSp.ChiTietHoaDon.Any())
                {
                    int daDung = vSp.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0);
                    vSp.SoLuongToiThieu = Math.Max(1, daDung);

                    if (!string.IsNullOrEmpty(vSp.MaVoucher) && !vSp.MaVoucher.StartsWith("[DA_HUY]_"))
                    {
                        string prefix = "[DA_HUY]_";
                        int maxLen = 30 - prefix.Length;
                        string raw = vSp.MaVoucher;
                        vSp.MaVoucher = prefix + (raw.Length > maxLen ? raw.Substring(0, maxLen) : raw);
                    }

                    await _service.SaveChangesAsync();
                    return KetQua.Ok(new XoaMemKetQua
                    {
                        Message = "Voucher này đã có đơn hàng sử dụng nên không thể xóa khỏi CSDL. Hệ thống đã ẨN voucher (chuyển sang trạng thái Đã kết thúc) để bảo toàn lịch sử hóa đơn.",
                        SoftDeleted = true
                    });
                }

                _service.Remove(vSp);
                await _service.SaveChangesAsync();
                return KetQua.Ok(new XoaMemKetQua { Message = "Đã xóa voucher thành công khỏi hệ thống.", SoftDeleted = false });
            }

            return KetQua.NotFound("Không tìm thấy voucher.");
        }

        // ==============================================================
        // 3. DANH SÁCH MÓN ĂN & LOẠI MÓN ĐỂ CHỌN ÁP DỤNG KHUYẾN MÃI
        // ==============================================================

        public async Task<List<MonApDungKhuyenMaiDto>> DanhSachMonApDungAsync()
        {
            var dishes = await _service.Query<MonAn>()
                .Where(m => m.TrangThai != "Discontinued" && m.TrangThai != "Inactive")
                .Include(m => m.DinhLuong)
                    .ThenInclude(dl => dl.MaNguyenLieuNavigation)
                .OrderBy(m => m.TenMon)
                .ToListAsync();

            var result = dishes.Select(m =>
            {
                double giaVon = RestaurantCRM.BusinessLogic.Services.KhoService.GiaVonMon(m.DinhLuong);
                return new MonApDungKhuyenMaiDto
                {
                    MaMon = m.MaMon,
                    TenMon = m.TenMon,
                    DonGia = m.DonGia,
                    MaLoaiMon = m.MaLoaiMon,
                    DuongDanAnh = m.DuongDanAnh,
                    GiaVonUocTinh = Math.Round(giaVon, 0)
                };
            }).ToList();

            return result;
        }

        public async Task<List<LoaiMonRutGonDto>> DanhSachLoaiMonAsync()
        {
            var list = await _service.Query<LoaiMon>()
                .OrderBy(l => l.MaLoaiMon)
                .Select(l => new LoaiMonRutGonDto { MaLoaiMon = l.MaLoaiMon, TenLoaiMon = l.TenLoaiMon })
                .ToListAsync();
            return list;
        }
    }
}
