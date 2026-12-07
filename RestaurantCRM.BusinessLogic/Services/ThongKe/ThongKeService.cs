using RestaurantCRM.Shared;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Thống kê &amp; báo cáo (ThongKeController).</summary>
    public interface IThongKeService
    {
        /// <summary>ThongKeController.GetDoanhThuTheoThang</summary>
        Task<List<DoanhThuThangDto>> DoanhThuTheoThangAsync(int nam);

        /// <summary>ThongKeController.GetMonBanChay</summary>
        Task<List<MonBanChayDto>> MonBanChayAsync(int top);

        /// <summary>ThongKeController.GetDashboardMetrics</summary>
        Task<DashboardMetricsDto> DashboardMetricsAsync();

        /// <summary>ThongKeController.GetPhanTichKhachHang</summary>
        Task<PhanTichKhachHangResponse> PhanTichKhachHangAsync();

        /// <summary>ThongKeController.GetBaoCaoDoanhThuTheoQuy</summary>
        Task<BaoCaoDoanhThuTheoQuyDto> BaoCaoDoanhThuTheoQuyAsync(int nam);

        /// <summary>ThongKeController.GetBaoCaoTongHop</summary>
        Task<BaoCaoTongHopDto> BaoCaoTongHopAsync(int nam, string? ky);
    }

    public class ThongKeService : IThongKeService
    {
        private readonly IThongKeRepository _thongKe;

        public ThongKeService(IThongKeRepository thongKe)
        {
            _thongKe = thongKe;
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
        public async Task<List<DoanhThuThangDto>> DoanhThuTheoThangAsync(int nam)
        {
            if (nam <= 0) nam = DateTime.Now.Year;

            var startDate = new DateTime(nam, 1, 1);
            var endDate = new DateTime(nam + 1, 1, 1);

            var hoaDonsTrongNam = await _thongKe.DoanhThuTheoTrangThaiAsync(startDate, endDate, TrangThaiHoaDon.TinhDoanhThu);

            var doanhThuTheoThang = Enumerable.Range(1, 12).Select(thang => new DoanhThuThangDto
            {
                Thang = thang,
                DoanhThu = hoaDonsTrongNam
                    .Where(d => d.Ngay.HasValue && d.Ngay.Value.Month == thang)
                    .Sum(d => d.TongThanhToan ?? 0)
            }).ToList();

            return doanhThuTheoThang;
        }

        // GET: api/ThongKe/MonBanChay - Lấy danh sách các món ăn bán chạy nhất
        public async Task<List<MonBanChayDto>> MonBanChayAsync(int top)
        {
            var query = await _thongKe.DongMonDaBanAsync(TrangThaiHoaDon.TinhDoanhThu);

            var monBanChay = query
                .GroupBy(c => new { c.MaMon, c.TenMon })
                .Select(g => new MonBanChayDto
                {
                    MaMon = g.Key.MaMon,
                    TenMon = g.Key.TenMon,
                    TongSoLuongBan = g.Sum(c => c.SoLuong ?? 0)
                })
                .OrderByDescending(x => x.TongSoLuongBan)
                .Take(top)
                .ToList();

            return monBanChay;
        }

        // GET: api/ThongKe/DashboardMetrics - Lấy tổng hợp số liệu theo thời gian thực cho Dashboard
        public async Task<DashboardMetricsDto> DashboardMetricsAsync()
        {
            var now = DateTime.Now;
            var startOfDay = DateTime.Today;
            var endOfDay = startOfDay.AddDays(1);
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            // 1. Phân hệ Hệ thống
            var soMonAn = await _thongKe.DemMonAnAsync();
            var soNhaCungCap = await _thongKe.DemNhaCungCapAsync();
            var soPhieuNhapThangNay = await _thongKe.DemPhieuNhapTuAsync(startOfMonth);
            var soTaiKhoan = await _thongKe.DemNhanVienAsync();

            // 2. Phân hệ Vận Hành (ghi nhận doanh thu theo ngày hoàn tất, fallback ngày đặt cho dữ liệu cũ)
            var hoaDonsHoanThanhHomNay = await _thongKe.TongThanhToanTheoTrangThaiAsync(startOfDay, endOfDay, TrangThaiHoaDon.TinhDoanhThu);

            var doanhThuHomNay = hoaDonsHoanThanhHomNay.Sum(t => t ?? 0);

            var donChoXuLy = await _thongKe.DemDonTheoTrangThaiAsync(TrangThaiHoaDon.ChoXuLy);

            var donDangGiao = await _thongKe.DemDonTheoTrangThaiAsync(TrangThaiHoaDon.DangPhucVu);

            var donHoanThanhHomNay = hoaDonsHoanThanhHomNay.Count;

            // 3. Phân hệ Khách hàng
            var tongKhachHang = await _thongKe.DemKhachHangAsync();
            // Tính cả đánh giá đã ẩn: ẩn chỉ để không hiện trên website, không được làm đẹp số liệu nội bộ
            var diemDanhGiaTb = await _thongKe.CoDanhGiaAsync()
                ? await _thongKe.DiemDanhGiaTrungBinhAsync() ?? 5.0
                : 5.0;
            var tongDanhGia = await _thongKe.DemDanhGiaAsync();
            // Khách sửa đánh giá sau lần trả lời gần nhất của nhà hàng
            var soDanhGiaSuaSauPhanHoi = await _thongKe.DemDanhGiaSuaSauPhanHoiAsync();
            // Khảo sát thường đang mở (không tính bộ hồ sơ sở thích)
            var khaoSatDangMo = await _thongKe.DemKhaoSatDangMoAsync();

            return new DashboardMetricsDto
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
            };
        }

        // GET: api/ThongKe/PhanTichKhachHang - Báo cáo phân tích cơ cấu độ tuổi, giới tính và sở thích món ăn
        public async Task<PhanTichKhachHangResponse> PhanTichKhachHangAsync()
        {
            var khachHangs = await _thongKe.KhachHangNhanKhauAsync();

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
            var hoaDonHoanThanh = await _thongKe.DonKemMonTheoTrangThaiAsync(TrangThaiHoaDon.TinhDoanhThu);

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

            return response;
        }

        // GET: api/ThongKe/BaoCaoDoanhThuTheoQuy - Báo cáo tổng hợp chu kỳ Quý/Năm
        public async Task<BaoCaoDoanhThuTheoQuyDto> BaoCaoDoanhThuTheoQuyAsync(int nam)
        {
            if (nam <= 0) nam = DateTime.Now.Year;

            // 1. Lấy danh sách các năm có hóa đơn phát sinh
            var danhSachNamHoaDon = await _thongKe.NamCoHoaDonAsync();

            var allYears = danhSachNamHoaDon
                .Union(new[] { nam, nam - 1, nam - 2 })
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();

            // 2. Lấy dữ liệu hóa đơn hoàn tất trong năm chọn (theo NgayHoanTat ?? NgayDat)
            var startDate = new DateTime(nam, 1, 1);
            var endDate = new DateTime(nam + 1, 1, 1);

            var hoaDonsTrongNam = await _thongKe.DonTheoTrangThaiTrongKhoangAsync(startDate, endDate, TrangThaiHoaDon.TinhDoanhThu);

            // Lấy dữ liệu hao hụt kho trong năm từ sổ kho:
            // (a) Kiểm kê âm (KIEM_KE với SoLuong < 0)
            var kiemKeAmTrongNam = await _thongKe.KiemKeAmTrongNamAsync(startDate, endDate);

            // (b) Đơn hủy không hoàn kho (nguyên liệu đã xuất chế biến nhưng đơn bị Cancelled)
            var maDonHuyTrongNam = await _thongKe.DonTheoTrangThaiDatTrongKhoangAsync(startDate, endDate, TrangThaiHoaDon.DaHuy);

            var haoHutHuyDonTheoQuy = new double[5]; // index 1..4
            if (maDonHuyTrongNam.Count > 0)
            {
                var dsMaDonHuy = maDonHuyTrongNam.Select(x => x.MaHoaDon).ToList();
                var ngayDonHuyMap = maDonHuyTrongNam.ToDictionary(x => x.MaHoaDon, x => x.NgayDat, StringComparer.OrdinalIgnoreCase);

                var soKhoDonHuy = await _thongKe.SoKhoDonHuyAsync(dsMaDonHuy);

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
                            var gv1 = RestaurantCRM.BusinessLogic.Services.KhoService.GiaVonMon(mon.DinhLuong);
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
            double hhQ1 = getHaoHutQuy(1), hhQ2 = getHaoHutQuy(2), hhQ3 = getHaoHutQuy(3), hhQ4 = getHaoHutQuy(4);
            double tongHaoHutNam = hhQ1 + hhQ2 + hhQ3 + hhQ4;

            // Tổng giá vốn & hao hụt dùng để tính Lợi nhuận gộp
            double chiQ1 = cogsQ1 + hhQ1;
            double chiQ2 = cogsQ2 + hhQ2;
            double chiQ3 = cogsQ3 + hhQ3;
            double chiQ4 = cogsQ4 + hhQ4;
            double tongChiNam = chiQ1 + chiQ2 + chiQ3 + chiQ4;

            double tongLnNam = tongThuNam - tongChiNam;
            double tyLeLnNam = tongThuNam > 0 ? (tongLnNam / tongThuNam) * 100 : 0;

            // BẢNG 1: TÀI CHÍNH THEO QUÝ
            var bangTaiChinh = new List<DongTaiChinhQuyDto>
            {
                new DongTaiChinhQuyDto { ChiTieu = "Tổng thu", Quy1 = Math.Round(thuQ1, 0), Quy2 = Math.Round(thuQ2, 0), Quy3 = Math.Round(thuQ3, 0), Quy4 = Math.Round(thuQ4, 0) },
                new DongTaiChinhQuyDto { ChiTieu = "Giá vốn & hao hụt", Quy1 = Math.Round(chiQ1, 0), Quy2 = Math.Round(chiQ2, 0), Quy3 = Math.Round(chiQ3, 0), Quy4 = Math.Round(chiQ4, 0) }
            };

            // BẢNG 2: DOANH THU THEO NHÂN VIÊN
            var tatCaNhanVien = await _thongKe.NhanVienKemVaiTroAsync();

            var maNvHienCo = new HashSet<string>(tatCaNhanVien.Select(n => n.MaNhanVien), StringComparer.OrdinalIgnoreCase);

            var bangNhanVien = new List<DongNhanVienQuyDto>();
            foreach (var nv in tatCaNhanVien)
            {
                var donCuaNv = hoaDonsTrongNam.Where(h => string.Equals(h.MaNhanVien, nv.MaNhanVien, StringComparison.OrdinalIgnoreCase)).ToList();
                double nvQ1 = donCuaNv.Where(h => getQuarter(NgayGhiNhan(h)) == 1).Sum(h => h.TongThanhToan ?? 0);
                double nvQ2 = donCuaNv.Where(h => getQuarter(NgayGhiNhan(h)) == 2).Sum(h => h.TongThanhToan ?? 0);
                double nvQ3 = donCuaNv.Where(h => getQuarter(NgayGhiNhan(h)) == 3).Sum(h => h.TongThanhToan ?? 0);
                double nvQ4 = donCuaNv.Where(h => getQuarter(NgayGhiNhan(h)) == 4).Sum(h => h.TongThanhToan ?? 0);

                bangNhanVien.Add(new DongNhanVienQuyDto
                {
                    MaNhanVien = nv.MaNhanVien,
                    TenNhanVien = !string.IsNullOrEmpty(nv.HoTen) ? nv.HoTen : nv.MaNhanVien,
                    ChucVu = nv.MaVaiTroNavigation?.TenVaiTro ?? "Nhân viên",
                    Quy1 = Math.Round(nvQ1, 0),
                    Quy2 = Math.Round(nvQ2, 0),
                    Quy3 = Math.Round(nvQ3, 0),
                    Quy4 = Math.Round(nvQ4, 0),
                    TongNam = Math.Round(nvQ1 + nvQ2 + nvQ3 + nvQ4, 0)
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
                bangNhanVien.Add(new DongNhanVienQuyDto
                {
                    MaNhanVien = "ONLINE",
                    TenNhanVien = "Khách đặt trực tuyến / Khác",
                    ChucVu = "Hệ thống",
                    Quy1 = Math.Round(vQ1, 0),
                    Quy2 = Math.Round(vQ2, 0),
                    Quy3 = Math.Round(vQ3, 0),
                    Quy4 = Math.Round(vQ4, 0),
                    TongNam = Math.Round(vQ1 + vQ2 + vQ3 + vQ4, 0)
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
                bangNhanVien.Add(new DongNhanVienQuyDto
                {
                    MaNhanVien = grp.Key,
                    TenNhanVien = $"Nhân viên ({grp.Key})",
                    ChucVu = "Đã xóa",
                    Quy1 = Math.Round(dQ1, 0),
                    Quy2 = Math.Round(dQ2, 0),
                    Quy3 = Math.Round(dQ3, 0),
                    Quy4 = Math.Round(dQ4, 0),
                    TongNam = Math.Round(dQ1 + dQ2 + dQ3 + dQ4, 0)
                });
            }

            bangNhanVien = bangNhanVien.OrderByDescending(x => x.TongNam).ToList();
            string nvXuatSac = bangNhanVien.FirstOrDefault(n => n.TongNam > 0)?.TenNhanVien ?? "Chưa có";

            // BẢNG 3: DOANH THU THEO MÓN ĂN TRONG NĂM CHỌN (tái sử dụng hoaDonsTrongNam đã tải)
            var dongTrongNam = new List<(string MaMon, string TenMon, string DanhMuc, int Quy, int SoLuong, double DoanhThu)>();
            foreach (var hd in hoaDonsTrongNam)
            {
                var ngay = NgayGhiNhan(hd);
                if (!ngay.HasValue) continue;
                int quy = getQuarter(ngay);
                var dtTheoDong = TinhDoanhThuThucThuTheoDong(hd);
                foreach (var ct in hd.ChiTietHoaDon)
                {
                    string maMon = ct.MaMon ?? string.Empty;
                    string tenMon = ct.MaMonNavigation?.TenMon ?? ct.TenMon ?? "Không xác định";
                    string danhMuc = ct.MaMonNavigation?.MaLoaiMonNavigation?.TenLoaiMon ?? "Khác";
                    dongTrongNam.Add((maMon, tenMon, danhMuc, quy, ct.SoLuong ?? 1, dtTheoDong.GetValueOrDefault(ct.MaChiTiet, 0)));
                }
            }

            var tatCaMonAn = await _thongKe.MonAnKemLoaiAsync();

            // Danh sách món gồm toàn bộ thực đơn + các món cũ đã bị xóa nhưng có doanh thu trong năm
            var danhSachMon = tatCaMonAn
                .Select(m => (MaMon: m.MaMon ?? string.Empty, TenMon: m.TenMon ?? "Không xác định", DanhMuc: m.MaLoaiMonNavigation?.TenLoaiMon ?? "Khác"))
                .ToList();
            var maMonHienCo = new HashSet<string>(danhSachMon.Select(m => m.MaMon), StringComparer.OrdinalIgnoreCase);

            foreach (var extra in dongTrongNam.Where(d => !maMonHienCo.Contains(d.MaMon)).GroupBy(d => d.MaMon, StringComparer.OrdinalIgnoreCase))
            {
                var first = extra.First();
                danhSachMon.Add((extra.Key, first.TenMon, first.DanhMuc));
            }

            var dongTheoMon = dongTrongNam
                .GroupBy(d => d.MaMon, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            var bangMonAn = new List<DongMonAnDoanhThuDto>(danhSachMon.Count);
            foreach (var mon in danhSachMon)
            {
                dongTheoMon.TryGetValue(mon.MaMon, out var ctMon);
                double mQ1 = 0, mQ2 = 0, mQ3 = 0, mQ4 = 0;
                int slQ1 = 0, slQ2 = 0, slQ3 = 0, slQ4 = 0;

                if (ctMon != null)
                {
                    foreach (var c in ctMon)
                    {
                        switch (c.Quy)
                        {
                            case 1: mQ1 += c.DoanhThu; slQ1 += c.SoLuong; break;
                            case 2: mQ2 += c.DoanhThu; slQ2 += c.SoLuong; break;
                            case 3: mQ3 += c.DoanhThu; slQ3 += c.SoLuong; break;
                            case 4: mQ4 += c.DoanhThu; slQ4 += c.SoLuong; break;
                        }
                    }
                }

                double mTongNam = mQ1 + mQ2 + mQ3 + mQ4;
                int slNam = slQ1 + slQ2 + slQ3 + slQ4;

                bangMonAn.Add(new DongMonAnDoanhThuDto
                {
                    MaMon = mon.MaMon,
                    TenMon = mon.TenMon,
                    DanhMuc = mon.DanhMuc,
                    SoLuongNam = slNam,
                    SoLuongQ1 = slQ1,
                    SoLuongQ2 = slQ2,
                    SoLuongQ3 = slQ3,
                    SoLuongQ4 = slQ4,
                    Quy1 = Math.Round(mQ1, 0),
                    Quy2 = Math.Round(mQ2, 0),
                    Quy3 = Math.Round(mQ3, 0),
                    Quy4 = Math.Round(mQ4, 0),
                    TongDoanhThu = Math.Round(mTongNam, 0)
                });
            }

            bangMonAn = bangMonAn.OrderByDescending(x => x.TongDoanhThu).ThenByDescending(x => x.SoLuongNam).ToList();

            // Món bán chạy nhất trong năm xếp theo số lượng bán thực tế (tie-break theo doanh thu)
            var topMonBanChay = bangMonAn
                .Where(m => m.SoLuongNam > 0)
                .OrderByDescending(m => m.SoLuongNam)
                .ThenByDescending(m => m.TongDoanhThu)
                .FirstOrDefault();
            string monBanChayNhat = topMonBanChay?.TenMon ?? "Chưa có";

            var result = new BaoCaoDoanhThuTheoQuyDto
            {
                Nam = nam,
                DanhSachNam = allYears,
                TongThuNam = Math.Round(tongThuNam, 0),
                TongChiNam = Math.Round(tongChiNam, 0),
                TongHaoHutNam = Math.Round(tongHaoHutNam, 0),
                LoiNhuanNam = Math.Round(tongLnNam, 0),
                TyLeLoiNhuanNam = Math.Round(tyLeLnNam, 1),
                TongDonNam = hoaDonsTrongNam.Count,
                NhanVienXuatSac = nvXuatSac,
                MonBanChayNhat = monBanChayNhat,
                BangTaiChinhQuy = bangTaiChinh,
                BangNhanVien = bangNhanVien,
                BangMonAn = bangMonAn
            };

            return result;
        }

        // GET: api/ThongKe/BaoCaoTongHop?nam=2026&ky=Quy|Thang|Nam
        public async Task<BaoCaoTongHopDto> BaoCaoTongHopAsync(int nam, string? ky)
        {
            if (nam <= 0) nam = DateTime.Now.Year;
            string kyNorm = string.Equals(ky, "Thang", StringComparison.OrdinalIgnoreCase) ? "Thang"
                : string.Equals(ky, "Nam", StringComparison.OrdinalIgnoreCase) ? "Nam"
                : "Quy";

            var danhSachNamHoaDon = await _thongKe.NamCoHoaDonAsync();
            var allYears = danhSachNamHoaDon
                .Union(new[] { nam, nam - 1, nam - 2 })
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();

            DateTime startDate;
            DateTime endDate;
            List<string> nhanKy;
            Func<DateTime?, int> getBucket;

            if (kyNorm == "Thang")
            {
                startDate = new DateTime(nam, 1, 1);
                endDate = new DateTime(nam + 1, 1, 1);
                nhanKy = Enumerable.Range(1, 12).Select(m => "T" + m).ToList();
                getBucket = dt => dt.HasValue ? Math.Clamp(dt.Value.Month - 1, 0, 11) : 0;
            }
            else if (kyNorm == "Nam")
            {
                int y0 = nam - 2;
                startDate = new DateTime(y0, 1, 1);
                endDate = new DateTime(nam + 1, 1, 1);
                nhanKy = new List<string> { y0.ToString(), (y0 + 1).ToString(), nam.ToString() };
                getBucket = dt => dt.HasValue ? Math.Clamp(dt.Value.Year - y0, 0, 2) : 0;
            }
            else
            {
                startDate = new DateTime(nam, 1, 1);
                endDate = new DateTime(nam + 1, 1, 1);
                nhanKy = new List<string> { "Q1", "Q2", "Q3", "Q4" };
                getBucket = dt => dt.HasValue ? Math.Clamp((dt.Value.Month - 1) / 3, 0, 3) : 0;
            }

            int bucketCount = nhanKy.Count;
            var hoaDons = await _thongKe.DonTheoTrangThaiTrongKhoangAsync(startDate, endDate, TrangThaiHoaDon.TinhDoanhThu);
            var kiemKeAm = await _thongKe.KiemKeAmTrongNamAsync(startDate, endDate);
            var maDonHuy = await _thongKe.DonTheoTrangThaiDatTrongKhoangAsync(startDate, endDate, TrangThaiHoaDon.DaHuy);

            var haoHutHuyDon = new double[bucketCount];
            if (maDonHuy.Count > 0)
            {
                var dsMaDonHuy = maDonHuy.Select(x => x.MaHoaDon).ToList();
                var ngayDonHuyMap = maDonHuy.ToDictionary(x => x.MaHoaDon, x => x.NgayDat, StringComparer.OrdinalIgnoreCase);
                var soKhoDonHuy = await _thongKe.SoKhoDonHuyAsync(dsMaDonHuy);

                foreach (var group in soKhoDonHuy.GroupBy(l => new { l.MaChungTu, l.MaNguyenLieu }))
                {
                    decimal netXuat = -group.Sum(x => x.SoLuong);
                    if (netXuat <= 0) continue;
                    double donGiaXuat = group.FirstOrDefault(x => x.Loai == LoaiBienDongKho.XuatBan)?.DonGia
                                        ?? group.FirstOrDefault()?.DonGia ?? 0;
                    DateTime? ngay = ngayDonHuyMap.GetValueOrDefault(group.Key.MaChungTu!) ?? group.First().ThoiGian;
                    haoHutHuyDon[getBucket(ngay)] += (double)netXuat * donGiaXuat;
                }
            }

            var thuTheoKy = new double[bucketCount];
            var cogsTheoKy = new double[bucketCount];
            var haoHutTheoKy = new double[bucketCount];

            foreach (var l in kiemKeAm)
                haoHutTheoKy[getBucket(l.ThoiGian)] += (double)(-l.SoLuong) * (l.DonGia ?? 0);
            for (int i = 0; i < bucketCount; i++)
                haoHutTheoKy[i] += haoHutHuyDon[i];

            var monMap = new Dictionary<string, (string Ma, string Ten, string PhuDe, int Sl, double[] Val)>(StringComparer.OrdinalIgnoreCase);
            var nvMap = new Dictionary<string, (string Ma, string Ten, string PhuDe, int Sl, double[] Val)>(StringComparer.OrdinalIgnoreCase);
            var khMap = new Dictionary<string, (string Ma, string Ten, string PhuDe, int Sl, double[] Val)>(StringComparer.OrdinalIgnoreCase);

            foreach (var hd in hoaDons)
            {
                int b = getBucket(NgayGhiNhan(hd));
                double tongHd = hd.TongThanhToan ?? 0;
                thuTheoKy[b] += tongHd;

                // Nhân viên
                string maNv = string.IsNullOrWhiteSpace(hd.MaNhanVien) ? "KHAC" : hd.MaNhanVien.Trim();
                string tenNv = hd.MaNhanVienNavigation?.HoTen ?? (maNv == "KHAC" ? "Đặt online / Tự phục vụ" : maNv);
                string cvNv = hd.MaNhanVienNavigation?.MaVaiTroNavigation?.TenVaiTro ?? (maNv == "KHAC" ? "Online" : "Nhân viên");
                if (!nvMap.TryGetValue(maNv, out var nvEntry))
                    nvEntry = (maNv, tenNv, cvNv, 0, new double[bucketCount]);
                nvEntry.Sl += 1;
                nvEntry.Val[b] += tongHd;
                nvMap[maNv] = nvEntry;

                // Khách hàng
                string maKh = string.IsNullOrWhiteSpace(hd.MaKhachHang) ? "KHACH_LE" : hd.MaKhachHang.Trim();
                string tenKh = hd.MaKhachHangNavigation?.HoTen ?? (maKh == "KHACH_LE" ? "Khách lẻ" : maKh);
                string sdtKh = hd.MaKhachHangNavigation?.SoDienThoai ?? "";
                if (!khMap.TryGetValue(maKh, out var khEntry))
                    khEntry = (maKh, tenKh, sdtKh, 0, new double[bucketCount]);
                khEntry.Sl += 1;
                khEntry.Val[b] += tongHd;
                khMap[maKh] = khEntry;

                // Món ăn & COGS
                var dtTheoDong = TinhDoanhThuThucThuTheoDong(hd);
                foreach (var ct in hd.ChiTietHoaDon)
                {
                    int qty = ct.SoLuong ?? 1;
                    double dt = dtTheoDong.GetValueOrDefault(ct.MaChiTiet, 0);

                    if (ct.GiaVon.HasValue)
                    {
                        cogsTheoKy[b] += ct.GiaVon.Value * qty;
                    }
                    else if (ct.MaMonNavigation != null && ct.MaMonNavigation.DinhLuong.Any())
                    {
                        cogsTheoKy[b] += KhoService.GiaVonMon(ct.MaMonNavigation.DinhLuong) * qty;
                    }

                    string maMon = string.IsNullOrWhiteSpace(ct.MaMon) ? "KHAC" : ct.MaMon.Trim();
                    string tenMon = ct.MaMonNavigation?.TenMon ?? ct.TenMon ?? maMon;
                    string dm = ct.MaMonNavigation?.MaLoaiMonNavigation?.TenLoaiMon ?? "Khác";
                    if (!monMap.TryGetValue(maMon, out var mEntry))
                        mEntry = (maMon, tenMon, dm, 0, new double[bucketCount]);
                    mEntry.Sl += qty;
                    mEntry.Val[b] += dt;
                    monMap[maMon] = mEntry;
                }
            }

            var chiTheoKy = new double[bucketCount];
            var lnTheoKy = new double[bucketCount];
            for (int i = 0; i < bucketCount; i++)
            {
                chiTheoKy[i] = cogsTheoKy[i] + haoHutTheoKy[i];
                lnTheoKy[i] = thuTheoKy[i] - chiTheoKy[i];
            }

            double tongThu = thuTheoKy.Sum();
            double tongChi = chiTheoKy.Sum();
            double tongHaoHut = haoHutTheoKy.Sum();
            double loiNhuan = tongThu - tongChi;
            double tyLeLn = tongThu > 0 ? (loiNhuan / tongThu) * 100.0 : 0;

            List<double> RoundArr(double[] arr) => arr.Select(v => Math.Round(v, 0)).ToList();

            var bangTaiChinh = new List<DongBaoCaoKyDto>
            {
                new DongBaoCaoKyDto { Ma = "THU", Ten = "Tổng thu", PhuDe = "Doanh thu thực thu", SoLuong = hoaDons.Count, GiaTriTheoKy = RoundArr(thuTheoKy), TongCong = Math.Round(tongThu, 0) },
                new DongBaoCaoKyDto { Ma = "CHI", Ten = "Giá vốn & hao hụt", PhuDe = $"Hao hụt: {Math.Round(tongHaoHut, 0):N0} đ", SoLuong = 0, GiaTriTheoKy = RoundArr(chiTheoKy), TongCong = Math.Round(tongChi, 0) },
                new DongBaoCaoKyDto { Ma = "LN", Ten = "Lợi nhuận gộp", PhuDe = $"Biên lãi: {Math.Round(tyLeLn, 1):0.0}%", SoLuong = 0, GiaTriTheoKy = RoundArr(lnTheoKy), TongCong = Math.Round(loiNhuan, 0) }
            };

            List<DongBaoCaoKyDto> ToSortedList(Dictionary<string, (string Ma, string Ten, string PhuDe, int Sl, double[] Val)> map) =>
                map.Values
                    .Select(x => new DongBaoCaoKyDto
                    {
                        Ma = x.Ma,
                        Ten = x.Ten,
                        PhuDe = x.PhuDe,
                        SoLuong = x.Sl,
                        GiaTriTheoKy = RoundArr(x.Val),
                        TongCong = Math.Round(x.Val.Sum(), 0)
                    })
                    .OrderByDescending(x => x.TongCong)
                    .ThenByDescending(x => x.SoLuong)
                    .ToList();

            var bangMonAn = ToSortedList(monMap);
            var bangNhanVien = ToSortedList(nvMap);
            var bangKhachHang = ToSortedList(khMap);

            var nvTop = bangNhanVien.FirstOrDefault(x => x.TongCong > 0 && x.Ma != "KHAC");
            var monTop = bangMonAn.FirstOrDefault(x => x.SoLuong > 0);

            return new BaoCaoTongHopDto
            {
                Nam = nam,
                Ky = kyNorm,
                DanhSachNam = allYears,
                NhanKy = nhanKy,
                TongThu = Math.Round(tongThu, 0),
                TongChi = Math.Round(tongChi, 0),
                TongHaoHut = Math.Round(tongHaoHut, 0),
                LoiNhuan = Math.Round(loiNhuan, 0),
                TyLeLoiNhuan = Math.Round(tyLeLn, 1),
                TongDon = hoaDons.Count,
                NhanVienXuatSac = nvTop != null ? $"{nvTop.Ten} ({nvTop.TongCong:N0}đ)" : "Chưa có",
                MonBanChayNhat = monTop != null ? $"{monTop.Ten} ({monTop.SoLuong} suất)" : "Chưa có",
                BangTaiChinh = bangTaiChinh,
                BangMonAn = bangMonAn,
                BangNhanVien = bangNhanVien,
                BangKhachHang = bangKhachHang
            };
        }
    }
}
