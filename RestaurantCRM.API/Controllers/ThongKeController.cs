using RestaurantCRM.BusinessLogic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantCRM.API.DTOs;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ThongKeController : ControllerBase
    {
        private readonly RestaurantCRM.BusinessLogic.Services.IRestaurantService _service;

        public ThongKeController(RestaurantCRM.BusinessLogic.Services.IRestaurantService service)
        {
            _service = service;
        }

        private static DateTime? NgayGhiNhan(HoaDon h) => h.NgayHoanTat ?? h.NgayDat;

        /// <summary>
        /// Tính doanh thu thực thu của từng dòng chi tiết trong hóa đơn (đã trừ khuyến mãi tầng 1 và phân bổ voucher tầng 2).
        /// Voucher toàn đơn chia theo tỷ lệ ThanhTien; tổng doanh thu các dòng luôn khớp với HoaDon.TongThanhToan.
        /// </summary>
        private static Dictionary<string, double> TinhDoanhThuThucThuTheoDong(HoaDon hd)
        {
            var result = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            var lines = hd.ChiTietHoaDon?.ToList();
            if (lines == null || lines.Count == 0) return result;

            foreach (var ct in lines)
            {
                double tt = ct.ThanhTien ?? ((ct.DonGiaSauGiam ?? ct.DonGiaGoc ?? 0) * (ct.SoLuong ?? 1));
                result[ct.MaChiTiet] = tt;
            }

            double sumLines = result.Values.Sum();
            double tongTienHang = (hd.TongTienHang.HasValue && hd.TongTienHang.Value > 0) ? hd.TongTienHang.Value : sumLines;
            double tongThanhToan = hd.TongThanhToan ?? tongTienHang;
            double tienGiamVoucher = Math.Max(0, tongTienHang - tongThanhToan);

            if (tienGiamVoucher <= 0 || sumLines <= 0)
            {
                return result;
            }

            // Voucher toàn đơn: phân bổ đều theo tỷ lệ ThanhTien
            double ratio = tongTienHang > 0 ? (tongThanhToan / tongTienHang) : 1.0;
            foreach (var ct in lines)
            {
                result[ct.MaChiTiet] = result[ct.MaChiTiet] * ratio;
            }
            return result;
        }

        // GET: api/ThongKe/DoanhThuTheoThang - Lấy dữ liệu vẽ biểu đồ doanh thu theo năm
        [HttpGet("DoanhThuTheoThang")]
        public async Task<IActionResult> GetDoanhThuTheoThang([FromQuery] int nam)
        {
            if (nam <= 0) nam = DateTime.Now.Year;

            var startDate = new DateTime(nam, 1, 1);
            var endDate = new DateTime(nam + 1, 1, 1);

            var hoaDonsTrongNam = await _service.Query<HoaDon>()
                .Where(d => (d.NgayHoanTat ?? d.NgayDat) >= startDate && (d.NgayHoanTat ?? d.NgayDat) < endDate
                            && (d.TrangThai == "Completed" || d.TrangThai == "Hoàn thành"))
                .Select(d => new { Ngay = d.NgayHoanTat ?? d.NgayDat, d.TongThanhToan })
                .ToListAsync();

            var doanhThuTheoThang = Enumerable.Range(1, 12).Select(thang => new
            {
                Thang = thang,
                DoanhThu = hoaDonsTrongNam
                    .Where(d => d.Ngay.HasValue && d.Ngay.Value.Month == thang)
                    .Sum(d => d.TongThanhToan ?? 0)
            }).ToList();

            return Ok(doanhThuTheoThang);
        }

        // GET: api/ThongKe/MonBanChay - Lấy danh sách các món ăn bán chạy nhất
        [HttpGet("MonBanChay")]
        public async Task<IActionResult> GetMonBanChay([FromQuery] int top = 5)
        {
            var query = await _service.Query<ChiTietHoaDon>()
                .Where(c => c.MaHoaDonNavigation != null 
                            && (c.MaHoaDonNavigation.TrangThai == "Completed" || c.MaHoaDonNavigation.TrangThai == "Hoàn thành"))
                .Select(c => new { c.MaMon, TenMon = c.MaMonNavigation != null ? c.MaMonNavigation.TenMon : "Không xác định", c.SoLuong })
                .ToListAsync();

            var monBanChay = query
                .GroupBy(c => new { c.MaMon, c.TenMon })
                .Select(g => new
                {
                    MaMon = g.Key.MaMon,
                    TenMon = g.Key.TenMon,
                    TongSoLuongBan = g.Sum(c => c.SoLuong ?? 0)
                })
                .OrderByDescending(x => x.TongSoLuongBan)
                .Take(top)
                .ToList();

            return Ok(monBanChay);
        }

        // GET: api/ThongKe/DashboardMetrics - Lấy tổng hợp số liệu theo thời gian thực cho Dashboard
        [HttpGet("DashboardMetrics")]
        public async Task<IActionResult> GetDashboardMetrics()
        {
            var now = DateTime.Now;
            var startOfDay = DateTime.Today;
            var endOfDay = startOfDay.AddDays(1);
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            // 1. Phân hệ Hệ thống
            var soMonAn = await _service.Query<MonAn>().CountAsync();
            var soNhaCungCap = await _service.Query<NhaCungCap>().CountAsync();
            var soPhieuNhapThangNay = await _service.Query<PhieuNhapHang>()
                .CountAsync(p => p.NgayNhap >= startOfMonth);
            var soTaiKhoan = await _service.Query<NhanVien>().CountAsync();

            // 2. Phân hệ Vận Hành (ghi nhận doanh thu theo ngày hoàn tất, fallback ngày đặt cho dữ liệu cũ)
            var hoaDonsHoanThanhHomNay = await _service.Query<HoaDon>()
                .Where(d => (d.TrangThai == "Completed" || d.TrangThai == "Hoàn thành")
                            && (d.NgayHoanTat ?? d.NgayDat) >= startOfDay
                            && (d.NgayHoanTat ?? d.NgayDat) < endOfDay)
                .Select(d => d.TongThanhToan)
                .ToListAsync();

            var doanhThuHomNay = hoaDonsHoanThanhHomNay.Sum(t => t ?? 0);

            var donChoXuLy = await _service.Query<HoaDon>()
                .CountAsync(d => d.TrangThai == "Pending" || d.TrangThai == "Chờ xử lý");

            var donDangGiao = await _service.Query<HoaDon>()
                .CountAsync(d => d.TrangThai == "Delivering" || d.TrangThai == "Đang giao"
                              || d.TrangThai == "Preparing" || d.TrangThai == "Đang chuẩn bị");

            var donHoanThanhHomNay = hoaDonsHoanThanhHomNay.Count;

            // 3. Phân hệ Khách hàng
            var tongKhachHang = await _service.Query<KhachHang>().CountAsync();
            // Tính cả đánh giá đã ẩn: ẩn chỉ để không hiện trên website, không được làm đẹp số liệu nội bộ
            var danhGias = _service.Query<DanhGia>();
            var diemDanhGiaTb = await danhGias.AnyAsync()
                ? await danhGias.AverageAsync(d => (double?)d.SoSao) ?? 5.0
                : 5.0;
            var tongDanhGia = await danhGias.CountAsync();
            // Khách sửa đánh giá sau lần trả lời gần nhất của nhà hàng
            var soDanhGiaSuaSauPhanHoi = await danhGias.CountAsync(d =>
                d.NgayCapNhat != null && d.TraLoiDanhGia.Any() &&
                d.NgayCapNhat > d.TraLoiDanhGia.Max(t => t.NgayGui));
            // CSDL lưu 'Open' (CK_KHAO_SAT_trangThai); không tính bộ hồ sơ sở thích (luôn Open)
            var khaoSatDangMo = await _service.Query<KhaoSat>().ChiKhaoSatThuong()
                .CountAsync(k => k.TrangThai == "Open");

            return Ok(new
            {
                // Hệ thống
                SoMonAn = soMonAn,
                SoNhaCungCap = soNhaCungCap,
                SoPhieuNhapThangNay = soPhieuNhapThangNay,
                SoTaiKhoan = soTaiKhoan,

                // Vận Hành
                DoanhThuHomNay = doanhThuHomNay,
                DonChoXuLy = donChoXuLy,
                DonDangGiao = donDangGiao,
                DonHoanThanhHomNay = donHoanThanhHomNay,

                // Khách hàng
                TongKhachHang = tongKhachHang,
                DiemDanhGiaTb = Math.Round(diemDanhGiaTb, 1),
                TongDanhGia = tongDanhGia,
                SoDanhGiaSuaSauPhanHoi = soDanhGiaSuaSauPhanHoi,
                KhaoSatDangMo = khaoSatDangMo
            });
        }

        // GET: api/ThongKe/PhanTichKhachHang - Báo cáo phân tích cơ cấu độ tuổi, giới tính và sở thích món ăn
        [HttpGet("PhanTichKhachHang")]
        public async Task<IActionResult> GetPhanTichKhachHang()
        {
            var khachHangs = await _service.Query<KhachHang>()
                .Select(k => new { k.MaKhachHang, k.NgaySinh, k.GioiTinh })
                .ToListAsync();

            var today = DateOnly.FromDateTime(DateTime.Today);
            int tongKhachHang = khachHangs.Count;

            // 1. Phân tích nhóm tuổi
            int duoi18 = 0;
            int tu18Den24 = 0;
            int tu25Den34 = 0;
            int tu35Den50 = 0;
            int tren50 = 0;
            int chuaCapNhatTuoi = 0;
            int tongTuoi = 0;
            int coNgaySinh = 0;

            foreach (var k in khachHangs)
            {
                if (!k.NgaySinh.HasValue)
                {
                    chuaCapNhatTuoi++;
                    continue;
                }

                var dob = k.NgaySinh.Value;
                int tuoi = today.Year - dob.Year;
                if (dob > today.AddYears(-tuoi)) tuoi--;

                if (tuoi < 0 || tuoi > 130)
                {
                    chuaCapNhatTuoi++;
                    continue;
                }

                tongTuoi += tuoi;
                coNgaySinh++;

                if (tuoi < 18) duoi18++;
                else if (tuoi <= 24) tu18Den24++;
                else if (tuoi <= 34) tu25Den34++;
                else if (tuoi <= 50) tu35Den50++;
                else tren50++;
            }

            double RoundPct(int count) => tongKhachHang > 0 ? Math.Round((double)count / tongKhachHang * 100, 1) : 0;

            var dsDoTuoi = new List<NhomDoTuoiDto>
            {
                new NhomDoTuoiDto { TenNhom = "< 18", MoTa = "Học sinh / Dưới 18 tuổi", SoLuong = duoi18, TyLe = RoundPct(duoi18) },
                new NhomDoTuoiDto { TenNhom = "18 - 24", MoTa = "Sinh viên / Giới trẻ", SoLuong = tu18Den24, TyLe = RoundPct(tu18Den24) },
                new NhomDoTuoiDto { TenNhom = "25 - 34", MoTa = "Nhân viên văn phòng / Trẻ", SoLuong = tu25Den34, TyLe = RoundPct(tu25Den34) },
                new NhomDoTuoiDto { TenNhom = "35 - 50", MoTa = "Trung niên / Gia đình", SoLuong = tu35Den50, TyLe = RoundPct(tu35Den50) },
                new NhomDoTuoiDto { TenNhom = "> 50", MoTa = "Lớn tuổi", SoLuong = tren50, TyLe = RoundPct(tren50) },
                new NhomDoTuoiDto { TenNhom = "Chưa rõ", MoTa = "Chưa cập nhật ngày sinh", SoLuong = chuaCapNhatTuoi, TyLe = RoundPct(chuaCapNhatTuoi) }
            };

            // 2. Phân tích giới tính
            var genderGroups = khachHangs
                .GroupBy(k => string.IsNullOrWhiteSpace(k.GioiTinh) ? "Chưa rõ" : k.GioiTinh.Trim())
                .Select(g => new GioiTinhStatDto
                {
                    TenGioiTinh = g.Key,
                    SoLuong = g.Count(),
                    TyLe = RoundPct(g.Count())
                })
                .OrderByDescending(x => x.SoLuong)
                .ToList();

            // 3. Phân tích sở thích món ăn (lấy từ các hóa đơn hoàn thành, doanh thu thực thu đã phân bổ voucher)
            var hoaDonHoanThanh = await _service.Query<HoaDon>()
                .Include(h => h.ChiTietHoaDon)
                    .ThenInclude(c => c.MaMonNavigation)
                        .ThenInclude(m => m.MaLoaiMonNavigation)
                .Where(h => h.TrangThai == "Completed" || h.TrangThai == "Hoàn thành")
                .AsNoTracking()
                .ToListAsync();

            var chiTiets = new List<(string? MaMon, string TenMon, string TenLoaiMon, int SoLuong, double DoanhThuThucThu)>();
            foreach (var hd in hoaDonHoanThanh)
            {
                var dtTheoDong = TinhDoanhThuThucThuTheoDong(hd);
                foreach (var c in hd.ChiTietHoaDon)
                {
                    chiTiets.Add((
                        c.MaMon,
                        c.TenMon ?? (c.MaMonNavigation != null ? c.MaMonNavigation.TenMon : "Món chưa xác định"),
                        (c.MaMonNavigation != null && c.MaMonNavigation.MaLoaiMonNavigation != null)
                            ? c.MaMonNavigation.MaLoaiMonNavigation.TenLoaiMon
                            : "Khác",
                        c.SoLuong ?? 1,
                        dtTheoDong.GetValueOrDefault(c.MaChiTiet, 0)
                    ));
                }
            }

            int tongSoLuongMonGoi = chiTiets.Sum(c => c.SoLuong);

            var topMonUaThich = chiTiets
                .GroupBy(c => new { c.MaMon, c.TenMon, c.TenLoaiMon })
                .Select(g =>
                {
                    int sl = g.Sum(x => x.SoLuong);
                    double doanhThu = g.Sum(x => x.DoanhThuThucThu);
                    double tyLe = tongSoLuongMonGoi > 0 ? Math.Round((double)sl / tongSoLuongMonGoi * 100, 1) : 0;
                    return new MonUaThichDto
                    {
                        MaMon = g.Key.MaMon ?? string.Empty,
                        TenMon = g.Key.TenMon ?? "Không xác định",
                        TenLoaiMon = g.Key.TenLoaiMon ?? "Khác",
                        SoLuongGoi = sl,
                        DoanhThu = Math.Round(doanhThu, 0),
                        TyLeUaThich = tyLe
                    };
                })
                .OrderByDescending(x => x.SoLuongGoi)
                .Take(12)
                .ToList();

            var response = new PhanTichKhachHangResponse
            {
                TongKhachHang = tongKhachHang,
                KhachHangCoNgaySinh = coNgaySinh,
                DoTuoiTrungBinh = coNgaySinh > 0 ? Math.Round((double)tongTuoi / coNgaySinh, 1) : 0,
                DoTuoi = dsDoTuoi,
                GioiTinh = genderGroups,
                TopMonUaThich = topMonUaThich
            };

            return Ok(response);
        }

        // GET: api/ThongKe/BaoCaoDoanhThuTheoQuy - Báo cáo tổng hợp chu kỳ Quý/Năm
        [HttpGet("BaoCaoDoanhThuTheoQuy")]
        public async Task<IActionResult> GetBaoCaoDoanhThuTheoQuy([FromQuery] int nam)
        {
            if (nam <= 0) nam = DateTime.Now.Year;

            // 1. Lấy danh sách các năm có hóa đơn hoàn tất hoặc phiếu nhập phát sinh
            var danhSachNamHoaDon = await _service.Query<HoaDon>()
                .Where(h => (h.NgayHoanTat ?? h.NgayDat).HasValue)
                .Select(h => (h.NgayHoanTat ?? h.NgayDat)!.Value.Year)
                .Distinct()
                .ToListAsync();

            var danhSachNamPhieuNhap = await _service.Query<PhieuNhapHang>()
                .Where(p => p.NgayNhap.HasValue)
                .Select(p => p.NgayNhap.Value.Year)
                .Distinct()
                .ToListAsync();

            var allYears = danhSachNamHoaDon.Union(danhSachNamPhieuNhap).Union(new[] { nam, nam - 1, nam - 2 }).Distinct().OrderByDescending(y => y).ToList();

            // 2. Lấy dữ liệu hóa đơn hoàn tất trong năm chọn (theo NgayHoanTat ?? NgayDat)
            var startDate = new DateTime(nam, 1, 1);
            var endDate = new DateTime(nam + 1, 1, 1);

            var hoaDonsTrongNam = await _service.Query<HoaDon>()
                .Include(h => h.MaNhanVienNavigation)
                    .ThenInclude(nv => nv.MaVaiTroNavigation)
                .Include(h => h.ChiTietHoaDon)
                    .ThenInclude(ct => ct.MaMonNavigation)
                        .ThenInclude(m => m.MaLoaiMonNavigation)
                .Include(h => h.ChiTietHoaDon)
                    .ThenInclude(ct => ct.MaMonNavigation)
                        .ThenInclude(m => m.DinhLuong)
                            .ThenInclude(dl => dl.MaNguyenLieuNavigation)
                .Where(h => (h.NgayHoanTat ?? h.NgayDat) >= startDate && (h.NgayHoanTat ?? h.NgayDat) < endDate
                            && (h.TrangThai == "Completed" || h.TrangThai == "Hoàn thành"))
                .AsNoTracking()
                .ToListAsync();

            // Lấy phiếu nhập hàng trong năm chọn (chỉ số dòng tiền nhập kho riêng, không trộn với COGS)
            var phieuNhapsTrongNam = await _service.Query<PhieuNhapHang>()
                .Where(p => p.NgayNhap >= startDate && p.NgayNhap < endDate)
                .AsNoTracking()
                .ToListAsync();

            // Lấy dữ liệu hao hụt kho trong năm từ sổ kho:
            // (a) Kiểm kê âm (KIEM_KE với SoLuong < 0)
            var kiemKeAmTrongNam = await _service.Query<LichSuKho>()
                .Where(l => l.Loai == LoaiBienDongKho.KiemKe && l.SoLuong < 0
                            && l.ThoiGian >= startDate && l.ThoiGian < endDate)
                .Select(l => new { l.ThoiGian, l.SoLuong, l.DonGia })
                .AsNoTracking()
                .ToListAsync();

            // (b) Đơn hủy không hoàn kho (nguyên liệu đã xuất chế biến nhưng đơn bị Cancelled)
            var maDonHuyTrongNam = await _service.Query<HoaDon>()
                .Where(h => (h.TrangThai == "Cancelled" || h.TrangThai == "Đã hủy")
                            && h.NgayDat >= startDate && h.NgayDat < endDate)
                .Select(h => new { h.MaHoaDon, h.NgayDat })
                .AsNoTracking()
                .ToListAsync();

            var haoHutHuyDonTheoQuy = new double[5]; // index 1..4
            if (maDonHuyTrongNam.Count > 0)
            {
                var dsMaDonHuy = maDonHuyTrongNam.Select(x => x.MaHoaDon).ToList();
                var ngayDonHuyMap = maDonHuyTrongNam.ToDictionary(x => x.MaHoaDon, x => x.NgayDat, StringComparer.OrdinalIgnoreCase);

                var soKhoDonHuy = await _service.Query<LichSuKho>()
                    .Where(l => l.MaChungTu != null && dsMaDonHuy.Contains(l.MaChungTu)
                                && (l.Loai == LoaiBienDongKho.XuatBan || l.Loai == LoaiBienDongKho.HoanHuy))
                    .Select(l => new { l.MaChungTu, l.MaNguyenLieu, l.Loai, l.SoLuong, l.DonGia, l.ThoiGian })
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var group in soKhoDonHuy.GroupBy(l => new { l.MaChungTu, l.MaNguyenLieu }))
                {
                    // Xuất là số âm, hoàn là số dương => netXuat > 0 là lượng không hoàn kho (hao hụt)
                    decimal netXuat = -group.Sum(x => x.SoLuong);
                    if (netXuat <= 0) continue;

                    double donGiaXuat = group.FirstOrDefault(x => x.Loai == LoaiBienDongKho.XuatBan)?.DonGia
                                        ?? group.FirstOrDefault()?.DonGia ?? 0;
                    DateTime? ngay = ngayDonHuyMap.GetValueOrDefault(group.Key.MaChungTu!) ?? group.First().ThoiGian;
                    int q = ngay.HasValue ? ((ngay.Value.Month - 1) / 3) + 1 : 1;
                    haoHutHuyDonTheoQuy[q] += (double)netXuat * donGiaXuat;
                }
            }

            // 3. Phân chia theo Quý
            Func<DateTime?, int> getQuarter = dt => dt.HasValue ? ((dt.Value.Month - 1) / 3) + 1 : 1;

            double thuQ1 = hoaDonsTrongNam.Where(h => getQuarter(NgayGhiNhan(h)) == 1).Sum(h => h.TongThanhToan ?? 0);
            double thuQ2 = hoaDonsTrongNam.Where(h => getQuarter(NgayGhiNhan(h)) == 2).Sum(h => h.TongThanhToan ?? 0);
            double thuQ3 = hoaDonsTrongNam.Where(h => getQuarter(NgayGhiNhan(h)) == 3).Sum(h => h.TongThanhToan ?? 0);
            double thuQ4 = hoaDonsTrongNam.Where(h => getQuarter(NgayGhiNhan(h)) == 4).Sum(h => h.TongThanhToan ?? 0);
            double tongThuNam = thuQ1 + thuQ2 + thuQ3 + thuQ4;

            // Giá vốn hàng bán (COGS) theo quý từ các đơn hoàn tất
            Func<int, double> getCogsQuy = q =>
            {
                var donQuy = hoaDonsTrongNam.Where(h => getQuarter(NgayGhiNhan(h)) == q);
                double cogs = 0;
                foreach (var hd in donQuy)
                {
                    foreach (var ct in hd.ChiTietHoaDon)
                    {
                        if (ct.GiaVon.HasValue)
                        {
                            cogs += ct.GiaVon.Value * (ct.SoLuong ?? 1);
                            continue;
                        }
                        var mon = ct.MaMonNavigation;
                        if (mon != null && mon.DinhLuong.Any())
                        {
                            var gv1 = RestaurantCRM.API.Services.KhoService.GiaVonMon(mon.DinhLuong);
                            cogs += gv1 * (ct.SoLuong ?? 1);
                        }
                    }
                }
                return cogs;
            };

            // Hao hụt kho theo quý (kiểm kê âm + hủy đơn đã chế biến không hoàn kho)
            Func<int, double> getHaoHutQuy = q =>
            {
                double kiemKeAm = kiemKeAmTrongNam
                    .Where(l => getQuarter(l.ThoiGian) == q)
                    .Sum(l => (double)(-l.SoLuong) * (l.DonGia ?? 0));
                return kiemKeAm + haoHutHuyDonTheoQuy[q];
            };

            double cogsQ1 = getCogsQuy(1), cogsQ2 = getCogsQuy(2), cogsQ3 = getCogsQuy(3), cogsQ4 = getCogsQuy(4);
            double tongGiaVonNam = cogsQ1 + cogsQ2 + cogsQ3 + cogsQ4;

            double hhQ1 = getHaoHutQuy(1), hhQ2 = getHaoHutQuy(2), hhQ3 = getHaoHutQuy(3), hhQ4 = getHaoHutQuy(4);
            double tongHaoHutNam = hhQ1 + hhQ2 + hhQ3 + hhQ4;

            // Tổng giá vốn & hao hụt dùng để tính Lợi nhuận gộp (tách hoàn toàn khỏi Tiền nhập kho)
            double chiQ1 = cogsQ1 + hhQ1;
            double chiQ2 = cogsQ2 + hhQ2;
            double chiQ3 = cogsQ3 + hhQ3;
            double chiQ4 = cogsQ4 + hhQ4;
            double tongChiNam = chiQ1 + chiQ2 + chiQ3 + chiQ4;

            // Tiền nhập kho (chỉ số dòng tiền mua hàng, dùng đối chiếu tồn kho)
            double nhapQ1 = phieuNhapsTrongNam.Where(p => getQuarter(p.NgayNhap) == 1).Sum(p => p.TongTien ?? 0);
            double nhapQ2 = phieuNhapsTrongNam.Where(p => getQuarter(p.NgayNhap) == 2).Sum(p => p.TongTien ?? 0);
            double nhapQ3 = phieuNhapsTrongNam.Where(p => getQuarter(p.NgayNhap) == 3).Sum(p => p.TongTien ?? 0);
            double nhapQ4 = phieuNhapsTrongNam.Where(p => getQuarter(p.NgayNhap) == 4).Sum(p => p.TongTien ?? 0);
            double tongNhapKhoNam = nhapQ1 + nhapQ2 + nhapQ3 + nhapQ4;

            double lnQ1 = thuQ1 - chiQ1;
            double lnQ2 = thuQ2 - chiQ2;
            double lnQ3 = thuQ3 - chiQ3;
            double lnQ4 = thuQ4 - chiQ4;
            double tongLnNam = tongThuNam - tongChiNam;

            double tyLeLnQ1 = thuQ1 > 0 ? (lnQ1 / thuQ1) * 100 : 0;
            double tyLeLnQ2 = thuQ2 > 0 ? (lnQ2 / thuQ2) * 100 : 0;
            double tyLeLnQ3 = thuQ3 > 0 ? (lnQ3 / thuQ3) * 100 : 0;
            double tyLeLnQ4 = thuQ4 > 0 ? (lnQ4 / thuQ4) * 100 : 0;
            double tyLeLnNam = tongThuNam > 0 ? (tongLnNam / tongThuNam) * 100 : 0;

            // BẢNG 1: TÀI CHÍNH THEO QUÝ
            var bangTaiChinh = new List<DongTaiChinhQuyDto>
            {
                new DongTaiChinhQuyDto { ChiTieu = "💰 Tổng thu (Doanh thu)", Quy1 = Math.Round(thuQ1, 0), Quy2 = Math.Round(thuQ2, 0), Quy3 = Math.Round(thuQ3, 0), Quy4 = Math.Round(thuQ4, 0), TongNam = Math.Round(tongThuNam, 0), DinhDang = "Tien" },
                new DongTaiChinhQuyDto { ChiTieu = "📦 Giá vốn & hao hụt (COGS)", Quy1 = Math.Round(chiQ1, 0), Quy2 = Math.Round(chiQ2, 0), Quy3 = Math.Round(chiQ3, 0), Quy4 = Math.Round(chiQ4, 0), TongNam = Math.Round(tongChiNam, 0), DinhDang = "Tien" },
                new DongTaiChinhQuyDto { ChiTieu = "📈 Lợi nhuận gộp", Quy1 = Math.Round(lnQ1, 0), Quy2 = Math.Round(lnQ2, 0), Quy3 = Math.Round(lnQ3, 0), Quy4 = Math.Round(lnQ4, 0), TongNam = Math.Round(tongLnNam, 0), DinhDang = "Tien" },
                new DongTaiChinhQuyDto { ChiTieu = "🏷️ Biên lợi nhuận gộp (%)", Quy1 = Math.Round(tyLeLnQ1, 1), Quy2 = Math.Round(tyLeLnQ2, 1), Quy3 = Math.Round(tyLeLnQ3, 1), Quy4 = Math.Round(tyLeLnQ4, 1), TongNam = Math.Round(tyLeLnNam, 1), DinhDang = "PhanTram" },
                new DongTaiChinhQuyDto { ChiTieu = "🧾 Tiền nhập kho (tham chiếu)", Quy1 = Math.Round(nhapQ1, 0), Quy2 = Math.Round(nhapQ2, 0), Quy3 = Math.Round(nhapQ3, 0), Quy4 = Math.Round(nhapQ4, 0), TongNam = Math.Round(tongNhapKhoNam, 0), DinhDang = "Tien" }
            };

            // BẢNG 2: DOANH THU THEO NHÂN VIÊN
            var tatCaNhanVien = await _service.Query<NhanVien>()
                .Include(nv => nv.MaVaiTroNavigation)
                .AsNoTracking()
                .ToListAsync();

            var maNvHienCo = new HashSet<string>(tatCaNhanVien.Select(n => n.MaNhanVien), StringComparer.OrdinalIgnoreCase);

            var bangNhanVien = new List<DongNhanVienQuyDto>();
            foreach (var nv in tatCaNhanVien)
            {
                var donCuaNv = hoaDonsTrongNam.Where(h => string.Equals(h.MaNhanVien, nv.MaNhanVien, StringComparison.OrdinalIgnoreCase)).ToList();
                double nvQ1 = donCuaNv.Where(h => getQuarter(NgayGhiNhan(h)) == 1).Sum(h => h.TongThanhToan ?? 0);
                double nvQ2 = donCuaNv.Where(h => getQuarter(NgayGhiNhan(h)) == 2).Sum(h => h.TongThanhToan ?? 0);
                double nvQ3 = donCuaNv.Where(h => getQuarter(NgayGhiNhan(h)) == 3).Sum(h => h.TongThanhToan ?? 0);
                double nvQ4 = donCuaNv.Where(h => getQuarter(NgayGhiNhan(h)) == 4).Sum(h => h.TongThanhToan ?? 0);
                double nvTong = nvQ1 + nvQ2 + nvQ3 + nvQ4;

                bangNhanVien.Add(new DongNhanVienQuyDto
                {
                    MaNhanVien = nv.MaNhanVien,
                    TenNhanVien = !string.IsNullOrEmpty(nv.HoTen) ? nv.HoTen : nv.MaNhanVien,
                    ChucVu = nv.MaVaiTroNavigation?.TenVaiTro ?? "Nhân viên",
                    Quy1 = Math.Round(nvQ1, 0),
                    Quy2 = Math.Round(nvQ2, 0),
                    Quy3 = Math.Round(nvQ3, 0),
                    Quy4 = Math.Round(nvQ4, 0),
                    TongNam = Math.Round(nvTong, 0),
                    TyLeDongGop = tongThuNam > 0 ? Math.Round((nvTong / tongThuNam) * 100, 1) : 0
                });
            }

            // Nếu có đơn không gán nhân viên
            var donKhongNv = hoaDonsTrongNam.Where(h => string.IsNullOrEmpty(h.MaNhanVien)).ToList();
            if (donKhongNv.Any())
            {
                double vQ1 = donKhongNv.Where(h => getQuarter(NgayGhiNhan(h)) == 1).Sum(h => h.TongThanhToan ?? 0);
                double vQ2 = donKhongNv.Where(h => getQuarter(NgayGhiNhan(h)) == 2).Sum(h => h.TongThanhToan ?? 0);
                double vQ3 = donKhongNv.Where(h => getQuarter(NgayGhiNhan(h)) == 3).Sum(h => h.TongThanhToan ?? 0);
                double vQ4 = donKhongNv.Where(h => getQuarter(NgayGhiNhan(h)) == 4).Sum(h => h.TongThanhToan ?? 0);
                double vTong = vQ1 + vQ2 + vQ3 + vQ4;
                bangNhanVien.Add(new DongNhanVienQuyDto
                {
                    MaNhanVien = "ONLINE",
                    TenNhanVien = "Khách đặt trực tuyến / Khác",
                    ChucVu = "Hệ thống",
                    Quy1 = Math.Round(vQ1, 0),
                    Quy2 = Math.Round(vQ2, 0),
                    Quy3 = Math.Round(vQ3, 0),
                    Quy4 = Math.Round(vQ4, 0),
                    TongNam = Math.Round(vTong, 0),
                    TyLeDongGop = tongThuNam > 0 ? Math.Round((vTong / tongThuNam) * 100, 1) : 0
                });
            }

            // Các hóa đơn gắn MaNhanVien không còn trong bảng NHAN_VIEN (tránh rơi doanh thu)
            var donNvDaXoa = hoaDonsTrongNam
                .Where(h => !string.IsNullOrEmpty(h.MaNhanVien) && !maNvHienCo.Contains(h.MaNhanVien))
                .GroupBy(h => h.MaNhanVien!, StringComparer.OrdinalIgnoreCase);
            foreach (var grp in donNvDaXoa)
            {
                double dQ1 = grp.Where(h => getQuarter(NgayGhiNhan(h)) == 1).Sum(h => h.TongThanhToan ?? 0);
                double dQ2 = grp.Where(h => getQuarter(NgayGhiNhan(h)) == 2).Sum(h => h.TongThanhToan ?? 0);
                double dQ3 = grp.Where(h => getQuarter(NgayGhiNhan(h)) == 3).Sum(h => h.TongThanhToan ?? 0);
                double dQ4 = grp.Where(h => getQuarter(NgayGhiNhan(h)) == 4).Sum(h => h.TongThanhToan ?? 0);
                double dTong = dQ1 + dQ2 + dQ3 + dQ4;
                bangNhanVien.Add(new DongNhanVienQuyDto
                {
                    MaNhanVien = grp.Key,
                    TenNhanVien = $"Nhân viên ({grp.Key})",
                    ChucVu = "Đã xóa",
                    Quy1 = Math.Round(dQ1, 0),
                    Quy2 = Math.Round(dQ2, 0),
                    Quy3 = Math.Round(dQ3, 0),
                    Quy4 = Math.Round(dQ4, 0),
                    TongNam = Math.Round(dTong, 0),
                    TyLeDongGop = tongThuNam > 0 ? Math.Round((dTong / tongThuNam) * 100, 1) : 0
                });
            }

            bangNhanVien = bangNhanVien.OrderByDescending(x => x.TongNam).ToList();
            for (int i = 0; i < bangNhanVien.Count; i++)
            {
                bangNhanVien[i].Stt = i + 1;
            }

            string nvXuatSac = bangNhanVien.FirstOrDefault(n => n.TongNam > 0)?.TenNhanVien ?? "Chưa có";
            double dtNvXuatSac = bangNhanVien.FirstOrDefault(n => n.TongNam > 0)?.TongNam ?? 0;

            // BẢNG 3: DOANH THU THEO MÓN ĂN (KÈM SO SÁNH 3 NĂM: nam-2, nam-1, nam)
            int nam1 = nam - 2;
            int nam2 = nam - 1;
            int nam3 = nam;

            var start3Years = new DateTime(nam1, 1, 1);
            var end3Years = new DateTime(nam3 + 1, 1, 1);

            var hoaDon3Nam = await _service.Query<HoaDon>()
                .Include(h => h.ChiTietHoaDon)
                    .ThenInclude(ct => ct.MaMonNavigation)
                        .ThenInclude(m => m.MaLoaiMonNavigation)
                .Where(h => (h.NgayHoanTat ?? h.NgayDat) >= start3Years
                            && (h.NgayHoanTat ?? h.NgayDat) < end3Years
                            && (h.TrangThai == "Completed" || h.TrangThai == "Hoàn thành"))
                .AsNoTracking()
                .ToListAsync();

            // Trải phẳng chi tiết 3 năm kèm doanh thu thực thu đã phân bổ voucher đúng phạm vi
            var dong3Nam = new List<(string MaMon, string TenMon, string DanhMuc, DateTime Ngay, int SoLuong, double DoanhThu)>();
            foreach (var hd in hoaDon3Nam)
            {
                var ngay = NgayGhiNhan(hd);
                if (!ngay.HasValue) continue;
                var dtTheoDong = TinhDoanhThuThucThuTheoDong(hd);
                foreach (var ct in hd.ChiTietHoaDon)
                {
                    string maMon = ct.MaMon ?? string.Empty;
                    string tenMon = ct.MaMonNavigation?.TenMon ?? ct.TenMon ?? "Không xác định";
                    string danhMuc = ct.MaMonNavigation?.MaLoaiMonNavigation?.TenLoaiMon ?? "Khác";
                    dong3Nam.Add((maMon, tenMon, danhMuc, ngay.Value, ct.SoLuong ?? 1, dtTheoDong.GetValueOrDefault(ct.MaChiTiet, 0)));
                }
            }

            var tatCaMonAn = await _service.Query<MonAn>()
                .Include(m => m.MaLoaiMonNavigation)
                .AsNoTracking()
                .ToListAsync();

            // Danh sách món gồm toàn bộ thực đơn + các món cũ đã bị xóa nhưng có doanh thu trong 3 năm
            var danhSachMon = tatCaMonAn
                .Select(m => (MaMon: m.MaMon, TenMon: m.TenMon ?? "Không xác định", DanhMuc: m.MaLoaiMonNavigation?.TenLoaiMon ?? "Khác"))
                .ToList();
            var maMonHienCo = new HashSet<string>(danhSachMon.Select(m => m.MaMon), StringComparer.OrdinalIgnoreCase);

            foreach (var extra in dong3Nam.Where(d => !maMonHienCo.Contains(d.MaMon)).GroupBy(d => d.MaMon, StringComparer.OrdinalIgnoreCase))
            {
                var first = extra.First();
                danhSachMon.Add((extra.Key, first.TenMon, first.DanhMuc));
            }

            var bangMonAn = new List<DongMonAnDoanhThuDto>();
            foreach (var mon in danhSachMon)
            {
                var ctMon = dong3Nam.Where(c => string.Equals(c.MaMon, mon.MaMon, StringComparison.OrdinalIgnoreCase)).ToList();

                // Theo quý của năm chọn
                var ctNamNay = ctMon.Where(c => c.Ngay.Year == nam).ToList();
                double mQ1 = ctNamNay.Where(c => getQuarter(c.Ngay) == 1).Sum(c => c.DoanhThu);
                double mQ2 = ctNamNay.Where(c => getQuarter(c.Ngay) == 2).Sum(c => c.DoanhThu);
                double mQ3 = ctNamNay.Where(c => getQuarter(c.Ngay) == 3).Sum(c => c.DoanhThu);
                double mQ4 = ctNamNay.Where(c => getQuarter(c.Ngay) == 4).Sum(c => c.DoanhThu);
                double mTongNamNay = mQ1 + mQ2 + mQ3 + mQ4;

                int slQ1 = ctNamNay.Where(c => getQuarter(c.Ngay) == 1).Sum(c => c.SoLuong);
                int slQ2 = ctNamNay.Where(c => getQuarter(c.Ngay) == 2).Sum(c => c.SoLuong);
                int slQ3 = ctNamNay.Where(c => getQuarter(c.Ngay) == 3).Sum(c => c.SoLuong);
                int slQ4 = ctNamNay.Where(c => getQuarter(c.Ngay) == 4).Sum(c => c.SoLuong);
                int slNamNay = slQ1 + slQ2 + slQ3 + slQ4;

                // Theo 3 năm
                double mNam1 = ctMon.Where(c => c.Ngay.Year == nam1).Sum(c => c.DoanhThu);
                double mNam2 = ctMon.Where(c => c.Ngay.Year == nam2).Sum(c => c.DoanhThu);
                double mNam3 = mTongNamNay;

                int slNam1 = ctMon.Where(c => c.Ngay.Year == nam1).Sum(c => c.SoLuong);
                int slNam2 = ctMon.Where(c => c.Ngay.Year == nam2).Sum(c => c.SoLuong);
                int slNam3 = slNamNay;
                int slTong3Nam = slNam1 + slNam2 + slNam3;

                bangMonAn.Add(new DongMonAnDoanhThuDto
                {
                    MaMon = mon.MaMon,
                    TenMon = mon.TenMon,
                    DanhMuc = mon.DanhMuc,
                    TongSoLuongBan = slTong3Nam,
                    SoLuongNam = slNamNay,
                    SoLuongQ1 = slQ1,
                    SoLuongQ2 = slQ2,
                    SoLuongQ3 = slQ3,
                    SoLuongQ4 = slQ4,
                    SoLuongNam1 = slNam1,
                    SoLuongNam2 = slNam2,
                    SoLuongNam3 = slNam3,
                    Quy1 = Math.Round(mQ1, 0),
                    Quy2 = Math.Round(mQ2, 0),
                    Quy3 = Math.Round(mQ3, 0),
                    Quy4 = Math.Round(mQ4, 0),
                    DoanhThuNam1 = Math.Round(mNam1, 0),
                    DoanhThuNam2 = Math.Round(mNam2, 0),
                    DoanhThuNam3 = Math.Round(mNam3, 0),
                    TongDoanhThu = Math.Round(mTongNamNay, 0),
                    TyLeDongGop = tongThuNam > 0 ? Math.Round((mTongNamNay / tongThuNam) * 100, 1) : 0
                });
            }

            bangMonAn = bangMonAn.OrderByDescending(x => x.TongDoanhThu).ToList();
            for (int i = 0; i < bangMonAn.Count; i++)
            {
                bangMonAn[i].Stt = i + 1;
            }

            // Món bán chạy nhất trong năm xếp theo số lượng bán thực tế (tie-break theo doanh thu)
            var topMonBanChay = bangMonAn
                .Where(m => m.SoLuongNam > 0)
                .OrderByDescending(m => m.SoLuongNam)
                .ThenByDescending(m => m.TongDoanhThu)
                .FirstOrDefault();
            string monBanChayNhat = topMonBanChay?.TenMon ?? "Chưa có";
            double dtMonBanChay = topMonBanChay?.TongDoanhThu ?? 0;

            var result = new BaoCaoDoanhThuTheoQuyDto
            {
                Nam = nam,
                DanhSachNam = allYears,
                TongThuNam = Math.Round(tongThuNam, 0),
                TongChiNam = Math.Round(tongChiNam, 0),
                TongGiaVonNam = Math.Round(tongGiaVonNam, 0),
                TongHaoHutNam = Math.Round(tongHaoHutNam, 0),
                TongNhapKhoNam = Math.Round(tongNhapKhoNam, 0),
                LoiNhuanNam = Math.Round(tongLnNam, 0),
                TyLeLoiNhuanNam = Math.Round(tyLeLnNam, 1),
                TongDonNam = hoaDonsTrongNam.Count,
                NhanVienXuatSac = nvXuatSac,
                DoanhThuNhanVienXuatSac = Math.Round(dtNvXuatSac, 0),
                MonBanChayNhat = monBanChayNhat,
                DoanhThuMonBanChayNhat = Math.Round(dtMonBanChay, 0),
                BangTaiChinhQuy = bangTaiChinh,
                BangNhanVien = bangNhanVien,
                BangMonAn = bangMonAn,
                CacNamSoSanhMonAn = new List<int> { nam1, nam2, nam3 }
            };

            return Ok(result);
        }
    }
}
