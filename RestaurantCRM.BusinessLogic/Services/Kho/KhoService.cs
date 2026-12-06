using RestaurantCRM.Shared;
using Microsoft.Extensions.Logging;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;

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
    ///    Update(nguyenLieu) (lệnh này ghi đè mọi cột, kể cả tồn kho cũ).
    ///  * Mỗi nguyên liệu bị khóa ghi (X lock) từ lúc đọc đến hết transaction, nên 2 giao dịch đồng thời
    ///    trên cùng nguyên liệu phải chờ nhau: không bán vượt tồn, không mất phần cộng / trừ.
    ///    Nhiều nguyên liệu luôn được khóa theo thứ tự mã tăng dần để tránh deadlock.
    /// </summary>
    public partial class KhoService : IKhoService
    {
        private readonly IKhoRepository _kho;
        private readonly IHoaDonRepository _hoaDon;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<KhoService> _logger;

        public KhoService(IKhoRepository kho, IHoaDonRepository hoaDon, IUnitOfWork uow, ILogger<KhoService> logger)
        {
            _kho = kho;
            _hoaDon = hoaDon;
            _uow = uow;
            _logger = logger;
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

        // ------------------------------------------------------------------ Trạng thái món theo tồn kho
        //
        // Quy tắc: InStock mà không nấu nổi 1 suất → OutOfStock; OutOfStock mà nấu được ≥ 1 suất → InStock.
        // Món Discontinued (quản lý cố ý ngừng) KHÔNG BAO GIỜ bị đổi.
        //
        // KHÔNG đồng bộ trong transaction nghiệp vụ: việc đồng bộ đọc mọi nguyên liệu khác của món và UPDATE MON_AN,
        // phá thứ tự khóa "nguyên liệu theo mã tăng dần" → 2 đơn dùng chung nguyên liệu có thể deadlock.
        // Trạng thái món chỉ để hiển thị (chặn bán vượt tồn đã do XuatChoHoaDonAsync kiểm tồn thật trong transaction),
        // nên chỉ ghi nhận mã cần đồng bộ, rồi caller gọi DongBoSauGiaoDichAsync() SAU CommitAsync().
        // KhoService là scoped (mỗi request 1 instance) nên các tập gom không lẫn giữa các request.

        private readonly HashSet<string> _nlCanDongBo = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _monCanDongBo = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Ghi nhận nguyên liệu vừa đổi trạng thái (Active/Inactive) để đồng bộ các món dùng nó sau khi lưu.</summary>
        public void DanhDauNguyenLieuCanDongBo(string maNl) => _nlCanDongBo.Add(maNl);

        /// <summary>Ghi nhận món vừa thêm / sửa để đồng bộ trạng thái theo tồn kho sau khi commit.</summary>
        public void DanhDauMonCanDongBo(string maMon) => _monCanDongBo.Add(maMon);

        /// <summary>
        /// Đồng bộ trạng thái các món đã ghi nhận. CHỈ gọi SAU khi transaction đã commit (hoặc sau khi lưu nếu không có transaction).
        /// Không bao giờ ném lỗi: lỗi chỉ ghi log, trạng thái món tạm cũ đến lần đổi kho kế tiếp, còn dữ liệu nghiệp vụ vẫn đúng.
        /// </summary>
        public async Task DongBoSauGiaoDichAsync()
        {
            var dsNl = _nlCanDongBo.OrderBy(x => x, StringComparer.Ordinal).ToList();
            var dsMon = _monCanDongBo.OrderBy(x => x, StringComparer.Ordinal).ToList();
            _nlCanDongBo.Clear();
            _monCanDongBo.Clear();

            foreach (var maNl in dsNl)
            {
                try { await DongBoTrangThaiMonTheoNguyenLieuAsync(maNl); }
                catch (Exception ex) { _logger.LogWarning(ex, "Không đồng bộ được trạng thái các món dùng nguyên liệu {MaNguyenLieu}", maNl); }
            }
            foreach (var maMon in dsMon)
            {
                try { await DongBoTrangThaiMonAsync(maMon); }
                catch (Exception ex) { _logger.LogWarning(ex, "Không đồng bộ được trạng thái món {MaMon}", maMon); }
            }
        }

        private async Task DongBoTrangThaiMonTheoNguyenLieuAsync(string maNl)
        {
            DongBo(await _kho.LayMonTheoNguyenLieuAsync(maNl, TrangThaiMon.TuDongTheoKho), out var hetHang, out var moBan);
            await GhiTrangThaiMonAsync(hetHang, moBan);
        }

        private async Task DongBoTrangThaiMonAsync(string maMon)
        {
            DongBo(await _kho.LayMonTheoMaAsync(maMon, TrangThaiMon.TuDongTheoKho), out var hetHang, out var moBan);
            await GhiTrangThaiMonAsync(hetHang, moBan);
        }

        private static void DongBo(List<MonAn> dsMon, out List<string> hetHang, out List<string> moBan)
        {
            hetHang = new List<string>();
            moBan = new List<string>();
            foreach (var m in dsMon)
            {
                bool nauDuoc = TinhSoSuatKhaDung(m.DinhLuong) > 0;
                if (m.TrangThai == TrangThaiMon.InStock && !nauDuoc) hetHang.Add(m.MaMon);
                else if (m.TrangThai == TrangThaiMon.OutOfStock && nauDuoc) moBan.Add(m.MaMon);
            }
        }

        private async Task GhiTrangThaiMonAsync(List<string> hetHang, List<string> moBan)
        {
            await _kho.DoiTrangThaiMonAsync(hetHang, TrangThaiMon.InStock, TrangThaiMon.OutOfStock);
            await _kho.DoiTrangThaiMonAsync(moBan, TrangThaiMon.OutOfStock, TrangThaiMon.InStock);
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
            return await _kho.TimMaNhanVienHoatDongAsync(key);
        }

        /// <summary>
        /// Khóa ghi dòng hóa đơn đến hết transaction và trả về trạng thái MỚI NHẤT trong CSDL (null nếu không có).
        /// Dùng trước khi hủy đơn để 2 yêu cầu hủy cùng lúc không hoàn kho 2 lần.
        /// </summary>
        public async Task<string?> KhoaHoaDonAsync(string maHoaDon)
        {
            return await _hoaDon.KhoaVaDocTrangThaiAsync(maHoaDon);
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
        private async Task<TonKhoHienTai?> KhoaVaDocAsync(string maNl)
        {
            return await _kho.KhoaVaDocTonAsync(maNl);
        }

        /// <summary>Ghi tồn mới (đã khóa) + thêm 1 dòng sổ kho (lưu khi caller SaveChanges).</summary>
        private async Task GhiAsync(
            TonKhoHienTai nl, decimal soLuong, string loai,
            double? donGia, string? maChungTu, string? maNhanVien, string? ghiChu,
            double? giaVonMoi = null, double? giaNhapMoi = null)
        {
            decimal tonSau = nl.Ton + soLuong;
            if (tonSau < 0)
                throw new InvalidOperationException($"Tồn kho '{nl.Ten}' không được âm.");

            await _kho.CapNhatTonAsync(nl, tonSau, giaVonMoi, giaNhapMoi);

            // Mọi thay đổi tồn đều qua đây: ghi nhận để đồng bộ trạng thái món SAU KHI COMMIT (xem DongBoSauGiaoDichAsync)
            _nlCanDongBo.Add(nl.Ma);

            _kho.ThemLichSu(new LichSuKho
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
        /// Hoàn kho khi hủy hóa đơn: cộng lại ĐÚNG số lượng và đơn giá đã XUAT_BAN của hóa đơn (theo sổ kho, không theo định lượng hiện tại),
        /// trừ phần đã hoàn trước đó, nên gọi nhiều lần cũng không hoàn trùng. Tính lại giá vốn bình quân gia quyền (không đổi giá nhập gần nhất)
        /// để bảo toàn tổng giá trị tồn kho. Nên gọi KhoaHoaDonAsync trước trong cùng transaction. Trả về số nguyên liệu đã hoàn.
        /// </summary>
        public async Task<int> HoanTheoHoaDonAsync(string maHoaDon, string? maNhanVien, string? ghiChu = null)
        {
            var soKho = await _kho.LaySoKhoXuatHoanAsync(maHoaDon);

            // Xuất là số âm, hoàn là số dương: tổng còn âm = phần chưa hoàn.
            // Đơn giá hoàn = bình quân gia quyền đơn giá các dòng XUAT_BAN của hóa đơn đó (fallback giá vốn hiện tại nếu thiếu).
            var conPhaiHoan = soKho
                .GroupBy(l => l.MaNguyenLieu)
                .Select(g =>
                {
                    var dongXuat = g.Where(x => x.Loai == LoaiBienDongKho.XuatBan && x.DonGia.HasValue && x.SoLuong < 0).ToList();
                    decimal tongSlXuat = dongXuat.Sum(x => -x.SoLuong);
                    double? giaXuat = tongSlXuat > 0
                        ? dongXuat.Sum(x => (double)(-x.SoLuong) * x.DonGia!.Value) / (double)tongSlXuat
                        : null;
                    return new { MaNl = g.Key, SoLuong = -g.Sum(x => x.SoLuong), GiaXuat = giaXuat };
                })
                .Where(x => x.SoLuong > 0)
                .OrderBy(x => x.MaNl, StringComparer.Ordinal)
                .ToList();

            int dem = 0;
            foreach (var item in conPhaiHoan)
            {
                var nl = await KhoaVaDocAsync(item.MaNl);
                if (nl == null) continue;

                double giaHoan = item.GiaXuat.HasValue ? Math.Round(Math.Max(0, item.GiaXuat.Value), 2) : nl.GiaVon;
                decimal tonMoi = nl.Ton + item.SoLuong;
                double giaVonMoi = nl.Ton <= 0
                    ? giaHoan
                    : ((double)nl.Ton * nl.GiaVon + (double)item.SoLuong * giaHoan) / (double)tonMoi;
                giaVonMoi = Math.Round(Math.Max(0, giaVonMoi), 2);

                await GhiAsync(nl, item.SoLuong, LoaiBienDongKho.HoanHuy, giaHoan, maHoaDon, maNhanVien,
                    ghiChu ?? $"Hoàn kho do hủy hóa đơn {maHoaDon}",
                    giaVonMoi: giaVonMoi);
                dem++;
            }
            return dem;
        }

        /// <summary>
        /// Nhập kho theo phiếu nhập (NHAP): con đường DUY NHẤT để hàng vào kho.
        /// Đơn vị đo lường (kg, lít, g, ml...) được nhập số lẻ tối đa 2 chữ số thập phân; đơn vị đếm bắt buộc số nguyên.
        /// Cập nhật giá vốn bình quân gia quyền: giá mới = (tồn x giá cũ + SL x giá nhập) / (tồn + SL);
        /// tồn &lt;= 0 thì lấy giá nhập. Đồng thời cập nhật giá nhập gần nhất. Trả về lỗi hoặc null.
        /// </summary>
        public async Task<string?> NhapAsync(
            string maNl, decimal soLuong, double donGia,
            string maPhieuNhap, string? maNhanVien, string? ghiChu)
        {
            if (soLuong <= 0) return "Số lượng nhập phải lớn hơn 0.";
            if (decimal.Round(soLuong, 2) != soLuong) return "Số lượng nhập tối đa 2 chữ số thập phân.";
            if (donGia < 0) return "Đơn giá nhập không được âm.";

            var nl = await KhoaVaDocAsync(maNl);
            if (nl == null) return $"Không tìm thấy nguyên liệu '{maNl}'.";
            if (!DonViTinhHelper.ChoPhepSoLe(nl.DonVi) && decimal.Truncate(soLuong) != soLuong)
                return $"Nguyên liệu '{nl.Ten}' (đơn vị '{nl.DonVi}') chỉ cho phép nhập số nguyên.";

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
