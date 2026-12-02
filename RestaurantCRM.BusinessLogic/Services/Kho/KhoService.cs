using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Services;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>
    /// Nơi DUY NHẤT được thay đổi NGUYEN_LIEU.soLuongTon. Mỗi thay đổi ghi đúng 1 dòng sổ kho (LICH_SU_KHO).
    ///
    /// Quy ước khi dùng:
    ///  * Gọi bên trong transaction của controller (BeginTransactionAsync). Sau đó controller gọi
    ///    SaveChangesAsync (để lưu dòng sổ kho) rồi CommitAsync. Lỗi thì Rollback: tồn kho và sổ kho cùng quay lại.
    ///  * Tồn kho được cập nhật NGAY bằng câu UPDATE (ExecuteUpdate), không qua entity đang theo dõi.
    ///    Vì vậy controller KHÔNG được tự gán NguyenLieu.SoLuongTon / GiaVonBinhQuan, và không gọi
    ///    _service.Update(nguyenLieu) (lệnh này ghi đè mọi cột, kể cả tồn kho cũ).
    ///  * Mỗi nguyên liệu bị khóa ghi (X lock) từ lúc đọc đến hết transaction, nên 2 giao dịch đồng thời
    ///    trên cùng nguyên liệu phải chờ nhau: không bán vượt tồn, không mất phần cộng / trừ.
    ///    Nhiều nguyên liệu luôn được khóa theo thứ tự mã tăng dần để tránh deadlock.
    /// </summary>
    public partial class KhoService : IKhoService
    {
        private readonly IRestaurantService _service;

        public KhoService(IRestaurantService service)
        {
            _service = service;
        }

        /// <summary>Kết quả xuất kho cho hóa đơn. Loi != null là thất bại (caller phải rollback).</summary>
        public sealed class KetQuaXuat
        {
            public string? Loi { get; init; }

            /// <summary>Giá xuất (giá vốn bình quân lúc xuất) theo mã nguyên liệu, để tính giá vốn từng món.</summary>
            public Dictionary<string, double> GiaXuat { get; init; } = new();
        }

        /// <summary>Kết quả kiểm kê 1 nguyên liệu.</summary>
        public sealed class KetQuaKiemKe
        {
            public string? Loi { get; init; }
            public decimal TonTheoSo { get; init; }
            public decimal ChenhLech { get; init; }
        }

        private sealed record TonHienTai(
            string Ma, string Ten, string DonVi, decimal Ton,
            double GiaVonBinhQuan, double GiaNhapGanNhat, string? TrangThai)
        {
            /// <summary>Giá vốn dùng để xuất kho: bình quân; nguyên liệu chưa từng nhập thì lấy giá nhập gần nhất.</summary>
            public double GiaVon => GiaVonBinhQuan > 0 ? GiaVonBinhQuan : GiaNhapGanNhat;
        }

        private static int _demMa;

        // ------------------------------------------------------------------ Giá vốn (dùng chung)

        /// <summary>Giá vốn 1 đơn vị nguyên liệu: bình quân gia quyền; chưa có thì lấy giá nhập gần nhất.</summary>
        public static double GiaVonNguyenLieu(NguyenLieu? nl)
        {
            if (nl == null) return 0;
            return nl.GiaVonBinhQuan > 0 ? nl.GiaVonBinhQuan : (nl.GiaNhapGanNhat ?? 0);
        }

        /// <summary>Giá vốn 1 phần món theo định lượng (cần Include MaNguyenLieuNavigation). Chưa làm tròn.</summary>
        public static double GiaVonMon(IEnumerable<DinhLuong>? dinhLuong)
        {
            if (dinhLuong == null) return 0;
            return dinhLuong.Sum(dl => (double)dl.SoLuongCan * GiaVonNguyenLieu(dl.MaNguyenLieuNavigation));
        }

        /// <summary>
        /// Số suất tối đa có thể nấu từ tồn kho hiện tại theo định lượng (cần Include MaNguyenLieuNavigation).
        /// Trả 0 nếu chưa có định lượng hoặc bất kỳ nguyên liệu nào null / đã ngừng sử dụng (Inactive).
        /// </summary>
        public static int TinhSoSuatKhaDung(IEnumerable<DinhLuong>? dinhLuong)
        {
            if (dinhLuong == null) return 0;
            var list = dinhLuong as ICollection<DinhLuong> ?? dinhLuong.ToList();
            if (list.Count == 0) return 0;

            if (list.Any(dl =>
                    dl.MaNguyenLieuNavigation == null ||
                    string.Equals(dl.MaNguyenLieuNavigation.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase)))
            {
                return 0;
            }

            decimal minSuat = list.Min(dl =>
            {
                var ton = dl.MaNguyenLieuNavigation?.SoLuongTon ?? 0;
                if (dl.SoLuongCan <= 0) return 0m;
                return Math.Floor(ton / dl.SoLuongCan);
            });
            if (minSuat <= 0) return 0;
            return minSuat > int.MaxValue ? int.MaxValue : (int)minSuat;
        }

        // ------------------------------------------------------------------ Tiện ích

        /// <summary>
        /// Tìm nhân viên ĐANG HOẠT ĐỘNG theo mã hoặc tên đăng nhập. Trả về mã nhân viên, hoặc null nếu không có
        /// hay đã bị khóa (token cũ của tài khoản vừa bị khóa vẫn còn hạn nhưng không thao tác được nữa).
        /// </summary>
        public async Task<string?> TimMaNhanVienAsync(string? maHoacTenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(maHoacTenDangNhap)) return null;
            var key = maHoacTenDangNhap.Trim();
            return await _service.Query<NhanVien>().AsNoTracking()
                .Where(n => (n.MaNhanVien == key || n.TenDangNhap == key) && n.TrangThai == "Active")
                .Select(n => n.MaNhanVien)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Khóa ghi dòng hóa đơn đến hết transaction và trả về trạng thái MỚI NHẤT trong CSDL (null nếu không có).
        /// Dùng trước khi hủy đơn để 2 yêu cầu hủy cùng lúc không hoàn kho 2 lần.
        /// </summary>
        public async Task<string?> KhoaHoaDonAsync(string maHoaDon)
        {
            int rows = await _service.Query<HoaDon>()
                .Where(h => h.MaHoaDon == maHoaDon)
                .ExecuteUpdateAsync(u => u.SetProperty(h => h.TrangThai, h => h.TrangThai));
            if (rows == 0) return null;

            return await _service.Query<HoaDon>().AsNoTracking()
                .Where(h => h.MaHoaDon == maHoaDon)
                .Select(h => h.TrangThai ?? "Pending")
                .FirstAsync();
        }

        /// <summary>Mã chứng từ cho phiếu kiểm kê: KK + thời gian (tối đa 20 ký tự).</summary>
        public static string TaoMaChungTu(string tienTo) => $"{tienTo}{DateTime.Now:yyMMddHHmmssfff}";

        /// <summary>LSK + yyMMddHHmmssfff + 2 số đếm = 20 ký tự; tăng dần theo thời gian.</summary>
        private static string TaoMaLichSu()
        {
            int dem = (Interlocked.Increment(ref _demMa) & int.MaxValue) % 100;
            return $"LSK{DateTime.Now:yyMMddHHmmssfff}{dem:D2}";
        }

        /// <summary>Khóa ghi dòng nguyên liệu (UPDATE giữ nguyên giá trị) rồi đọc số liệu mới nhất.</summary>
        private async Task<TonHienTai?> KhoaVaDocAsync(string maNl)
        {
            int rows = await _service.Query<NguyenLieu>()
                .Where(n => n.MaNguyenLieu == maNl)
                .ExecuteUpdateAsync(u => u.SetProperty(n => n.SoLuongTon, n => n.SoLuongTon));
            if (rows == 0) return null;

            return await _service.Query<NguyenLieu>().AsNoTracking()
                .Where(n => n.MaNguyenLieu == maNl)
                .Select(n => new TonHienTai(
                    n.MaNguyenLieu, n.TenNguyenLieu, n.DonViTinh, n.SoLuongTon ?? 0,
                    n.GiaVonBinhQuan, n.GiaNhapGanNhat ?? 0, n.TrangThai))
                .FirstAsync();
        }

        /// <summary>Ghi tồn mới (đã khóa) + thêm 1 dòng sổ kho (lưu khi caller SaveChanges).</summary>
        private async Task GhiAsync(
            TonHienTai nl, decimal soLuong, string loai,
            double? donGia, string? maChungTu, string? maNhanVien, string? ghiChu,
            double? giaVonMoi = null, double? giaNhapMoi = null)
        {
            decimal tonSau = nl.Ton + soLuong;
            if (tonSau < 0)
                throw new InvalidOperationException($"Tồn kho '{nl.Ten}' không được âm.");

            decimal? tonGhi = tonSau;
            var q = _service.Query<NguyenLieu>().Where(n => n.MaNguyenLieu == nl.Ma);
            if (giaVonMoi.HasValue && giaNhapMoi.HasValue)
            {
                double gv = giaVonMoi.Value;
                double? gn = giaNhapMoi.Value;
                await q.ExecuteUpdateAsync(u => u
                    .SetProperty(n => n.SoLuongTon, tonGhi)
                    .SetProperty(n => n.GiaVonBinhQuan, gv)
                    .SetProperty(n => n.GiaNhapGanNhat, gn));
            }
            else if (giaVonMoi.HasValue)
            {
                double gv = giaVonMoi.Value;
                await q.ExecuteUpdateAsync(u => u
                    .SetProperty(n => n.SoLuongTon, tonGhi)
                    .SetProperty(n => n.GiaVonBinhQuan, gv));
            }
            else
            {
                await q.ExecuteUpdateAsync(u => u.SetProperty(n => n.SoLuongTon, tonGhi));
            }

            _service.Add(new LichSuKho
            {
                MaLichSu = TaoMaLichSu(),
                MaNguyenLieu = nl.Ma,
                Loai = loai,
                SoLuong = soLuong,
                TonSau = tonSau,
                DonGia = donGia.HasValue ? Math.Round(donGia.Value, 2) : null,
                MaChungTu = maChungTu,
                MaNhanVien = maNhanVien,
                ThoiGian = DateTime.Now,
                GhiChu = ghiChu != null && ghiChu.Length > 255 ? ghiChu[..255] : ghiChu
            });
        }

        // ------------------------------------------------------------------ Nghiệp vụ

        /// <summary>
        /// Xuất kho cho hóa đơn: trừ từng nguyên liệu (mã tăng dần), ghi XUAT_BAN với giá xuất = giá vốn bình quân.
        /// Thiếu nguyên liệu nào thì dừng và trả lỗi; caller phải rollback để các dòng đã trừ quay lại.
        /// </summary>
        public async Task<KetQuaXuat> XuatChoHoaDonAsync(
            string maHoaDon, IReadOnlyDictionary<string, decimal> canDung, string? maNhanVien)
        {
            var giaXuat = new Dictionary<string, double>();
            foreach (var (maNl, soLuong) in canDung.OrderBy(k => k.Key, StringComparer.Ordinal))
            {
                if (soLuong <= 0) continue;

                var nl = await KhoaVaDocAsync(maNl);
                if (nl == null)
                    return new KetQuaXuat { Loi = $"Không tìm thấy nguyên liệu '{maNl}'." };
                if (string.Equals(nl.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase))
                    return new KetQuaXuat { Loi = $"Nguyên liệu '{nl.Ten}' đã ngừng sử dụng, không thể thực hiện đơn hàng." };
                if (nl.Ton < soLuong)
                    return new KetQuaXuat
                    {
                        Loi = $"Không đủ nguyên liệu '{nl.Ten}' để thực hiện đơn hàng (Kho chỉ còn: {nl.Ton:N2} {nl.DonVi}, cần: {soLuong:N2} {nl.DonVi})."
                    };

                await GhiAsync(nl, -soLuong, LoaiBienDongKho.XuatBan, nl.GiaVon, maHoaDon, maNhanVien,
                    $"Xuất bán hóa đơn {maHoaDon}");
                giaXuat[maNl] = nl.GiaVon;
            }
            return new KetQuaXuat { GiaXuat = giaXuat };
        }

        /// <summary>
        /// Hoàn kho khi hủy hóa đơn: cộng lại ĐÚNG số đã XUAT_BAN của hóa đơn (theo sổ kho, không theo định lượng hiện tại),
        /// trừ phần đã hoàn trước đó, nên gọi nhiều lần cũng không hoàn trùng. Giá vốn bình quân giữ nguyên.
        /// Nên gọi KhoaHoaDonAsync trước trong cùng transaction. Trả về số nguyên liệu đã hoàn.
        /// </summary>
        public async Task<int> HoanTheoHoaDonAsync(string maHoaDon, string? maNhanVien, string? ghiChu = null)
        {
            var soKho = await _service.Query<LichSuKho>().AsNoTracking()
                .Where(l => l.MaChungTu == maHoaDon
                         && (l.Loai == LoaiBienDongKho.XuatBan || l.Loai == LoaiBienDongKho.HoanHuy))
                .Select(l => new { l.MaNguyenLieu, l.SoLuong })
                .ToListAsync();

            // Xuất là số âm, hoàn là số dương: tổng còn âm = phần chưa hoàn.
            var conPhaiHoan = soKho
                .GroupBy(l => l.MaNguyenLieu)
                .Select(g => new { MaNl = g.Key, SoLuong = -g.Sum(x => x.SoLuong) })
                .Where(x => x.SoLuong > 0)
                .OrderBy(x => x.MaNl, StringComparer.Ordinal)
                .ToList();

            int dem = 0;
            foreach (var item in conPhaiHoan)
            {
                var nl = await KhoaVaDocAsync(item.MaNl);
                if (nl == null) continue;
                await GhiAsync(nl, item.SoLuong, LoaiBienDongKho.HoanHuy, nl.GiaVon, maHoaDon, maNhanVien,
                    ghiChu ?? $"Hoàn kho do hủy hóa đơn {maHoaDon}");
                dem++;
            }
            return dem;
        }

        /// <summary>
        /// Nhập kho theo phiếu nhập (NHAP): con đường DUY NHẤT để hàng vào kho. Số lượng phải là số nguyên.
        /// Cập nhật giá vốn bình quân gia quyền: giá mới = (tồn x giá cũ + SL x giá nhập) / (tồn + SL);
        /// tồn &lt;= 0 thì lấy giá nhập. Đồng thời cập nhật giá nhập gần nhất. Trả về lỗi hoặc null.
        /// </summary>
        public async Task<string?> NhapAsync(
            string maNl, decimal soLuong, double donGia,
            string maPhieuNhap, string? maNhanVien, string? ghiChu)
        {
            if (soLuong <= 0) return "Số lượng nhập phải lớn hơn 0.";
            if (decimal.Truncate(soLuong) != soLuong) return "Số lượng nhập phải là số nguyên.";
            if (donGia < 0) return "Đơn giá nhập không được âm.";

            var nl = await KhoaVaDocAsync(maNl);
            if (nl == null) return $"Không tìm thấy nguyên liệu '{maNl}'.";

            decimal tonMoi = nl.Ton + soLuong;
            double giaVonMoi = nl.Ton <= 0
                ? donGia
                : ((double)nl.Ton * nl.GiaVon + (double)soLuong * donGia) / (double)tonMoi;
            giaVonMoi = Math.Round(Math.Max(0, giaVonMoi), 2);

            await GhiAsync(nl, soLuong, LoaiBienDongKho.Nhap, donGia, maPhieuNhap, maNhanVien, ghiChu,
                giaVonMoi: giaVonMoi,
                giaNhapMoi: donGia);
            return null;
        }

        /// <summary>
        /// Kiểm kê: đưa tồn theo sổ về đúng tồn thực tế đếm được. Chênh lệch = thực tế - sổ (khóa dòng rồi mới tính,
        /// nên đơn hàng đang chạy song song không làm sai chênh lệch). Không chênh lệch thì không ghi sổ.
        /// </summary>
        public async Task<KetQuaKiemKe> KiemKeAsync(
            string maNl, decimal tonThucTe, string maChungTu, string? maNhanVien, string? lyDo)
        {
            if (tonThucTe < 0) return new KetQuaKiemKe { Loi = "Tồn thực tế không được âm." };

            var nl = await KhoaVaDocAsync(maNl);
            if (nl == null) return new KetQuaKiemKe { Loi = $"Không tìm thấy nguyên liệu '{maNl}'." };

            decimal chenhLech = tonThucTe - nl.Ton;
            if (chenhLech != 0)
            {
                await GhiAsync(nl, chenhLech, LoaiBienDongKho.KiemKe, nl.GiaVon, maChungTu, maNhanVien,
                    string.IsNullOrWhiteSpace(lyDo)
                        ? (chenhLech < 0 ? "Kiểm kê: thiếu so với sổ" : "Kiểm kê: dư so với sổ")
                        : lyDo.Trim());
            }
            return new KetQuaKiemKe { TonTheoSo = nl.Ton, ChenhLech = chenhLech };
        }
    }
}
