using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Helpers;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoaDonController : ControllerBase
    {
        private readonly RestaurantCRM.BusinessLogic.Services.IRestaurantService _service;
        private readonly RestaurantCRM.BusinessLogic.Services.IKhoService _khoService;
        private readonly ILogger<HoaDonController> _logger;

        public HoaDonController(RestaurantCRM.BusinessLogic.Services.IRestaurantService service, RestaurantCRM.BusinessLogic.Services.IKhoService khoService, ILogger<HoaDonController> logger)
        {
            _service = service;
            _khoService = khoService;
            _logger = logger;
        }

        /// <summary>Số phần tối đa của 1 dòng món trong 1 đơn.</summary>
        private const int SoLuongToiDaMoiDong = 999;

        /// <summary>Kết quả kiểm tra các dòng món của một đơn (dùng chung cho KiemTraGioHang và CreateOrder).</summary>
        private sealed class PhanTichDon
        {
            public List<CartItemErrorDetail> Loi { get; } = new();

            /// <summary>Món hợp lệ theo mã (không phân biệt hoa thường), đã Include định lượng + nguyên liệu.</summary>
            public Dictionary<string, MonAn> Mon { get; } = new(StringComparer.OrdinalIgnoreCase);

            /// <summary>Tổng số phần theo món (gộp các dòng trùng món).</summary>
            public Dictionary<string, int> SoLuongTheoMon { get; } = new(StringComparer.OrdinalIgnoreCase);

            /// <summary>Tổng nguyên liệu cần dùng cho cả đơn, theo mã nguyên liệu.</summary>
            public Dictionary<string, decimal> CanDung { get; } = new(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Kiểm tra từng dòng món: số lượng 1..999, món tồn tại, đang bán, có giá, có định lượng,
        /// không dùng nguyên liệu đã ngừng sử dụng. Gom tổng nguyên liệu cần dùng cho các dòng hợp lệ.
        /// </summary>
        private async Task<PhanTichDon> PhanTichDonAsync(List<OrderItemRequest> items)
        {
            var kq = new PhanTichDon();
            var maMons = items.Where(i => !string.IsNullOrWhiteSpace(i.MaMon)).Select(i => i.MaMon.Trim()).Distinct().ToList();
            var dsMon = await _service.Query<MonAn>()
                .Include(m => m.DinhLuong)
                    .ThenInclude(dl => dl.MaNguyenLieuNavigation)
                .Where(m => maMons.Contains(m.MaMon))
                .ToListAsync();

            foreach (var item in items)
            {
                var maMon = item.MaMon?.Trim() ?? "";
                var monAn = dsMon.FirstOrDefault(m => string.Equals(m.MaMon, maMon, StringComparison.OrdinalIgnoreCase));
                string? lyDo = null;

                if (monAn == null)
                    lyDo = $"Không tìm thấy món ăn với mã '{maMon}' trong hệ thống.";
                else if (item.SoLuong <= 0 || item.SoLuong > SoLuongToiDaMoiDong)
                    lyDo = $"Số lượng món '{monAn.TenMon}' phải từ 1 đến {SoLuongToiDaMoiDong} phần.";
                else if (string.Equals(monAn.TrangThai, "Discontinued", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(monAn.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase))
                    lyDo = $"Món '{monAn.TenMon}' hiện đã ngừng kinh doanh.";
                else if (string.Equals(monAn.TrangThai, "OutOfStock", StringComparison.OrdinalIgnoreCase))
                    lyDo = $"Món '{monAn.TenMon}' hiện tạm hết hàng.";
                else if (!monAn.DonGia.HasValue || monAn.DonGia.Value <= 0)
                    lyDo = $"Món '{monAn.TenMon}' chưa có giá bán, tạm thời chưa thể phục vụ.";
                else if (!monAn.DinhLuong.Any())
                    lyDo = $"Món '{monAn.TenMon}' chưa có công thức định lượng, tạm thời chưa thể phục vụ.";
                else
                {
                    var nlNgung = monAn.DinhLuong.FirstOrDefault(dl =>
                        dl.MaNguyenLieuNavigation == null ||
                        string.Equals(dl.MaNguyenLieuNavigation.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase));
                    if (nlNgung != null)
                        lyDo = $"Món '{monAn.TenMon}' tạm ngừng phục vụ (nguyên liệu '{nlNgung.MaNguyenLieuNavigation?.TenNguyenLieu ?? nlNgung.MaNguyenLieu}' đã ngừng sử dụng).";
                }

                if (lyDo != null)
                {
                    kq.Loi.Add(new CartItemErrorDetail
                    {
                        MaMon = maMon,
                        TenMon = monAn?.TenMon ?? "Món không xác định",
                        SoLuongYeuCau = item.SoLuong,
                        SoLuongKhaDung = 0,
                        LyDo = lyDo
                    });
                    continue;
                }

                kq.Mon[monAn!.MaMon] = monAn;
                kq.SoLuongTheoMon[monAn.MaMon] = kq.SoLuongTheoMon.GetValueOrDefault(monAn.MaMon) + item.SoLuong;
                foreach (var dl in monAn.DinhLuong)
                {
                    kq.CanDung[dl.MaNguyenLieu] = kq.CanDung.GetValueOrDefault(dl.MaNguyenLieu) + item.SoLuong * dl.SoLuongCan;
                }
            }
            return kq;
        }

        // POST: api/HoaDon/KiemTraGioHang - Kiểm tra tính khả dụng và số lượng món ăn trước khi vào thanh toán
        // (chỉ đọc, không giữ hàng: quyết định cuối cùng là lúc tạo đơn, khi kho bị khóa và trừ thật).
        [HttpPost("KiemTraGioHang")]
        public async Task<IActionResult> KiemTraGioHang([FromBody] CartCheckRequest request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                return Ok(new CartCheckResult { HopLe = true });
            }

            var pt = await PhanTichDonAsync(request.Items);
            var result = new CartCheckResult { HopLe = !pt.Loi.Any() };
            result.ChiTietLoi.AddRange(pt.Loi);

            // Kiểm tra tồn kho nguyên vật liệu cho tổng cả giỏ (các món dùng chung nguyên liệu được cộng dồn)
            if (pt.CanDung.Any())
            {
                var dsMaNl = pt.CanDung.Keys.ToList();
                var ton = await _service.Query<NguyenLieu>().AsNoTracking()
                    .Where(nl => dsMaNl.Contains(nl.MaNguyenLieu))
                    .ToDictionaryAsync(nl => nl.MaNguyenLieu, nl => nl.SoLuongTon ?? 0, StringComparer.OrdinalIgnoreCase);

                var thieu = pt.CanDung.Where(kv => ton.GetValueOrDefault(kv.Key) < kv.Value).Select(kv => kv.Key).ToList();
                if (thieu.Any())
                {
                    result.HopLe = false;
                    var monDaBao = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    // Từng món riêng lẻ: số phần tối đa nấu được từ tồn hiện có
                    foreach (var (maMon, soLuong) in pt.SoLuongTheoMon)
                    {
                        var monAn = pt.Mon[maMon];
                        int maxSuat = (int)monAn.DinhLuong.Min(dl =>
                            dl.SoLuongCan <= 0 ? 0 : Math.Floor(ton.GetValueOrDefault(dl.MaNguyenLieu) / dl.SoLuongCan));
                        if (maxSuat < 0) maxSuat = 0;

                        if (soLuong > maxSuat)
                        {
                            monDaBao.Add(maMon);
                            result.ChiTietLoi.Add(new CartItemErrorDetail
                            {
                                MaMon = monAn.MaMon,
                                TenMon = monAn.TenMon,
                                SoLuongYeuCau = soLuong,
                                SoLuongKhaDung = maxSuat,
                                LyDo = maxSuat > 0
                                    ? $"Món '{monAn.TenMon}' chỉ còn tối đa {maxSuat} phần (bạn đang chọn {soLuong} phần)."
                                    : $"Món '{monAn.TenMon}' hiện đã hết nguyên liệu để phục vụ."
                            });
                        }
                    }

                    // Từng món đều đủ nhưng cộng chung lại thì thiếu (các món dùng chung nguyên liệu)
                    foreach (var maNl in thieu)
                    {
                        var monDung = pt.Mon.Values.FirstOrDefault(m => !monDaBao.Contains(m.MaMon)
                            && m.DinhLuong.Any(dl => string.Equals(dl.MaNguyenLieu, maNl, StringComparison.OrdinalIgnoreCase)));
                        if (monDung == null) continue;

                        monDaBao.Add(monDung.MaMon);
                        var tenNl = monDung.DinhLuong.First(dl => string.Equals(dl.MaNguyenLieu, maNl, StringComparison.OrdinalIgnoreCase))
                            .MaNguyenLieuNavigation?.TenNguyenLieu ?? maNl;
                        result.ChiTietLoi.Add(new CartItemErrorDetail
                        {
                            MaMon = monDung.MaMon,
                            TenMon = monDung.TenMon,
                            SoLuongYeuCau = pt.SoLuongTheoMon[monDung.MaMon],
                            SoLuongKhaDung = 0,
                            LyDo = $"Giỏ hàng có nhiều món cùng dùng nguyên liệu '{tenNl}' và tổng cộng vượt quá lượng còn trong kho. Vui lòng giảm bớt số lượng."
                        });
                    }
                }
            }

            if (!result.HopLe)
            {
                var messages = result.ChiTietLoi.Select(c => c.LyDo).Where(m => !string.IsNullOrEmpty(m)).Distinct();
                result.ThongBao = string.Join(" ", messages);
            }

            return Ok(result);
        }

        private sealed class Tier1PromoContext
        {
            public List<KmTheoSp> DishPromos { get; } = new();
            public List<KmTheoLoai> CategoryPromos { get; } = new();
            public Dictionary<string, int> RemainingSp { get; } = new(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, int> RemainingLoai { get; } = new(StringComparer.OrdinalIgnoreCase);
        }

        private static double TinhMucGiamDonVi(double donGiaGoc, double? phanTram, double? tienGiam, double? giamToiDa)
        {
            double disc = 0;
            if (phanTram.HasValue && phanTram.Value > 0)
                disc = donGiaGoc * phanTram.Value / 100.0;
            else if (tienGiam.HasValue && tienGiam.Value > 0)
                disc = tienGiam.Value;

            if (giamToiDa.HasValue && giamToiDa.Value > 0 && disc > giamToiDa.Value)
                disc = giamToiDa.Value;

            return Math.Round(Math.Max(0, disc), 0);
        }

        private async Task<Tier1PromoContext> LoadActiveTier1PromosAsync(
            DateOnly today,
            bool lockRows = false,
            IEnumerable<MonAn>? targetDishes = null)
        {
            if (lockRows && targetDishes != null)
            {
                var dsMaMon = targetDishes.Select(m => m.MaMon).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                var dsMaLoai = targetDishes
                    .Where(m => !string.IsNullOrEmpty(m.MaLoaiMon))
                    .Select(m => m.MaLoaiMon!)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                // Khóa các dòng khuyến mãi liên quan theo thứ tự mã tăng dần để tránh race condition & deadlock
                var spIdsToLock = await _service.Query<KmTheoSp>()
                    .Where(c => c.MaMon != null && dsMaMon.Contains(c.MaMon)
                             && (c.MaVoucher == null || !c.MaVoucher.StartsWith("[DA_HUY]_")))
                    .OrderBy(c => c.MaKmsp)
                    .Select(c => c.MaKmsp)
                    .ToListAsync();

                foreach (var maKmsp in spIdsToLock)
                {
                    await _service.Query<KmTheoSp>()
                        .Where(c => c.MaKmsp == maKmsp)
                        .ExecuteUpdateAsync(u => u.SetProperty(c => c.SoLuongToiThieu, c => c.SoLuongToiThieu));
                }

                if (dsMaLoai.Any())
                {
                    var loaiIdsToLock = await _service.Query<KmTheoLoai>()
                        .Where(c => dsMaLoai.Contains(c.MaLoaiMon)
                                 && (c.MaVoucher == null || !c.MaVoucher.StartsWith("[DA_HUY]_")))
                        .OrderBy(c => c.MaKMLoai)
                        .Select(c => c.MaKMLoai)
                        .ToListAsync();

                    foreach (var maKmLoai in loaiIdsToLock)
                    {
                        await _service.Query<KmTheoLoai>()
                            .Where(c => c.MaKMLoai == maKmLoai)
                            .ExecuteUpdateAsync(u => u.SetProperty(c => c.SoLuongToiThieu, c => c.SoLuongToiThieu));
                    }
                }
            }

            var dishPromos = await _service.Query<KmTheoSp>()
                .Include(c => c.MaChuongTrinhNavigation)
                .Include(c => c.ChiTietHoaDon)
                    .ThenInclude(ct => ct.MaHoaDonNavigation)
                .Where(c => c.MaChuongTrinhNavigation != null
                         && (c.MaVoucher == null || !c.MaVoucher.StartsWith("[DA_HUY]_"))
                         && ((c.PhanTramGiam.HasValue && c.PhanTramGiam > 0) || (c.TienGiam.HasValue && c.TienGiam > 0))
                         && (c.MaChuongTrinhNavigation.NgayBatDau == null || c.MaChuongTrinhNavigation.NgayBatDau <= today)
                         && (c.MaChuongTrinhNavigation.NgayKetThuc == null || c.MaChuongTrinhNavigation.NgayKetThuc >= today))
                .AsNoTracking()
                .ToListAsync();

            var categoryPromos = await _service.Query<KmTheoLoai>()
                .Include(c => c.MaChuongTrinhNavigation)
                .Include(c => c.ChiTietHoaDon)
                    .ThenInclude(ct => ct.MaHoaDonNavigation)
                .Where(c => c.MaChuongTrinhNavigation != null
                         && (c.MaVoucher == null || !c.MaVoucher.StartsWith("[DA_HUY]_"))
                         && ((c.PhanTramGiam.HasValue && c.PhanTramGiam > 0) || (c.TienGiam.HasValue && c.TienGiam > 0))
                         && (c.MaChuongTrinhNavigation.NgayBatDau == null || c.MaChuongTrinhNavigation.NgayBatDau <= today)
                         && (c.MaChuongTrinhNavigation.NgayKetThuc == null || c.MaChuongTrinhNavigation.NgayKetThuc >= today))
                .AsNoTracking()
                .ToListAsync();

            var ctx = new Tier1PromoContext();

            foreach (var p in dishPromos)
            {
                int remaining = int.MaxValue;
                if (p.SoLuongToiThieu.HasValue && p.SoLuongToiThieu.Value > 0)
                {
                    int daDung = p.ChiTietHoaDon
                        .Where(ct => ct.MaHoaDonNavigation != null && ct.MaHoaDonNavigation.TrangThai != "Cancelled")
                        .Sum(ct => ct.SoLuong ?? 0);
                    remaining = Math.Max(0, p.SoLuongToiThieu.Value - daDung);
                }

                if (remaining > 0)
                {
                    ctx.DishPromos.Add(p);
                    ctx.RemainingSp[p.MaKmsp] = remaining;
                }
            }

            foreach (var p in categoryPromos)
            {
                int remaining = int.MaxValue;
                if (p.SoLuongToiThieu.HasValue && p.SoLuongToiThieu.Value > 0)
                {
                    int daDung = p.ChiTietHoaDon
                        .Where(ct => ct.MaHoaDonNavigation != null && ct.MaHoaDonNavigation.TrangThai != "Cancelled")
                        .Sum(ct => ct.SoLuong ?? 0);
                    remaining = Math.Max(0, p.SoLuongToiThieu.Value - daDung);
                }

                if (remaining > 0)
                {
                    ctx.CategoryPromos.Add(p);
                    ctx.RemainingLoai[p.MaKMLoai] = remaining;
                }
            }

            return ctx;
        }

        private static (double ChosenDiscount, string? MaKmsp, string? MaKmLoai) ChonKhuyenMaiTang1TuDong(
            MonAn monAn, double donGiaGoc, Tier1PromoContext ctx)
        {
            double discountSP = 0;
            KmTheoSp? bestDishPromo = null;
            foreach (var p in ctx.DishPromos.Where(p => string.Equals(p.MaMon, monAn.MaMon, StringComparison.OrdinalIgnoreCase)))
            {
                if (ctx.RemainingSp.GetValueOrDefault(p.MaKmsp) <= 0) continue;
                double disc = TinhMucGiamDonVi(donGiaGoc, p.PhanTramGiam, p.TienGiam, p.GiamToiDa);
                if (disc > discountSP) { discountSP = disc; bestDishPromo = p; }
            }

            double discountLoai = 0;
            KmTheoLoai? bestCategoryPromo = null;
            if (!string.IsNullOrEmpty(monAn.MaLoaiMon))
            {
                foreach (var p in ctx.CategoryPromos.Where(p => string.Equals(p.MaLoaiMon, monAn.MaLoaiMon, StringComparison.OrdinalIgnoreCase)))
                {
                    if (ctx.RemainingLoai.GetValueOrDefault(p.MaKMLoai) <= 0) continue;
                    if (p.GiaTriDonToiThieu.HasValue && donGiaGoc < p.GiaTriDonToiThieu.Value) continue;
                    double disc = TinhMucGiamDonVi(donGiaGoc, p.PhanTramGiam, p.TienGiam, p.GiamToiDa);
                    if (disc > discountLoai) { discountLoai = disc; bestCategoryPromo = p; }
                }
            }

            if (discountSP >= discountLoai && discountSP > 0 && bestDishPromo != null)
                return (discountSP, bestDishPromo.MaKmsp, null);
            if (discountLoai > discountSP && discountLoai > 0 && bestCategoryPromo != null)
                return (discountLoai, null, bestCategoryPromo.MaKMLoai);

            return (0, null, null);
        }

        /// <summary>
        /// Phân bổ quỹ suất khuyến mãi Tầng 1 theo mô hình Per-unit:
        /// chỉ giảm tối đa đúng số suất còn lại trong quỹ; các phần vượt quỹ tự động tách thành dòng nguyên giá.
        /// </summary>
        private static (List<ChiTietHoaDon> Lines, string? Error) PhanBoDongMonTang1(
            MonAn monAn,
            int soLuong,
            double giaVonMon,
            string? requestedDishVoucher,
            Tier1PromoContext ctx,
            string? maHoaDon)
        {
            var lines = new List<ChiTietHoaDon>();
            double donGiaGoc = monAn.DonGia!.Value;
            int conLai = soLuong;
            bool checkedRequestedVoucher = false;

            while (conLai > 0)
            {
                double chosenDiscount = 0;
                string? maKmsp = null;
                string? maKmLoai = null;

                if (!checkedRequestedVoucher && !string.IsNullOrWhiteSpace(requestedDishVoucher))
                {
                    checkedRequestedVoucher = true;
                    var reqCode = requestedDishVoucher.Trim();

                    var matchSp = ctx.DishPromos.FirstOrDefault(p =>
                        string.Equals(p.MaMon, monAn.MaMon, StringComparison.OrdinalIgnoreCase) &&
                        ctx.RemainingSp.GetValueOrDefault(p.MaKmsp) > 0 &&
                        (string.Equals(p.MaVoucher, reqCode, StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(p.MaKmsp, reqCode, StringComparison.OrdinalIgnoreCase)));

                    if (matchSp != null)
                    {
                        double disc = TinhMucGiamDonVi(donGiaGoc, matchSp.PhanTramGiam, matchSp.TienGiam, matchSp.GiamToiDa);
                        if (disc > 0) { chosenDiscount = disc; maKmsp = matchSp.MaKmsp; }
                    }
                    else if (!string.IsNullOrEmpty(monAn.MaLoaiMon))
                    {
                        var matchLoai = ctx.CategoryPromos.FirstOrDefault(p =>
                            string.Equals(p.MaLoaiMon, monAn.MaLoaiMon, StringComparison.OrdinalIgnoreCase) &&
                            ctx.RemainingLoai.GetValueOrDefault(p.MaKMLoai) > 0 &&
                            (!p.GiaTriDonToiThieu.HasValue || donGiaGoc >= p.GiaTriDonToiThieu.Value) &&
                            (string.Equals(p.MaVoucher, reqCode, StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(p.MaKMLoai, reqCode, StringComparison.OrdinalIgnoreCase)));

                        if (matchLoai != null)
                        {
                            double disc = TinhMucGiamDonVi(donGiaGoc, matchLoai.PhanTramGiam, matchLoai.TienGiam, matchLoai.GiamToiDa);
                            if (disc > 0) { chosenDiscount = disc; maKmLoai = matchLoai.MaKMLoai; }
                        }
                    }

                    if (chosenDiscount <= 0)
                    {
                        return (lines, $"Ưu đãi '{reqCode}' của món '{monAn.TenMon}' đã hết hạn, hết suất hoặc không còn hợp lệ. Vui lòng tải lại thực đơn và giá mới nhất.");
                    }
                }
                else
                {
                    (chosenDiscount, maKmsp, maKmLoai) = ChonKhuyenMaiTang1TuDong(monAn, donGiaGoc, ctx);
                }

                int suatApDung;
                if (chosenDiscount > 0 && maKmsp != null)
                {
                    int rem = ctx.RemainingSp.GetValueOrDefault(maKmsp);
                    suatApDung = Math.Min(conLai, rem);
                    if (rem != int.MaxValue) ctx.RemainingSp[maKmsp] = rem - suatApDung;
                }
                else if (chosenDiscount > 0 && maKmLoai != null)
                {
                    int rem = ctx.RemainingLoai.GetValueOrDefault(maKmLoai);
                    suatApDung = Math.Min(conLai, rem);
                    if (rem != int.MaxValue) ctx.RemainingLoai[maKmLoai] = rem - suatApDung;
                }
                else
                {
                    suatApDung = conLai;
                    chosenDiscount = 0;
                    maKmsp = null;
                    maKmLoai = null;
                }

                // Chốt chặn giá vốn BOM chống bán lỗ trên từng đĩa món
                double donGiaSauGiam = Math.Max(0, donGiaGoc - chosenDiscount);
                if (chosenDiscount > 0 && giaVonMon > 0 && donGiaSauGiam < giaVonMon)
                {
                    chosenDiscount = Math.Max(0, Math.Floor(donGiaGoc - giaVonMon));
                    donGiaSauGiam = donGiaGoc - chosenDiscount;
                }

                double tienGiamMon = chosenDiscount * suatApDung;
                double thanhTien = donGiaSauGiam * suatApDung;

                lines.Add(new ChiTietHoaDon
                {
                    MaChiTiet = maHoaDon != null ? "CT" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper() : "",
                    MaHoaDon = maHoaDon,
                    MaMon = monAn.MaMon,
                    MaKmsp = chosenDiscount > 0 ? maKmsp : null,
                    MaKmLoai = chosenDiscount > 0 ? maKmLoai : null,
                    TenMon = monAn.TenMon,
                    SoLuong = suatApDung,
                    DonGiaGoc = donGiaGoc,
                    DonGiaSauGiam = donGiaSauGiam,
                    TienGiamMon = tienGiamMon,
                    ThanhTien = thanhTien,
                    GiaVon = giaVonMon
                });

                conLai -= suatApDung;
            }

            return (lines, null);
        }

        // POST: api/HoaDon/TinhTienGioHang - Tính tạm tính, phân bổ quỹ suất giảm món & voucher toàn đơn (kèm chốt chặn giá vốn BOM)
        [HttpPost("TinhTienGioHang")]
        public async Task<IActionResult> TinhTienGioHang([FromBody] CartPreviewRequest request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                return Ok(new CartPreviewResult());
            }

            var pt = await PhanTichDonAsync(request.Items);
            if (!pt.Mon.Any())
            {
                return Ok(new CartPreviewResult());
            }

            var today = DateOnly.FromDateTime(DateTime.Now);
            var promoCtx = await LoadActiveTier1PromosAsync(today, lockRows: false);

            var previewLines = new List<(ChiTietHoaDon Line, MonAn Mon)>();
            var chiTietPreview = new List<CartPreviewItemResult>();
            double tongTienHang = 0;

            foreach (var item in request.Items)
            {
                var maMonKey = item.MaMon?.Trim() ?? "";
                if (!pt.Mon.TryGetValue(maMonKey, out var monAn) || !monAn.DonGia.HasValue) continue;

                double giaVonMon = Math.Round(RestaurantCRM.BusinessLogic.Services.KhoService.GiaVonMon(monAn.DinhLuong), 2);
                var (allocatedLines, _) = PhanBoDongMonTang1(monAn, item.SoLuong, giaVonMon, item.MaVoucherMon, promoCtx, maHoaDon: null);

                int soLuongDuocGiam = 0;
                double tienGiamTong = 0;
                double thanhTienTong = 0;
                double donGiaSauGiamMin = monAn.DonGia.Value;

                foreach (var line in allocatedLines)
                {
                    previewLines.Add((line, monAn));
                    tongTienHang += line.ThanhTien ?? 0;
                    thanhTienTong += line.ThanhTien ?? 0;
                    tienGiamTong += line.TienGiamMon ?? 0;
                    if ((line.TienGiamMon ?? 0) > 0)
                    {
                        soLuongDuocGiam += line.SoLuong ?? 0;
                        if ((line.DonGiaSauGiam ?? donGiaSauGiamMin) < donGiaSauGiamMin)
                            donGiaSauGiamMin = line.DonGiaSauGiam ?? donGiaSauGiamMin;
                    }
                }

                chiTietPreview.Add(new CartPreviewItemResult
                {
                    MaMon = monAn.MaMon,
                    SoLuong = item.SoLuong,
                    SoLuongDuocGiam = soLuongDuocGiam,
                    DonGiaGoc = monAn.DonGia.Value,
                    DonGiaSauGiam = soLuongDuocGiam > 0 ? donGiaSauGiamMin : monAn.DonGia.Value,
                    TienGiamMon = tienGiamTong,
                    ThanhTien = thanhTienTong
                });
            }

            var previewHoaDon = new HoaDon
            {
                TongTienHang = tongTienHang,
                TongThanhToan = tongTienHang,
                TienGiamVoucher = 0
            };

            string? voucherError = null;
            var voucherCode = request.MaKmvoucher?.Trim();
            if (!string.IsNullOrEmpty(voucherCode))
            {
                voucherError = await ApplyVoucherAsync(previewHoaDon, voucherCode, previewLines, tongTienHang, today, lockRow: false);
            }

            return Ok(new CartPreviewResult
            {
                TongTienHang = previewHoaDon.TongTienHang ?? 0,
                TienGiamVoucher = voucherError == null ? (previewHoaDon.TienGiamVoucher ?? 0) : 0,
                TongThanhToan = voucherError == null ? (previewHoaDon.TongThanhToan ?? tongTienHang) : tongTienHang,
                VoucherHopLe = voucherError == null,
                ThongBaoVoucher = voucherError,
                ChiTiet = chiTietPreview
            });
        }

        /// <summary>Kiểm tra nhanh điều kiện cơ bản của voucher toàn đơn trước khi mở transaction và khóa kho.</summary>
        private async Task<string?> KiemTraVoucherCoBanAsync(string code, DateOnly today)
        {
            var vDon = await _service.Query<KmTheoDonHang>().AsNoTracking()
                .Include(v => v.MaChuongTrinhNavigation)
                .FirstOrDefaultAsync(v => v.MaVoucher == code || v.MaKMDonHang == code);

            if (vDon == null)
            {
                bool isTier1Code = await _service.Query<KmTheoLoai>().AsNoTracking()
                    .AnyAsync(v => v.MaVoucher == code || (v.MaKMLoai == code && v.MaVoucher != null && v.MaVoucher != ""))
                    || await _service.Query<KmTheoSp>().AsNoTracking()
                    .AnyAsync(v => v.MaVoucher == code || (v.MaKmsp == code && v.MaVoucher != null && v.MaVoucher != ""));

                return isTier1Code
                    ? "Ưu đãi theo món / loại món đã được tự động áp dụng trực tiếp vào từng phần món. Ô mã giảm giá chỉ dùng cho voucher toàn đơn hàng."
                    : "Mã voucher không tồn tại.";
            }

            var ct = vDon.MaChuongTrinhNavigation;
            if (ct == null) return "Chương trình khuyến mãi không tồn tại.";
            if (vDon.MaVoucher != null && vDon.MaVoucher.StartsWith("[DA_HUY]_"))
                return "Mã voucher này đã bị ẩn hoặc hủy áp dụng.";
            if (ct.NgayBatDau.HasValue && today < ct.NgayBatDau.Value) return "Chương trình khuyến mãi chưa bắt đầu.";
            if (ct.NgayKetThuc.HasValue && today > ct.NgayKetThuc.Value) return "Mã voucher đã hết hạn sử dụng.";
            if ((!vDon.PhanTramGiam.HasValue || vDon.PhanTramGiam <= 0) && (!vDon.TienGiam.HasValue || vDon.TienGiam <= 0))
                return "Voucher không còn hiệu lực giảm giá.";
            return null;
        }

        // POST: api/HoaDon - Tạo đơn hàng mới (bắt buộc đăng nhập)
        //  * Nhân viên (App): đơn tại quầy, mã nhân viên lấy từ token.
        //  * Khách hàng (Web): đơn đặt online, mã khách lấy từ token; không thể tự gán nhân viên để bỏ qua thanh toán.
        [HttpPost]
        [Authorize(Roles = VaiTroToken.NhanVien + "," + VaiTroToken.KhachHang)]
        public async Task<IActionResult> CreateOrder(OrderRequest request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                return BadRequest("Đơn hàng phải có ít nhất 1 món.");
            }

            // Danh tính chỉ tin token, bỏ qua MaNhanVien / MaKhachHang client gửi lên
            var maTuToken = User.MaNguoiDung();
            if (string.IsNullOrEmpty(maTuToken)) return Unauthorized("Phiên đăng nhập không hợp lệ, vui lòng đăng nhập lại.");
            if (User.IsInRole(VaiTroToken.NhanVien))
            {
                request.MaNhanVien = maTuToken;
            }
            else
            {
                request.MaNhanVien = null;
                request.MaKhachHang = maTuToken;
            }

            // Khách tự đặt đơn (không qua nhân viên) phải có tài khoản đang hoạt động
            if (string.IsNullOrEmpty(request.MaNhanVien) && !string.IsNullOrWhiteSpace(request.MaKhachHang))
            {
                var loiKhach = await RestaurantCRM.BusinessLogic.Helpers.KhachHangValidator.KiemTraHoatDongAsync(_service, request.MaKhachHang);
                if (loiKhach != null) return BadRequest(loiKhach);
            }

            // Kiểm tra dòng món (số lượng, trạng thái, giá, định lượng) trước khi mở transaction
            var pt = await PhanTichDonAsync(request.Items);
            if (pt.Loi.Any())
            {
                return BadRequest(pt.Loi[0].LyDo);
            }

            string? resolvedMaNhanVien = null;
            if (!string.IsNullOrEmpty(request.MaNhanVien))
            {
                resolvedMaNhanVien = await _khoService.TimMaNhanVienAsync(request.MaNhanVien);
                if (resolvedMaNhanVien == null)
                {
                    return BadRequest($"Tài khoản nhân viên '{request.MaNhanVien}' không tồn tại hoặc đã bị khóa.");
                }
            }

            var today = DateOnly.FromDateTime(DateTime.Now);
            var preVoucherCode = request.MaKmvoucher?.Trim();
            if (!string.IsNullOrEmpty(preVoucherCode))
            {
                var preVoucherError = await KiemTraVoucherCoBanAsync(preVoucherCode, today);
                if (preVoucherError != null)
                {
                    return BadRequest(preVoucherError);
                }
            }

            using var transaction = await _service.BeginTransactionAsync();
            try
            {
                var maHoaDon = await RestaurantCRM.BusinessLogic.Services.CodeGenerator.GenerateMaHoaDonAsync(_service);

                var isOnline = string.Equals(request.PhuongThucThanhToan, "online", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(request.PhuongThucThanhToan, "transfer", StringComparison.OrdinalIgnoreCase);

                // Đơn tại quầy (nhân viên lập): khách nhận món và trả tiền ngay → hoàn tất luôn để được tính doanh thu.
                // Đơn khách tự đặt: chờ nhà hàng xác nhận.
                var laDonTaiQuay = !string.IsNullOrEmpty(resolvedMaNhanVien);
                var initialStatus = laDonTaiQuay ? "Completed" : "Pending";
                var thoiDiemTao = DateTime.Now;

                var tenKhachHang = string.IsNullOrWhiteSpace(request.TenKhachHang) ? "Khách mua mang đi" : request.TenKhachHang.Trim();
                if (tenKhachHang.Length > 100) tenKhachHang = tenKhachHang.Substring(0, 100);

                var soDienThoai = request.SoDienThoai?.Trim();
                if (soDienThoai != null && soDienThoai.Length > 15) soDienThoai = soDienThoai.Substring(0, 15);

                var diaChiGiao = string.IsNullOrWhiteSpace(request.DiaChiGiao) ? "Bán mang đi tại quầy" : request.DiaChiGiao.Trim();
                if (diaChiGiao.Length > 255) diaChiGiao = diaChiGiao.Substring(0, 255);

                var hoaDon = new HoaDon
                {
                    MaHoaDon = maHoaDon,
                    MaKhachHang = string.IsNullOrWhiteSpace(request.MaKhachHang) ? null : request.MaKhachHang,
                    MaNhanVien = resolvedMaNhanVien,
                    TenKhachHang = tenKhachHang,
                    SoDienThoai = soDienThoai,
                    DiaChiGiao = diaChiGiao,
                    NgayDat = thoiDiemTao,
                    NgayHoanTat = laDonTaiQuay ? thoiDiemTao : null,
                    TrangThai = initialStatus,
                    TongTienHang = 0,
                    TongThanhToan = 0,
                    TienGiamVoucher = 0
                };

                _service.Add(hoaDon);

                double tongTienHang = 0;
                var createdLines = new List<(ChiTietHoaDon Line, MonAn Mon)>();

                // Bước 1-3: Xuất kho qua KhoService: khóa từng nguyên liệu (mã tăng dần), kiểm tra đủ tồn,
                // trừ tồn và ghi sổ kho XUAT_BAN. Thiếu thì rollback toàn bộ.
                var xuatKho = await _khoService.XuatChoHoaDonAsync(maHoaDon, pt.CanDung, resolvedMaNhanVien);
                if (xuatKho.Loi != null)
                {
                    await transaction.RollbackAsync();
                    return BadRequest(xuatKho.Loi);
                }

                // Bước 4: Khóa & phân bổ Tầng 1 theo mô hình Quỹ suất ưu đãi (Per-unit)
                var promoCtx = await LoadActiveTier1PromosAsync(today, lockRows: true, targetDishes: pt.Mon.Values);

                foreach (var item in request.Items)
                {
                    var monAn = pt.Mon[item.MaMon.Trim()];
                    if (!monAn.DonGia.HasValue) continue;

                    double giaVonMon = Math.Round(monAn.DinhLuong.Sum(dl => (double)dl.SoLuongCan * xuatKho.GiaXuat.GetValueOrDefault(dl.MaNguyenLieu)), 2);
                    var (allocatedLines, allocError) = PhanBoDongMonTang1(monAn, item.SoLuong, giaVonMon, item.MaVoucherMon, promoCtx, maHoaDon);
                    if (allocError != null)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(allocError);
                    }

                    foreach (var chiTiet in allocatedLines)
                    {
                        _service.Add(chiTiet);
                        createdLines.Add((chiTiet, monAn));
                        tongTienHang += chiTiet.ThanhTien ?? 0;
                    }
                }

                hoaDon.TongTienHang = tongTienHang;
                hoaDon.TongThanhToan = tongTienHang;

                // Bước 5: Áp dụng Tầng 2 - Voucher toàn đơn hàng. Server tự tính, không tin số tiền từ client.
                var voucherCode = request.MaKmvoucher?.Trim();
                if (!string.IsNullOrEmpty(voucherCode))
                {
                    var voucherError = await ApplyVoucherAsync(hoaDon, voucherCode, createdLines, tongTienHang, today, lockRow: true);
                    if (voucherError != null)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(voucherError);
                    }
                }

                // Số tiền server tính phải khớp số khách đã được báo, không thì không ghi đơn (tránh thu X nhưng lưu Y)
                if (request.TongThanhToanDuKien.HasValue &&
                    Math.Abs((hoaDon.TongThanhToan ?? 0) - request.TongThanhToanDuKien.Value) >= 1)
                {
                    await transaction.RollbackAsync();
                    return Conflict($"Giá hoặc ưu đãi vừa thay đổi: tổng thanh toán hiện là {hoaDon.TongThanhToan ?? 0:N0} đ " +
                                    $"(đã báo khách {request.TongThanhToanDuKien.Value:N0} đ). Đơn chưa được tạo, vui lòng xác nhận lại với khách.");
                }

                // Luôn luôn lưu lại bản ghi phương thức thanh toán cho đơn hàng (COD hoặc Online/Tại quầy)
                string phuongThucTen;
                string trangThaiThanhToan;
                DateTime? ngayThanhToan;

                if (!string.IsNullOrEmpty(resolvedMaNhanVien))
                {
                    phuongThucTen = !string.IsNullOrWhiteSpace(request.PhuongThucThanhToan)
                        ? request.PhuongThucThanhToan
                        : "Tiền mặt (Tại quầy)";
                    trangThaiThanhToan = "Paid";
                    ngayThanhToan = DateTime.Now;
                }
                else if (isOnline)
                {
                    phuongThucTen = "Chuyển khoản (QR / Ngân hàng)";
                    trangThaiThanhToan = "Pending";
                    ngayThanhToan = null;
                }
                else
                {
                    phuongThucTen = "Tiền mặt khi nhận hàng (COD)";
                    trangThaiThanhToan = "Pending";
                    ngayThanhToan = null;
                }

                if (!string.IsNullOrEmpty(phuongThucTen) && phuongThucTen.Length > 30)
                {
                    phuongThucTen = phuongThucTen.Substring(0, 30);
                }

                var thanhToan = new ThanhToan
                {
                    // TT + 16 ký tự hex ngẫu nhiên (18/20 ký tự): không trùng khi nhiều đơn tạo cùng giây
                    MaThanhToan = "TT" + Guid.NewGuid().ToString("N").Substring(0, 16).ToUpper(),
                    MaHoaDon = maHoaDon,
                    PhuongThuc = phuongThucTen,
                    TrangThai = trangThaiThanhToan,
                    NgayThanhToan = ngayThanhToan,
                    SoTien = hoaDon.TongThanhToan
                };
                _service.Add(thanhToan);

                // Lưu lại lịch sử trạng thái
                var logNote = !string.IsNullOrEmpty(resolvedMaNhanVien)
                    ? "Đơn hàng mang đi/tại quầy do nhân viên tạo, đã thu tiền và hoàn tất."
                    : (isOnline
                        ? "Đơn hàng mới được tạo (Khách đã chọn chuyển khoản, đang chờ nhân viên nhà hàng xác nhận)"
                        : "Đơn hàng mới được tạo (Khách chọn thanh toán tiền mặt khi nhận hàng COD, đang chờ nhân viên nhà hàng xác nhận)");

                var lichSu = new LichSuTrangThai
                {
                    MaLichSu = "LS" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    MaHoaDon = maHoaDon,
                    TrangThai = initialStatus,
                    ThoiGian = DateTime.Now,
                    GhiChu = logNote
                };
                _service.Add(lichSu);

                await _service.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Đặt hàng thành công",
                    maHoaDon = hoaDon.MaHoaDon,
                    tongTienHang = hoaDon.TongTienHang,
                    tienGiamVoucher = hoaDon.TienGiamVoucher,
                    tongThanhToan = hoaDon.TongThanhToan
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Tạo đơn hàng thất bại (nhân viên: {MaNhanVien}, khách: {MaKhachHang})", resolvedMaNhanVien, request.MaKhachHang);
                return StatusCode(500, "Không thể tạo đơn hàng do lỗi hệ thống. Đơn chưa được ghi nhận, vui lòng thử lại.");
            }
        }

        /// <summary>
        /// Kiểm tra và áp dụng voucher toàn đơn (TOAN_DON) cho hóa đơn. Trả về thông báo lỗi nếu mã không hợp lệ, ngược lại trả null.
        /// </summary>
        private async Task<string?> ApplyVoucherAsync(
            HoaDon hoaDon, string code,
            List<(ChiTietHoaDon Line, MonAn Mon)> lines, double tongTienHang, DateOnly today, bool lockRow = true)
        {
            var vDon = await _service.Query<KmTheoDonHang>()
                .Include(v => v.MaChuongTrinhNavigation)
                .FirstOrDefaultAsync(v => v.MaVoucher == code || v.MaKMDonHang == code);

            if (vDon == null)
            {
                bool isTier1Code = await _service.Query<KmTheoLoai>().AsNoTracking()
                    .AnyAsync(v => v.MaVoucher == code || (v.MaKMLoai == code && v.MaVoucher != null && v.MaVoucher != ""))
                    || await _service.Query<KmTheoSp>().AsNoTracking()
                    .AnyAsync(v => v.MaVoucher == code || (v.MaKmsp == code && v.MaVoucher != null && v.MaVoucher != ""));

                return isTier1Code
                    ? "Ưu đãi theo món / loại món đã được tự động áp dụng trực tiếp vào từng phần món. Ô mã giảm giá chỉ dùng cho voucher toàn đơn hàng."
                    : "Mã voucher không tồn tại.";
            }

            var ct = vDon.MaChuongTrinhNavigation;
            var maKm = vDon.MaKMDonHang;
            if (lockRow)
            {
                await _service.Query<KmTheoDonHang>()
                    .Where(v => v.MaKMDonHang == maKm)
                    .ExecuteUpdateAsync(u => u.SetProperty(v => v.SoLuongToiThieu, v => v.SoLuongToiThieu));
            }
            int daDung = await _service.Query<HoaDon>().CountAsync(h => h.MaKMDonHang == maKm && h.TrangThai != "Cancelled");

            // Kiểm tra hiệu lực chung
            if (ct == null) return "Chương trình khuyến mãi không tồn tại.";
            if (vDon.MaVoucher != null && vDon.MaVoucher.StartsWith("[DA_HUY]_"))
                return "Mã voucher này đã bị ẩn hoặc hủy áp dụng.";
            if (ct.NgayBatDau.HasValue && today < ct.NgayBatDau.Value) return "Chương trình khuyến mãi chưa bắt đầu.";
            if (ct.NgayKetThuc.HasValue && today > ct.NgayKetThuc.Value) return "Mã voucher đã hết hạn sử dụng.";
            if (vDon.SoLuongToiThieu.HasValue && vDon.SoLuongToiThieu.Value > 0 && daDung >= vDon.SoLuongToiThieu.Value)
                return "Mã voucher này đã hết lượt sử dụng.";
            if ((!vDon.PhanTramGiam.HasValue || vDon.PhanTramGiam <= 0) && (!vDon.TienGiam.HasValue || vDon.TienGiam <= 0))
                return "Voucher không còn hiệu lực giảm giá.";
            if (vDon.GiaTriDonToiThieu.HasValue && vDon.GiaTriDonToiThieu.Value > 0 && tongTienHang < vDon.GiaTriDonToiThieu.Value)
                return $"Mã này yêu cầu giá trị đơn hàng tối thiểu {vDon.GiaTriDonToiThieu.Value:N0} đ.";

            double tienGiam = TinhMucGiamDonVi(tongTienHang, vDon.PhanTramGiam, vDon.TienGiam, vDon.GiamToiDa);
            tienGiam = Math.Min(tienGiam, tongTienHang);

            // Chốt chặn bảo vệ tổng giá vốn BOM cho toàn hóa đơn (giá vốn từng dòng đã chốt lúc xuất kho)
            double totalCogs = lines.Sum(l => (l.Line.GiaVon ?? 0) * (l.Line.SoLuong ?? 1));
            if (totalCogs > 0 && (tongTienHang - tienGiam) < totalCogs)
            {
                double safeDiscount = Math.Max(0, tongTienHang - totalCogs);
                if (tienGiam > safeDiscount)
                {
                    tienGiam = Math.Round(safeDiscount, 0);
                }
            }

            hoaDon.TienGiamVoucher = tienGiam;
            hoaDon.TongThanhToan = Math.Max(0, tongTienHang - tienGiam);
            hoaDon.MaKMDonHang = vDon.MaKMDonHang;

            return null;
        }

        // PUT: api/HoaDon/{id}/HuyDon - Khách hàng hủy đơn của chính mình (chỉ khi Pending)
        [HttpPut("{id}/HuyDon")]
        [Authorize(Roles = VaiTroToken.KhachHang)]
        public async Task<IActionResult> CancelOrder(string id)
        {
            // Mã khách lấy từ token (không nhận qua query string), nên không hủy được đơn của người khác
            var maKhachHang = User.MaNguoiDung();
            var hoaDon = await _service.Query<HoaDon>()
                .Include(d => d.ThanhToan)
                .FirstOrDefaultAsync(d => d.MaHoaDon == id && d.MaKhachHang == maKhachHang);

            if (hoaDon == null)
                return NotFound("Không tìm thấy đơn hàng của bạn.");

            if (hoaDon.TrangThai != "Pending")
                return BadRequest("Đơn hàng đã được xác nhận hoặc đang xử lý, không thể tự hủy.");

            using var transaction = await _service.BeginTransactionAsync();
            try
            {
                // Khóa đơn rồi đọc lại trạng thái mới nhất: nhân viên có thể vừa xác nhận đơn, hoặc khách bấm hủy 2 lần
                var trangThaiMoiNhat = await _khoService.KhoaHoaDonAsync(id);
                if (trangThaiMoiNhat != "Pending")
                {
                    await transaction.RollbackAsync();
                    return BadRequest("Đơn hàng đã được xác nhận hoặc đang xử lý, không thể tự hủy.");
                }

                // Hoàn kho theo sổ kho: cộng lại đúng số đã xuất cho đơn này
                await _khoService.HoanTheoHoaDonAsync(id, null, $"Hoàn kho do khách tự hủy đơn {id}");
                hoaDon.TrangThai = "Cancelled";

                // Đồng bộ trạng thái thanh toán khi hủy đơn (Pending -> Failed, Paid -> Refunded theo CK_THANH_TOAN_trangThai)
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

                var lichSu = new LichSuTrangThai
                {
                    MaLichSu = "LS" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    MaHoaDon = id,
                    TrangThai = "Cancelled",
                    ThoiGian = DateTime.Now,
                    GhiChu = "Khách hàng tự hủy đơn"
                };
                _service.Add(lichSu);

                await _service.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Hủy đơn hàng thành công.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Khách {MaKhachHang} hủy đơn {MaHoaDon} thất bại", maKhachHang, id);
                return StatusCode(500, "Không thể hủy đơn do lỗi hệ thống, vui lòng thử lại.");
            }
        }

        // GET: api/HoaDon/LichSu/{maKhachHang} - Lấy lịch sử đơn hàng của khách
        [HttpGet("LichSu/{maKhachHang}")]
        [Authorize(Roles = VaiTroToken.NhanVien + "," + VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetLichSuHoaDon(string maKhachHang)
        {
            // Khách chỉ xem được lịch sử của chính mình; nhân viên xem được của mọi khách
            if (!User.IsInRole(VaiTroToken.NhanVien) &&
                !string.Equals(User.MaNguoiDung(), maKhachHang, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            var hoaDons = await _service.Query<HoaDon>()
                .Where(d => d.MaKhachHang == maKhachHang)
                .OrderByDescending(d => d.NgayDat)
                .AsNoTracking()
                .Select(d => new
                {
                    d.MaHoaDon,
                    NgayDat = d.NgayDat,
                    d.TrangThai,
                    d.TongThanhToan,
                    SoMon = d.ChiTietHoaDon.Sum(c => c.SoLuong)
                })
                .ToListAsync();

            return Ok(hoaDons);
        }

        // GET: api/HoaDon/{id} - Lấy chi tiết một đơn hàng
        [HttpGet("{id}")]
        [Authorize(Roles = VaiTroToken.NhanVien + "," + VaiTroToken.KhachHang)]
        public async Task<IActionResult> GetChiTietHoaDon(string id)
        {
            var hoaDon = await _service.Query<HoaDon>()
                .Include(d => d.ChiTietHoaDon)
                    .ThenInclude(c => c.MaMonNavigation)
                .Include(d => d.ThanhToan)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.MaHoaDon == id);

            // Khách chỉ xem được đơn của mình (đơn người khác trả 404 như không tồn tại, tránh dò mã đơn)
            if (hoaDon == null ||
                (!User.IsInRole(VaiTroToken.NhanVien) &&
                 !string.Equals(hoaDon.MaKhachHang, User.MaNguoiDung(), StringComparison.OrdinalIgnoreCase)))
            {
                return NotFound("Không tìm thấy đơn hàng.");
            }

            var result = new
            {
                hoaDon.MaHoaDon,
                NgayDat = hoaDon.NgayDat,
                hoaDon.TrangThai,
                hoaDon.DiaChiGiao,
                hoaDon.TongTienHang,
                hoaDon.TienGiamVoucher,
                hoaDon.TongThanhToan,
                PhuongThucThanhToan = hoaDon.ThanhToan.FirstOrDefault()?.PhuongThuc ?? "COD",
                ChiTiet = hoaDon.ChiTietHoaDon.Select(c => new
                {
                    c.MaMon,
                    TenMon = c.MaMonNavigation?.TenMon ?? c.TenMon,
                    DuongDanAnh = c.MaMonNavigation?.DuongDanAnh,
                    c.SoLuong,
                    DonGiaGoc = c.DonGiaGoc ?? c.DonGiaSauGiam ?? 0,
                    c.DonGiaSauGiam,
                    TienGiamMon = c.TienGiamMon ?? Math.Max(0, ((c.DonGiaGoc ?? c.DonGiaSauGiam ?? 0) - (c.DonGiaSauGiam ?? 0)) * (c.SoLuong ?? 1)),
                    ThanhTien = c.ThanhTien ?? ((c.DonGiaSauGiam ?? c.DonGiaGoc ?? 0) * (c.SoLuong ?? 1))
                })
            };

            return Ok(result);
        }
    }
}
