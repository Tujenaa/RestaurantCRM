using RestaurantCRM.Shared;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Nghiệp vụ thực đơn phía khách (MonAnController).</summary>
    public interface IMonAnService
    {
        /// <summary>MonAnController.GetMonAns</summary>
        Task<List<MonAnBanDto>> DanhSachAsync(string? search, string? maLoai, string? sort);

        /// <summary>MonAnController.GetTrang – thực đơn đã tìm, lọc, sắp xếp, phân trang, kèm điểm đánh giá.</summary>
        Task<KetQuaTrang<MonAnBanDto>> TrangAsync(TruyVanMonAn tv);

        /// <summary>MonAnController.GetMonAn</summary>
        Task<KetQua<MonAnBanDto>> ChiTietAsync(string id);
    }

    public class MonAnService : IMonAnService
    {
        private readonly IMonAnRepository _monAn;

        public MonAnService(IMonAnRepository monAn)
        {
            _monAn = monAn;
        }

        // GET: api/MonAn - Lấy danh sách món ăn (hỗ trợ tìm kiếm theo tên và lọc theo loại món)
        public async Task<List<MonAnBanDto>> DanhSachAsync(string? search, string? maLoai, string? sort)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var dbList = await _monAn.DanhSachBanAsync(maLoai, TrangThaiMon.KhongLenMenu);
            var activeLoaiPromos = await GetActiveLoaiPromosAsync(today);

            var result = dbList.Select(m => {
                double giaSauGiam = CalculateDonGiaSauGiam(m, activeLoaiPromos, today);
                int soSuatKhaDung = RestaurantCRM.BusinessLogic.Services.KhoService.TinhSoSuatKhaDung(m.DinhLuong);

                return new MonAnBanDto {
                    MaMon = m.MaMon, MaLoaiMon = m.MaLoaiMon, TenMon = m.TenMon, MoTa = m.MoTa, DuongDanAnh = m.DuongDanAnh, DonGia = m.DonGia,
                    SoLuong = soSuatKhaDung,
                    ConHang = (m.TrangThai == "Active" || m.TrangThai == "InStock") && soSuatKhaDung > 0,
                    TrangThai = m.TrangThai,
                    DonGiaSauGiam = Math.Max(0, giaSauGiam)
                };
            }).Where(m => m.ConHang).ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                // Cùng quy tắc tìm kiếm với Web và app (Shared/TimKiemTiengViet)
                result = result.Where(m => TimKiemTiengViet.Khop(search, m.TenMon)).ToList();
            }

            // Web chỉ hiển thị món còn hàng (món hết hàng / nguyên liệu ngừng sử dụng đã được ẩn hẳn ở trên)
            if (sort == "asc")
                result = result.OrderBy(m => m.DonGiaSauGiam).ToList();
            else if (sort == "desc")
                result = result.OrderByDescending(m => m.DonGiaSauGiam).ToList();

            return result;
        }

        // GET: api/MonAn/TheoLoai/{maLoai} - Lấy danh sách món ăn theo loại
        public async Task<List<MonAnBanDto>> TheoLoaiAsync(string maLoai)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var list = await _monAn.DanhSachTheoLoaiAsync(maLoai, TrangThaiMon.KhongLenMenu);
            var activeLoaiPromos = await GetActiveLoaiPromosAsync(today);

            var result = list.Select(m => {
                double giaSauGiam = CalculateDonGiaSauGiam(m, activeLoaiPromos, today);
                int soSuatKhaDung = RestaurantCRM.BusinessLogic.Services.KhoService.TinhSoSuatKhaDung(m.DinhLuong);

                return new MonAnBanDto {
                    MaMon = m.MaMon, MaLoaiMon = m.MaLoaiMon, TenMon = m.TenMon, MoTa = m.MoTa, DuongDanAnh = m.DuongDanAnh, DonGia = m.DonGia,
                    SoLuong = soSuatKhaDung,
                    ConHang = (m.TrangThai == "Active" || m.TrangThai == "InStock") && soSuatKhaDung > 0,
                    TrangThai = m.TrangThai,
                    DonGiaSauGiam = Math.Max(0, giaSauGiam)
                };
            }).Where(m => m.ConHang).ToList();

            return result;
        }

        // GET: api/MonAn/Trang
        // Thực đơn có số món giới hạn và giá sau giảm phải tính bằng C# (khuyến mãi theo món / loại), nên lọc + sắp xếp
        // chạy trên danh sách món còn hàng ở server; Web chỉ nhận đúng một trang và không phải gọi thêm API điểm từng món.
        public async Task<KetQuaTrang<MonAnBanDto>> TrangAsync(TruyVanMonAn tv)
        {
            var ds = string.IsNullOrWhiteSpace(tv.MaLoai) || tv.MaLoai == "all"
                ? await DanhSachAsync(null, null, null)
                : await TheoLoaiAsync(tv.MaLoai.Trim());

            IEnumerable<MonAnBanDto> q = ds;
            if (!string.IsNullOrWhiteSpace(tv.TuKhoa))
                q = q.Where(m => TimKiemTiengViet.Khop(tv.TuKhoa, m.TenMon));
            if (tv.KhuyenMai)
                q = q.Where(m => m.DonGiaSauGiam > 0 && m.DonGiaSauGiam < (m.DonGia ?? 0));
            if (!string.IsNullOrWhiteSpace(tv.MucGia))
                q = q.Where(m => LocDuLieu.TrongKhungGia(tv.MucGia, GiaHienThi(m)));

            q = (tv.SapXep ?? "").Trim().ToLowerInvariant() switch
            {
                "gia_asc" or "price_asc" or "asc" => q.OrderBy(GiaHienThi),
                "gia_desc" or "price_desc" or "desc" => q.OrderByDescending(GiaHienThi),
                "ten_asc" or "name_asc" => q.OrderBy(m => m.TenMon, StringComparer.Create(new System.Globalization.CultureInfo("vi-VN"), true)),
                _ => q
            };

            var tatCa = q.ToList();
            int kichThuoc = tv.KichThuocHopLe;
            int soTrang = Math.Max(1, (tatCa.Count + kichThuoc - 1) / kichThuoc);
            int trang = Math.Min(tv.TrangHopLe, soTrang);
            var items = tatCa.Skip((trang - 1) * kichThuoc).Take(kichThuoc).ToList();

            var diem = await _monAn.TomTatDiemAsync(items.Select(m => m.MaMon!).ToList());
            items = items.Select(m => diem.TryGetValue(m.MaMon ?? "", out var d)
                ? m with { DiemTrungBinh = d.DiemTrungBinh, SoDanhGia = d.SoDanhGia }
                : m with { DiemTrungBinh = 0, SoDanhGia = 0 }).ToList();

            return new KetQuaTrang<MonAnBanDto> { Items = items, TongSo = tatCa.Count, Trang = trang, KichThuoc = kichThuoc };
        }

        /// <summary>Giá khách trả: giá sau giảm nếu có, ngược lại giá gốc.</summary>
        private static double GiaHienThi(MonAnBanDto m) => m.DonGiaSauGiam > 0 ? m.DonGiaSauGiam : (m.DonGia ?? 0);

        // GET: api/MonAn/{id} - Lấy thông tin chi tiết một món ăn.
        public async Task<KetQua<MonAnBanDto>> ChiTietAsync(string id)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var monAn = await _monAn.LayChiTietBanAsync(id);

            if (monAn == null)
            {
                return KetQua.NotFound();
            }

            var activeLoaiPromos = await GetActiveLoaiPromosAsync(today);
            double giaSauGiam = CalculateDonGiaSauGiam(monAn, activeLoaiPromos, today);
            int soSuatKhaDung = RestaurantCRM.BusinessLogic.Services.KhoService.TinhSoSuatKhaDung(monAn.DinhLuong);

            return KetQua.Ok(new MonAnBanDto {
                MaMon = monAn.MaMon, MaLoaiMon = monAn.MaLoaiMon, TenMon = monAn.TenMon, MoTa = monAn.MoTa, DuongDanAnh = monAn.DuongDanAnh, DonGia = monAn.DonGia,
                SoLuong = soSuatKhaDung,
                ConHang = (monAn.TrangThai == "Active" || monAn.TrangThai == "InStock") && soSuatKhaDung > 0,
                TrangThai = monAn.TrangThai,
                DonGiaSauGiam = Math.Max(0, giaSauGiam)
            });
        }

        private async Task<List<KmTheoLoai>> GetActiveLoaiPromosAsync(DateOnly today)
        {
            return await _monAn.LayKmLoaiDangChayAsync(today);
        }

        private static double CalculateDonGiaSauGiam(MonAn m, List<KmTheoLoai> activeLoaiPromos, DateOnly today)
        {
            double donGia = m.DonGia ?? 0;
            if (donGia <= 0) return 0;

            double maxDiscount = 0;

            if (m.KmTheoSp != null)
            {
                var validSpPromos = m.KmTheoSp.Where(k =>
                    k.MaChuongTrinhNavigation != null &&
                    (k.MaVoucher == null || !k.MaVoucher.StartsWith("[DA_HUY]_")) &&
                    ((k.PhanTramGiam.HasValue && k.PhanTramGiam > 0) || (k.TienGiam.HasValue && k.TienGiam > 0)) &&
                    (!k.SoLuongToiDa.HasValue || k.SoLuongToiDa <= 0 || k.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0) < k.SoLuongToiDa.Value) &&
                    (k.MaChuongTrinhNavigation.NgayBatDau == null || k.MaChuongTrinhNavigation.NgayBatDau <= today) &&
                    (k.MaChuongTrinhNavigation.NgayKetThuc == null || k.MaChuongTrinhNavigation.NgayKetThuc >= today));

                foreach (var k in validSpPromos)
                {
                    double disc = 0;
                    if (k.PhanTramGiam.HasValue && k.PhanTramGiam.Value > 0)
                        disc = donGia * k.PhanTramGiam.Value / 100.0;
                    else if (k.TienGiam.HasValue && k.TienGiam.Value > 0)
                        disc = k.TienGiam.Value;

                    if (k.GiamToiDa.HasValue && k.GiamToiDa.Value > 0 && disc > k.GiamToiDa.Value)
                        disc = k.GiamToiDa.Value;

                    if (disc > maxDiscount) maxDiscount = disc;
                }
            }

            if (!string.IsNullOrEmpty(m.MaLoaiMon) && activeLoaiPromos != null)
            {
                foreach (var p in activeLoaiPromos.Where(x => x.MaLoaiMon == m.MaLoaiMon))
                {
                    if (p.GiaTriDonToiThieu.HasValue && donGia < p.GiaTriDonToiThieu.Value)
                        continue;

                    double disc = 0;
                    if (p.PhanTramGiam.HasValue && p.PhanTramGiam.Value > 0)
                        disc = donGia * p.PhanTramGiam.Value / 100.0;
                    else if (p.TienGiam.HasValue && p.TienGiam.Value > 0)
                        disc = p.TienGiam.Value;

                    if (p.GiamToiDa.HasValue && p.GiamToiDa.Value > 0 && disc > p.GiamToiDa.Value)
                        disc = p.GiamToiDa.Value;

                    if (disc > maxDiscount) maxDiscount = disc;
                }
            }

            double giaVon = m.DinhLuong != null
                ? Math.Round(RestaurantCRM.BusinessLogic.Services.KhoService.GiaVonMon(m.DinhLuong), 0)
                : 0;

            double giaSauGiam = Math.Max(0, donGia - maxDiscount);
            if (giaVon > 0 && giaSauGiam < giaVon)
            {
                maxDiscount = Math.Max(0, donGia - giaVon);
                giaSauGiam = donGia - maxDiscount;
            }

            return giaSauGiam;
        }
    }
}
