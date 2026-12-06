using RestaurantCRM.Shared;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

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

        /// <summary>AdminKhuyenMaiController.GetLichSu — lịch sử sử dụng khuyến mãi (lọc theo chương trình / phạm vi / ngày).</summary>
        Task<KetQua<LichSuKhuyenMaiDto>> LichSuSuDungAsync(LichSuKhuyenMaiQuery q);
    }

    public class AdminKhuyenMaiService : IAdminKhuyenMaiService
    {
        private readonly IKhuyenMaiRepository _khuyenMai;
        private readonly IUnitOfWork _uow;

        public AdminKhuyenMaiService(IKhuyenMaiRepository khuyenMai, IUnitOfWork uow)
        {
            _khuyenMai = khuyenMai;
            _uow = uow;
        }

        // ==============================================================
        // 1. QUẢN LÝ CHƯƠNG TRÌNH KHUYẾN MÃI (CAMPAIGN)
        // ==============================================================

        public async Task<List<ChuongTrinhKhuyenMaiDto>> DanhSachChuongTrinhAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var list = await _khuyenMai.DanhSachChuongTrinhAsync();

            // Trạng thái hiển thị là quy tắc nghiệp vụ (theo ngày của chương trình), tính tại đây chứ không trong truy vấn
            return list
                .Select(ct => ct with { TrangThai = TrangThaiTheoNgay(ct.NgayBatDau, ct.NgayKetThuc, today) })
                .ToList();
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

            _khuyenMai.ThemChuongTrinh(ct);
            await _uow.LuuAsync();

            return KetQua.Ok(new DuLieuKetQua<ChuongTrinhKhuyenMai> { Message = "Tạo chương trình khuyến mãi thành công.", Data = ct });
        }

        public async Task<KetQua<DuLieuKetQua<ChuongTrinhKhuyenMai>>> CapNhatChuongTrinhAsync(string id, ChuongTrinhUpdateRequest request)
        {
            var ct = await _khuyenMai.TimChuongTrinhAsync(id);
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

            await _uow.LuuAsync();
            return KetQua.Ok(new DuLieuKetQua<ChuongTrinhKhuyenMai> { Message = "Cập nhật chương trình thành công.", Data = ct });
        }

        public async Task<KetQua<XoaMemKetQua>> XoaChuongTrinhAsync(string id)
        {
            var ct = await _khuyenMai.LayChuongTrinhKemVoucherAsync(id);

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

                await _uow.LuuAsync();
                return KetQua.Ok(new XoaMemKetQua
                {
                    Message = "Chương trình đã từng phát sinh hóa đơn. Hệ thống đã tự động ĐÓNG (kết thúc hiệu lực) chương trình để bảo toàn lịch sử thanh toán.",
                    SoftDeleted = true
                });
            }

            if (ct.KmTheoSp.Any()) _khuyenMai.XoaKmSp(ct.KmTheoSp);
            if (ct.KmTheoLoai.Any()) _khuyenMai.XoaKmLoai(ct.KmTheoLoai);
            if (ct.KmTheoDonHang.Any()) _khuyenMai.XoaKmDon(ct.KmTheoDonHang);

            _khuyenMai.XoaChuongTrinh(ct);
            await _uow.LuuAsync();

            return KetQua.Ok(new XoaMemKetQua { Message = "Đã xóa chương trình thành công.", SoftDeleted = false });
        }

        // ==============================================================
        // 2. QUẢN LÝ VOUCHER (ĐƠN HÀNG, THEO LOẠI, THEO MÓN)
        // ==============================================================

        public async Task<List<VoucherQuanTriDto>> DanhSachVoucherAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            // 1. Voucher toàn đơn (KM_THEO_DON_HANG)
            var rawDon = await _khuyenMai.VoucherDonQuanTriAsync();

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
                TrangThai = TrangThaiMa(v.IsDeleted, v.SoLuongDaDung, v.SoLuongToiDa, v.NgayBatDau, v.NgayKetThuc, today),
                PhanTramGiam = v.PhanTramGiam,
                TienGiam = v.TienGiam,
                GiaTriDonToiThieu = v.GiaTriDonToiThieu,
                GiamToiDa = v.GiamToiDa,
                PhamViApDung = "TOAN_DON",
                MaLoaiMon = (string?)null,
                TenLoaiMon = (string?)null,
                MaMon = (string?)null,
                TenMon = (string?)null,
                HinhThuc = v.PhanTramGiam.HasValue ? $"Giảm {v.PhanTramGiam.Value}%" : $"Giảm {(v.TienGiam ?? 0):N0} đ"
            });

            // 2. Voucher theo loại món (KM_THEO_LOAI)
            var rawLoai = await _khuyenMai.VoucherLoaiQuanTriAsync();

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
                TrangThai = TrangThaiMa(v.IsDeleted, v.SoLuongDaDung, v.SoLuongToiDa, v.NgayBatDau, v.NgayKetThuc, today),
                PhanTramGiam = v.PhanTramGiam,
                TienGiam = v.TienGiam,
                GiaTriDonToiThieu = v.GiaTriDonToiThieu,
                GiamToiDa = v.GiamToiDa,
                PhamViApDung = "THEO_LOAI",
                MaLoaiMon = v.MaLoaiMon,
                TenLoaiMon = v.TenLoaiMon,
                MaMon = (string?)null,
                TenMon = (string?)null,
                HinhThuc = v.GiaTriDonToiThieu.HasValue && v.GiaTriDonToiThieu.Value > 0
                    ? $"Giảm {(v.PhanTramGiam.HasValue ? $"{v.PhanTramGiam.Value}%" : $"{(v.TienGiam ?? 0):N0} đ")} nhóm {v.TenLoaiMon ?? v.MaLoaiMon} (món ≥ {v.GiaTriDonToiThieu.Value:N0} đ)"
                    : $"Giảm {(v.PhanTramGiam.HasValue ? $"{v.PhanTramGiam.Value}%" : $"{(v.TienGiam ?? 0):N0} đ")} nhóm {v.TenLoaiMon ?? v.MaLoaiMon}"
            });

            // 3. Voucher theo món ăn (KM_THEO_SP có MaVoucher)
            var rawMon = await _khuyenMai.VoucherMonQuanTriAsync();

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
                TrangThai = TrangThaiMa(v.IsDeleted, v.SoLuongDaDung, v.SoLuongToiDa, v.NgayBatDau, v.NgayKetThuc, today),
                PhanTramGiam = v.PhanTramGiam,
                TienGiam = v.TienGiam,
                GiaTriDonToiThieu = (double?)null,
                GiamToiDa = v.GiamToiDa,
                PhamViApDung = "THEO_MON",
                MaLoaiMon = (string?)null,
                TenLoaiMon = (string?)null,
                MaMon = v.MaMon,
                TenMon = v.TenMon,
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

            var ct = await _khuyenMai.TimChuongTrinhAsync(req.MaChuongTrinh);
            if (ct == null) return KetQua.NotFound("Chương trình khuyến mãi không tồn tại.");

            var maVoucherUpper = req.MaVoucher.Trim().ToUpper();
            var existsDon = await _khuyenMai.CoVoucherDonMaAsync(maVoucherUpper);
            var existsLoai = await _khuyenMai.CoVoucherLoaiMaAsync(maVoucherUpper);
            var existsSp = await _khuyenMai.CoVoucherSpMaAsync(maVoucherUpper);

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

            if (!req.SoLuongToiDa.HasValue || req.SoLuongToiDa.Value <= 0)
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
                var monCheck = await _khuyenMai.LayMonKemDinhLuongAsync(req);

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
                    SoLuongToiDa = req.SoLuongToiDa.Value
                };

                _khuyenMai.ThemKmSp(voucherSp);
                await _uow.LuuAsync();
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
                    SoLuongToiDa = req.SoLuongToiDa.Value
                };

                _khuyenMai.ThemKmLoai(voucherLoai);
                await _uow.LuuAsync();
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
                    SoLuongToiDa = req.SoLuongToiDa.Value
                };

                _khuyenMai.ThemKmDon(voucherDon);
                await _uow.LuuAsync();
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

            if (!req.SoLuongToiDa.HasValue || req.SoLuongToiDa.Value <= 0)
                return KetQua.BadRequest("Vui lòng nhập số lượng voucher áp dụng lớn hơn 0.");

            var maUpper = !string.IsNullOrWhiteSpace(req.MaVoucher) ? req.MaVoucher.Trim().ToUpper() : null;

            // 1. Kiểm tra KM_THEO_DON_HANG
            var vDon = await _khuyenMai.LayKmDonTheoIdAsync(id);
            if (vDon != null)
            {
                if (!req.GiaTriDonToiThieu.HasValue || req.GiaTriDonToiThieu.Value <= 0)
                    return KetQua.BadRequest("Vui lòng nhập giá trị đơn hàng tối thiểu (VNĐ) lớn hơn 0 cho voucher toàn đơn.");

                if (maUpper != null && maUpper != vDon.MaVoucher)
                {
                    var exists = await _khuyenMai.CoVoucherDonMaKhacAsync(maUpper, vDon)
                              || await _khuyenMai.CoVoucherLoaiMaUpperAsync(maUpper)
                              || await _khuyenMai.CoVoucherSpMaUpperAsync(maUpper);
                    if (exists) return KetQua.BadRequest($"Mã voucher '{maUpper}' đã được sử dụng. Vui lòng chọn mã khác.");
                    vDon.MaVoucher = maUpper;
                }

                if (!string.IsNullOrWhiteSpace(req.MaChuongTrinh))
                {
                    var ct = await _khuyenMai.TimChuongTrinhAsync(req.MaChuongTrinh);
                    if (ct != null) vDon.MaChuongTrinh = req.MaChuongTrinh;
                }

                vDon.PhanTramGiam = req.LoaiGiam == "%" ? req.GiaTriGiam : null;
                vDon.TienGiam = req.LoaiGiam == "VND" ? req.GiaTriGiam : null;
                vDon.GiaTriDonToiThieu = req.GiaTriDonToiThieu.Value;
                vDon.GiamToiDa = req.LoaiGiam == "%" && req.GiamToiDa > 0 ? req.GiamToiDa : null;
                vDon.SoLuongToiDa = req.SoLuongToiDa.Value;

                await _uow.LuuAsync();
                return KetQua.Ok<object>(new DuLieuKetQua<KmTheoDonHang> { Message = "Cập nhật voucher thành công.", Data = vDon });
            }

            // 2. Kiểm tra KM_THEO_LOAI
            var vLoai = await _khuyenMai.LayKmLoaiTheoIdAsync(id);
            if (vLoai != null)
            {
                if (!req.GiaTriDonToiThieu.HasValue || req.GiaTriDonToiThieu.Value <= 0)
                    return KetQua.BadRequest("Vui lòng nhập giá tối thiểu được giảm (VNĐ) lớn hơn 0 cho voucher nhóm món.");

                if (maUpper != null && maUpper != vLoai.MaVoucher)
                {
                    var exists = await _khuyenMai.CoVoucherDonMaUpperAsync(maUpper)
                              || await _khuyenMai.CoVoucherLoaiMaKhacAsync(maUpper, vLoai)
                              || await _khuyenMai.CoVoucherSpMaUpperAsync(maUpper);
                    if (exists) return KetQua.BadRequest($"Mã voucher '{maUpper}' đã được sử dụng. Vui lòng chọn mã khác.");
                    vLoai.MaVoucher = maUpper;
                }

                if (!string.IsNullOrWhiteSpace(req.MaChuongTrinh))
                {
                    var ct = await _khuyenMai.TimChuongTrinhAsync(req.MaChuongTrinh);
                    if (ct != null) vLoai.MaChuongTrinh = req.MaChuongTrinh;
                }

                if (!string.IsNullOrWhiteSpace(req.MaLoaiMon)) vLoai.MaLoaiMon = req.MaLoaiMon;

                vLoai.PhanTramGiam = req.LoaiGiam == "%" ? req.GiaTriGiam : null;
                vLoai.TienGiam = req.LoaiGiam == "VND" ? req.GiaTriGiam : null;
                vLoai.GiaTriDonToiThieu = req.GiaTriDonToiThieu.Value;
                vLoai.GiamToiDa = req.LoaiGiam == "%" && req.GiamToiDa > 0 ? req.GiamToiDa : null;
                vLoai.SoLuongToiDa = req.SoLuongToiDa.Value;

                await _uow.LuuAsync();
                return KetQua.Ok<object>(new DuLieuKetQua<KmTheoLoai> { Message = "Cập nhật voucher thành công.", Data = vLoai });
            }

            // 3. Kiểm tra KM_THEO_SP
            var vSp = await _khuyenMai.LayKmSpTheoIdAsync(id);
            if (vSp != null)
            {
                if (maUpper != null && maUpper != vSp.MaVoucher)
                {
                    var exists = await _khuyenMai.CoVoucherDonMaUpperAsync(maUpper)
                              || await _khuyenMai.CoVoucherLoaiMaUpperAsync(maUpper)
                              || await _khuyenMai.CoVoucherSpMaKhacAsync(maUpper, vSp);
                    if (exists) return KetQua.BadRequest($"Mã voucher '{maUpper}' đã được sử dụng. Vui lòng chọn mã khác.");
                    vSp.MaVoucher = maUpper;
                }

                if (!string.IsNullOrWhiteSpace(req.MaChuongTrinh))
                {
                    var ct = await _khuyenMai.TimChuongTrinhAsync(req.MaChuongTrinh);
                    if (ct != null) vSp.MaChuongTrinh = req.MaChuongTrinh;
                }

                if (!string.IsNullOrWhiteSpace(req.MaMon)) vSp.MaMon = req.MaMon;

                var monCheck = await _khuyenMai.LayMonKemDinhLuongAsync(vSp);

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
                vSp.SoLuongToiDa = req.SoLuongToiDa.Value;

                await _uow.LuuAsync();
                return KetQua.Ok<object>(new DuLieuKetQua<KmTheoSp> { Message = "Cập nhật voucher thành công.", Data = vSp });
            }

            return KetQua.NotFound("Không tìm thấy voucher cần cập nhật.");
        }

        public async Task<KetQua<XoaMemKetQua>> XoaVoucherAsync(string id)
        {
            // 1. Kiểm tra KM_THEO_DON_HANG
            var vDon = await _khuyenMai.LayKmDonKemHoaDonAsync(id);

            if (vDon != null)
            {
                if (vDon.HoaDon.Any())
                {
                    int daDung = vDon.HoaDon.Count(h => h.TrangThai != "Cancelled");
                    vDon.SoLuongToiDa = Math.Max(1, daDung);

                    if (!string.IsNullOrEmpty(vDon.MaVoucher) && !vDon.MaVoucher.StartsWith("[DA_HUY]_"))
                    {
                        string prefix = "[DA_HUY]_";
                        int maxLen = 30 - prefix.Length;
                        string raw = vDon.MaVoucher;
                        vDon.MaVoucher = prefix + (raw.Length > maxLen ? raw.Substring(0, maxLen) : raw);
                    }

                    await _uow.LuuAsync();
                    return KetQua.Ok(new XoaMemKetQua
                    {
                        Message = "Voucher này đã có đơn hàng sử dụng nên không thể xóa khỏi CSDL. Hệ thống đã ẨN voucher (chuyển sang trạng thái Đã kết thúc) để bảo toàn lịch sử hóa đơn.",
                        SoftDeleted = true
                    });
                }

                _khuyenMai.XoaKmDon(vDon);
                await _uow.LuuAsync();
                return KetQua.Ok(new XoaMemKetQua { Message = "Đã xóa voucher thành công khỏi hệ thống.", SoftDeleted = false });
            }

            // 2. Kiểm tra KM_THEO_LOAI
            var vLoai = await _khuyenMai.LayKmLoaiKemChiTietAsync(id);

            if (vLoai != null)
            {
                if (vLoai.ChiTietHoaDon.Any())
                {
                    int daDung = vLoai.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0);
                    vLoai.SoLuongToiDa = Math.Max(1, daDung);

                    if (!string.IsNullOrEmpty(vLoai.MaVoucher) && !vLoai.MaVoucher.StartsWith("[DA_HUY]_"))
                    {
                        string prefix = "[DA_HUY]_";
                        int maxLen = 30 - prefix.Length;
                        string raw = vLoai.MaVoucher;
                        vLoai.MaVoucher = prefix + (raw.Length > maxLen ? raw.Substring(0, maxLen) : raw);
                    }

                    await _uow.LuuAsync();
                    return KetQua.Ok(new XoaMemKetQua
                    {
                        Message = "Voucher này đã có đơn hàng sử dụng nên không thể xóa khỏi CSDL. Hệ thống đã ẨN voucher (chuyển sang trạng thái Đã kết thúc) để bảo toàn lịch sử hóa đơn.",
                        SoftDeleted = true
                    });
                }

                _khuyenMai.XoaKmLoai(vLoai);
                await _uow.LuuAsync();
                return KetQua.Ok(new XoaMemKetQua { Message = "Đã xóa voucher thành công khỏi hệ thống.", SoftDeleted = false });
            }

            // 3. Kiểm tra KM_THEO_SP
            var vSp = await _khuyenMai.LayKmSpKemChiTietAsync(id);

            if (vSp != null)
            {
                if (vSp.ChiTietHoaDon.Any())
                {
                    int daDung = vSp.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0);
                    vSp.SoLuongToiDa = Math.Max(1, daDung);

                    if (!string.IsNullOrEmpty(vSp.MaVoucher) && !vSp.MaVoucher.StartsWith("[DA_HUY]_"))
                    {
                        string prefix = "[DA_HUY]_";
                        int maxLen = 30 - prefix.Length;
                        string raw = vSp.MaVoucher;
                        vSp.MaVoucher = prefix + (raw.Length > maxLen ? raw.Substring(0, maxLen) : raw);
                    }

                    await _uow.LuuAsync();
                    return KetQua.Ok(new XoaMemKetQua
                    {
                        Message = "Voucher này đã có đơn hàng sử dụng nên không thể xóa khỏi CSDL. Hệ thống đã ẨN voucher (chuyển sang trạng thái Đã kết thúc) để bảo toàn lịch sử hóa đơn.",
                        SoftDeleted = true
                    });
                }

                _khuyenMai.XoaKmSp(vSp);
                await _uow.LuuAsync();
                return KetQua.Ok(new XoaMemKetQua { Message = "Đã xóa voucher thành công khỏi hệ thống.", SoftDeleted = false });
            }

            return KetQua.NotFound("Không tìm thấy voucher.");
        }

        // ==============================================================
        // 3. DANH SÁCH MÓN ĂN & LOẠI MÓN ĐỂ CHỌN ÁP DỤNG KHUYẾN MÃI
        // ==============================================================

        public async Task<List<MonApDungKhuyenMaiDto>> DanhSachMonApDungAsync()
        {
            var dishes = await _khuyenMai.DanhSachMonApDungAsync(TrangThaiMon.NgungKinhDoanh);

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
            var list = await _khuyenMai.DanhSachLoaiMonAsync();
            return list;
        }

        // ==============================================================
        // 4. LỊCH SỬ SỬ DỤNG KHUYẾN MÃI
        // ==============================================================

        private static readonly string[] PhamViHopLe = { "TOAN_DON", "THEO_LOAI", "THEO_MON" };

        private const string TtDaKetThuc = TrangThaiKhuyenMai.DaKetThuc;
        private static readonly string[] TrangThaiHopLe = TrangThaiKhuyenMai.HopLe;

        /// <summary>Trạng thái theo khoảng ngày của chương trình (cùng quy tắc danh sách chương trình).</summary>
        private static string TrangThaiTheoNgay(DateOnly? ngayBatDau, DateOnly? ngayKetThuc, DateOnly today)
            => TrangThaiKhuyenMai.TheoNgay(ngayBatDau, ngayKetThuc, today);

        /// <summary>
        /// Trạng thái của 1 mã khuyến mãi: đã hủy hoặc hết lượt → Đã kết thúc; còn lại theo ngày của chương trình.
        /// Dùng chung cho màn quản trị voucher và lịch sử sử dụng.
        /// </summary>
        private static string TrangThaiMa(bool daHuy, int soLuongDaDung, int? soLuongToiDa, DateOnly? ngayBatDau, DateOnly? ngayKetThuc, DateOnly today)
        {
            if (daHuy) return TtDaKetThuc;
            if (soLuongToiDa != null && soLuongToiDa > 0 && soLuongDaDung >= soLuongToiDa.Value) return TtDaKetThuc;
            return TrangThaiTheoNgay(ngayBatDau, ngayKetThuc, today);
        }

        /// <summary>Chuẩn hóa tham số trạng thái: rỗng → null; khớp không phân biệt hoa thường → giá trị chuẩn; sai → "" (báo lỗi).</summary>
        private static string? ChuanHoaTrangThai(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            return TrangThaiHopLe.FirstOrDefault(t => string.Equals(t, s.Trim(), StringComparison.OrdinalIgnoreCase)) ?? "";
        }

        public async Task<KetQua<LichSuKhuyenMaiDto>> LichSuSuDungAsync(LichSuKhuyenMaiQuery q)
        {
            q ??= new LichSuKhuyenMaiQuery();

            // Chuẩn hóa bộ lọc tại đây; repository nhận giá trị đã sạch.
            var boLoc = new LichSuKhuyenMaiQuery
            {
                MaChuongTrinh = string.IsNullOrWhiteSpace(q.MaChuongTrinh) ? null : q.MaChuongTrinh.Trim(),
                PhamVi = string.IsNullOrWhiteSpace(q.PhamVi) ? null : q.PhamVi.Trim().ToUpperInvariant(),
                TuNgay = q.TuNgay,
                DenNgay = q.DenNgay,
                TrangThaiChuongTrinh = ChuanHoaTrangThai(q.TrangThaiChuongTrinh),
                TrangThaiMa = ChuanHoaTrangThai(q.TrangThaiMa)
            };

            if (boLoc.TuNgay.HasValue && boLoc.DenNgay.HasValue && boLoc.TuNgay.Value.Date > boLoc.DenNgay.Value.Date)
                return KetQua.BadRequest("Từ ngày không được lớn hơn đến ngày.");

            if (boLoc.PhamVi != null && !PhamViHopLe.Contains(boLoc.PhamVi))
                return KetQua.BadRequest("Phạm vi áp dụng không hợp lệ (TOAN_DON, THEO_LOAI, THEO_MON).");

            if (boLoc.TrangThaiChuongTrinh == "" || boLoc.TrangThaiMa == "")
                return KetQua.BadRequest($"Trạng thái không hợp lệ ({string.Join(", ", TrangThaiHopLe)}).");

            var today = DateOnly.FromDateTime(DateTime.Now);
            var tho = await _khuyenMai.LichSuSuDungAsync(boLoc);

            // Quy tắc: lượt dùng thuộc đơn đã hủy không tính vào thống kê (giống cách đếm lượt đã dùng của voucher).
            // Gắn cờ + trạng thái cho từng dòng để client chỉ hiển thị, không tự giữ quy tắc.
            var ds = tho.Select(x => new LuotDungKhuyenMaiDto
                {
                    MaHoaDon = x.MaHoaDon,
                    ThoiGian = x.ThoiGian,
                    MaKhachHang = x.MaKhachHang,
                    TenKhachHang = x.TenKhachHang,
                    TenNhanVien = x.TenNhanVien,
                    TrangThaiDon = x.TrangThaiDon,
                    MaChuongTrinh = x.MaChuongTrinh,
                    TenChuongTrinh = x.TenChuongTrinh,
                    MaKmvoucher = x.MaKmvoucher,
                    MaVoucher = x.MaVoucher,
                    PhamViApDung = x.PhamViApDung,
                    TenMon = x.TenMon,
                    SoLuong = x.SoLuong,
                    TienGiam = x.TienGiam,
                    TongThanhToan = x.TongThanhToan,
                    TinhVaoTong = x.TrangThaiDon != "Cancelled",
                    TrangThaiChuongTrinh = TrangThaiTheoNgay(x.NgayBatDau, x.NgayKetThuc, today),
                    TrangThaiMa = TrangThaiMa(x.IsDeleted, x.SoLuongDaDung, x.SoLuongToiDa, x.NgayBatDau, x.NgayKetThuc, today)
                })
                .Where(x => boLoc.TrangThaiChuongTrinh == null || x.TrangThaiChuongTrinh == boLoc.TrangThaiChuongTrinh)
                .Where(x => boLoc.TrangThaiMa == null || x.TrangThaiMa == boLoc.TrangThaiMa)
                .ToList();

            var hopLe = ds.Where(x => x.TinhVaoTong).ToList();

            return KetQua.Ok(new LichSuKhuyenMaiDto
            {
                SoLuotDung = hopLe.Count,
                SoHoaDon = hopLe.Select(x => x.MaHoaDon).Distinct().Count(),
                SoKhach = hopLe.Where(x => !string.IsNullOrEmpty(x.MaKhachHang)).Select(x => x.MaKhachHang).Distinct().Count(),
                TongTienGiam = hopLe.Sum(x => x.TienGiam),
                DanhSach = ds
            });
        }
    }
}
