using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class KhoRepository(RestaurantCrmContext db) : RepositoryBase(db), IKhoRepository
{
    public async Task<string?> TimMaNhanVienHoatDongAsync(string key)
    {
        return await Db.Set<NhanVien>().AsNoTracking()
            .Where(n => (n.MaNhanVien == key || n.TenDangNhap == key) && n.TrangThai == "Active")
            .Select(n => n.MaNhanVien)
            .FirstOrDefaultAsync();
    }

    public async Task<TonKhoHienTai?> KhoaVaDocTonAsync(string maNl)
    {
        int rows = await Db.Set<NguyenLieu>()
            .Where(n => n.MaNguyenLieu == maNl)
            .ExecuteUpdateAsync(u => u.SetProperty(n => n.SoLuongTon, n => n.SoLuongTon));
        if (rows == 0) return null;

        return await Db.Set<NguyenLieu>().AsNoTracking()
            .Where(n => n.MaNguyenLieu == maNl)
            .Select(n => new TonKhoHienTai(
                n.MaNguyenLieu, n.TenNguyenLieu, n.DonViTinh, n.SoLuongTon ?? 0,
                n.GiaVonBinhQuan, n.GiaNhapGanNhat ?? 0, n.TrangThai))
            .FirstAsync();
    }

    public async Task CapNhatTonAsync(TonKhoHienTai nl, decimal tonSau, double? giaVonMoi, double? giaNhapMoi)
    {
        // Giữ đúng cấu trúc biến như code cũ (tonGhi ở phạm vi hàm, gv/gn trong từng nhánh) để tên tham số SQL không đổi
        decimal? tonGhi = tonSau;
        var q = Db.Set<NguyenLieu>().Where(n => n.MaNguyenLieu == nl.Ma);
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
    }

    public async Task<List<(string MaNguyenLieu, string Loai, decimal SoLuong, double? DonGia)>> LaySoKhoXuatHoanAsync(string maHoaDon)
    {
        var soKho = await Db.Set<LichSuKho>().AsNoTracking()
            .Where(l => l.MaChungTu == maHoaDon
                     && (l.Loai == LoaiBienDongKho.XuatBan || l.Loai == LoaiBienDongKho.HoanHuy))
            .Select(l => new { l.MaNguyenLieu, l.Loai, l.SoLuong, l.DonGia })
            .ToListAsync();
        return soKho.Select(l => (l.MaNguyenLieu, l.Loai, l.SoLuong, l.DonGia)).ToList();
    }

    public void ThemLichSu(LichSuKho lichSu) => Db.Set<LichSuKho>().Add(lichSu);

    // ── Trạng thái món tự động theo tồn kho ──
    private IQueryable<MonAn> MonKemDinhLuong(IReadOnlyCollection<string> trangThai)
    {
        var ds = trangThai.ToList();
        return Db.Set<MonAn>()
            .AsNoTracking()
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .Where(m => ds.Contains(m.TrangThai!));
    }

    public Task<List<MonAn>> LayMonTheoNguyenLieuAsync(string maNl, IReadOnlyCollection<string> trangThai) =>
        MonKemDinhLuong(trangThai).Where(m => m.DinhLuong.Any(dl => dl.MaNguyenLieu == maNl)).ToListAsync();

    public Task<List<MonAn>> LayMonTheoMaAsync(string maMon, IReadOnlyCollection<string> trangThai) =>
        MonKemDinhLuong(trangThai).Where(m => m.MaMon == maMon).ToListAsync();

    public async Task DoiTrangThaiMonAsync(IReadOnlyCollection<string> maMon, string tuTrangThai, string sangTrangThai)
    {
        if (maMon.Count == 0) return;
        var ds = maMon.ToList();
        await Db.Set<MonAn>()
            .Where(m => ds.Contains(m.MaMon) && m.TrangThai == tuTrangThai)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.TrangThai, sangTrangThai));
    }

    // ── Màn hình kho ──
    public async Task<List<TonKhoDto>> DanhSachTonKhoAsync()
    {
        return await Db.Set<NguyenLieu>()
            .AsNoTracking()
            .OrderBy(nl => nl.SoLuongTon)
            .Select(nl => new TonKhoDto
            {
                MaNguyenLieu = nl.MaNguyenLieu,
                TenNguyenLieu = nl.TenNguyenLieu,
                DonViTinh = nl.DonViTinh,
                SoLuongTon = nl.SoLuongTon ?? 0,
                GiaNhapGanNhat = nl.GiaNhapGanNhat ?? 0,
                GiaVonBinhQuan = nl.GiaVonBinhQuan > 0 ? nl.GiaVonBinhQuan : (nl.GiaNhapGanNhat ?? 0),
                TonToiThieu = nl.TonToiThieu,
                TrangThai = nl.TrangThai ?? "Active",
                CanhBao = (nl.SoLuongTon ?? 0) <= 0 ? "HetHang" : (nl.SoLuongTon ?? 0) <= nl.TonToiThieu ? "SapHet" : "DuHang",
                // Tương thích ngược với client cũ
                MaMon = nl.MaNguyenLieu,
                TenMon = nl.TenNguyenLieu
            })
            .ToListAsync();
    }

    public async Task<(string MaNguyenLieu, string TenNguyenLieu, string DonViTinh, decimal SoLuongTon)?> LayNguyenLieuTheKhoAsync(string maNguyenLieu)
    {
        var nl = await Db.Set<NguyenLieu>().AsNoTracking()
            .Where(n => n.MaNguyenLieu == maNguyenLieu)
            .Select(n => new { n.MaNguyenLieu, n.TenNguyenLieu, n.DonViTinh, SoLuongTon = n.SoLuongTon ?? 0 })
            .FirstOrDefaultAsync();
        return nl == null ? null : (nl.MaNguyenLieu, nl.TenNguyenLieu, nl.DonViTinh, nl.SoLuongTon);
    }

    public async Task<List<TheKhoDongDto>> LayTheKhoAsync(string maNguyenLieu, DateTime? tuNgay, DateTime? denNgay)
    {
        var q = Db.Set<LichSuKho>().AsNoTracking().Where(l => l.MaNguyenLieu == maNguyenLieu);
        if (tuNgay.HasValue) q = q.Where(l => l.ThoiGian >= tuNgay.Value.Date);
        if (denNgay.HasValue) q = q.Where(l => l.ThoiGian < denNgay.Value.Date.AddDays(1));

        return await q
            .OrderBy(l => l.ThoiGian).ThenBy(l => l.MaLichSu)
            .Select(l => new TheKhoDongDto
            {
                MaLichSu = l.MaLichSu,
                ThoiGian = l.ThoiGian,
                Loai = l.Loai,
                SoLuong = l.SoLuong,
                TonSau = l.TonSau,
                DonGia = l.DonGia,
                MaChungTu = l.MaChungTu,
                MaNhanVien = l.MaNhanVien,
                TenNhanVien = l.MaNhanVienNavigation != null ? l.MaNhanVienNavigation.HoTen : null,
                GhiChu = l.GhiChu
            })
            .ToListAsync();
    }

    public async Task<List<DoiSoatDongDto>> LayNguyenLieuLechSoAsync()
    {
        var tongSo = Db.Set<LichSuKho>()
            .GroupBy(l => l.MaNguyenLieu)
            .Select(g => new { MaNguyenLieu = g.Key, Tong = g.Sum(x => x.SoLuong) });

        // Giữ nguyên truy vấn với anonymous type (có Where sau Select), chỉ đổi sang record sau khi đọc xong
        var lech = await Db.Set<NguyenLieu>().AsNoTracking()
            .Select(n => new
            {
                n.MaNguyenLieu,
                n.TenNguyenLieu,
                TonKho = n.SoLuongTon ?? 0,
                TongSoKho = tongSo.Where(t => t.MaNguyenLieu == n.MaNguyenLieu).Select(t => (decimal?)t.Tong).FirstOrDefault() ?? 0
            })
            .Where(x => x.TonKho != x.TongSoKho)
            .ToListAsync();

        return lech.Select(x => new DoiSoatDongDto
        {
            MaNguyenLieu = x.MaNguyenLieu,
            TenNguyenLieu = x.TenNguyenLieu,
            TonKho = x.TonKho,
            TongSoKho = x.TongSoKho
        }).ToList();
    }
}

public sealed class PhieuNhapRepository(RestaurantCrmContext db) : RepositoryBase(db), IPhieuNhapRepository
{
    public async Task<List<PhieuNhapDto>> DanhSachAsync()
    {
        return await Db.Set<PhieuNhapHang>()
            .AsNoTracking()
            .OrderByDescending(p => p.NgayNhap)
            .Select(p => new PhieuNhapDto
            {
                MaPhieuNhap = p.MaPhieuNhap,
                MaNhaCungCap = p.MaNhaCungCap,
                TenNhaCungCap = p.MaNhaCungCapNavigation != null ? p.MaNhaCungCapNavigation.TenNhaCungCap : null,
                MaNhanVien = p.MaNhanVien,
                TenNhanVien = p.MaNhanVienNavigation != null ? p.MaNhanVienNavigation.HoTen : (p.MaNhanVien ?? "Không rõ"),
                NgayNhap = p.NgayNhap,
                TongTien = p.TongTien,
                GhiChu = p.GhiChu
            })
            .ToListAsync();
    }

    public async Task<PhieuNhapHang?> LayChiTietAsync(string id)
    {
        return await Db.Set<PhieuNhapHang>()
            .AsNoTracking()
            .Include(p => p.MaNhaCungCapNavigation)
            .Include(p => p.MaNhanVienNavigation)
            .Include(p => p.ChiTietPhieuNhap)
                .ThenInclude(c => c.MaNguyenLieuNavigation)
            .FirstOrDefaultAsync(p => p.MaPhieuNhap == id);
    }

    public async Task<(bool TonTai, string? TenNhaCungCap, string? TrangThai)> LayNhaCungCapAsync(PhieuNhapCreateRequest request)
    {
        var ncc = await Db.Set<NhaCungCap>().AsNoTracking()
            .Where(n => n.MaNhaCungCap == request.MaNhaCungCap)
            .Select(n => new { n.TenNhaCungCap, n.TrangThai })
            .FirstOrDefaultAsync();
        return ncc == null ? (false, null, null) : (true, ncc.TenNhaCungCap, ncc.TrangThai);
    }

    public async Task<List<NguyenLieuRutGonDuLieu>> LayNguyenLieuTheoMaAsync(List<string> dsMaNl)
    {
        return await Db.Set<NguyenLieu>().AsNoTracking()
            .Where(nl => dsMaNl.Contains(nl.MaNguyenLieu))
            .Select(nl => new NguyenLieuRutGonDuLieu
            {
                MaNguyenLieu = nl.MaNguyenLieu,
                TenNguyenLieu = nl.TenNguyenLieu,
                DonViTinh = nl.DonViTinh,
                TrangThai = nl.TrangThai
            })
            .ToListAsync();
    }

    public void Them(PhieuNhapHang phieuNhap) => Db.Set<PhieuNhapHang>().Add(phieuNhap);
    public void ThemChiTiet(ChiTietPhieuNhap chiTiet) => Db.Set<ChiTietPhieuNhap>().Add(chiTiet);
}
