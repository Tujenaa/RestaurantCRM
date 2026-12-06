using RestaurantCRM.Shared;
using RestaurantCRM.BusinessLogic.Common;
using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class MonAnRepository(RestaurantCrmContext db) : RepositoryBase(db), IMonAnRepository
{
    // ── Phía bán (Web) ──
    public async Task<List<MonAn>> DanhSachBanAsync(string? maLoai, IReadOnlyCollection<string> trangThaiLoaiTru)
    {
        var loaiTru = trangThaiLoaiTru.ToList();
        var query = Db.Set<MonAn>()
            .Include(m => m.KmTheoSp)
                .ThenInclude(k => k.MaChuongTrinhNavigation)
            .Include(m => m.KmTheoSp)
                .ThenInclude(k => k.ChiTietHoaDon)
                    .ThenInclude(c => c.MaHoaDonNavigation)
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .Include(m => m.MaLoaiMonNavigation)
            .Where(m => m.TrangThai == null || !loaiTru.Contains(m.TrangThai))
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(maLoai) && maLoai != "all" && maLoai != "Tất cả")
        {
            query = query.Where(m => m.MaLoaiMon == maLoai || (m.MaLoaiMonNavigation != null && m.MaLoaiMonNavigation.TenLoaiMon == maLoai));
        }

        return await query.ToListAsync();
    }

    public async Task<List<MonAn>> DanhSachTheoLoaiAsync(string maLoai, IReadOnlyCollection<string> trangThaiLoaiTru)
    {
        var loaiTru = trangThaiLoaiTru.ToList();
        return await Db.Set<MonAn>()
            .Include(m => m.KmTheoSp)
                .ThenInclude(k => k.MaChuongTrinhNavigation)
            .Include(m => m.KmTheoSp)
                .ThenInclude(k => k.ChiTietHoaDon)
                    .ThenInclude(c => c.MaHoaDonNavigation)
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .Include(m => m.MaLoaiMonNavigation)
            .Where(m => (m.MaLoaiMon == maLoai || (m.MaLoaiMonNavigation != null && m.MaLoaiMonNavigation.TenLoaiMon == maLoai)) && (m.TrangThai == null || !loaiTru.Contains(m.TrangThai)))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<MonAn?> LayChiTietBanAsync(string id)
    {
        return await Db.Set<MonAn>()
            .Include(m => m.KmTheoSp)
                .ThenInclude(k => k.MaChuongTrinhNavigation)
            .Include(m => m.KmTheoSp)
                .ThenInclude(k => k.ChiTietHoaDon)
                    .ThenInclude(c => c.MaHoaDonNavigation)
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .Include(m => m.MaLoaiMonNavigation)
            .FirstOrDefaultAsync(m => m.MaMon == id);
    }

    public async Task<List<KmTheoLoai>> LayKmLoaiDangChayAsync(DateOnly today)
    {
        return await Db.Set<KmTheoLoai>()
            .Include(k => k.MaChuongTrinhNavigation)
            .Include(k => k.ChiTietHoaDon)
                .ThenInclude(c => c.MaHoaDonNavigation)
            .Where(k => k.MaChuongTrinhNavigation != null
                     && (k.MaVoucher == null || !k.MaVoucher.StartsWith("[DA_HUY]_"))
                     && ((k.PhanTramGiam.HasValue && k.PhanTramGiam > 0) || (k.TienGiam.HasValue && k.TienGiam > 0))
                     && (!k.SoLuongToiDa.HasValue || k.SoLuongToiDa <= 0 || k.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != TrangThaiHoaDon.Cancelled).Sum(c => c.SoLuong ?? 0) < k.SoLuongToiDa.Value)
                     && (k.MaChuongTrinhNavigation.NgayBatDau == null || k.MaChuongTrinhNavigation.NgayBatDau <= today)
                     && (k.MaChuongTrinhNavigation.NgayKetThuc == null || k.MaChuongTrinhNavigation.NgayKetThuc >= today))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Dictionary<string, (double DiemTrungBinh, int SoDanhGia)>> TomTatDiemAsync(IReadOnlyCollection<string> maMons)
    {
        var ds = maMons.Where(m => !string.IsNullOrEmpty(m)).Distinct().ToList();
        if (ds.Count == 0) return new Dictionary<string, (double, int)>();

        // Cùng điều kiện với danh sách đánh giá công khai của món (DanhGiaRepository.TheoMonAsync): đánh giá đang hiển thị, 1–5 sao
        var rows = await Db.Set<ChiTietDanhGia>()
            .Where(ct => ds.Contains(ct.MaMon) && ct.MaDanhGiaNavigation.TrangThai && ct.SoSao >= 1 && ct.SoSao <= 5)
            .GroupBy(ct => ct.MaMon)
            .Select(g => new { MaMon = g.Key, Diem = g.Average(ct => (double)ct.SoSao!.Value), SoLuot = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(r => r.MaMon, r => (Math.Round(r.Diem, 1), r.SoLuot));
    }

    // ── Quản trị ──
    public async Task<List<MonAn>> DanhSachQuanTriAsync()
    {
        return await Db.Set<MonAn>().OrderByDescending(m => m.MaMon)
            .Include(m => m.MaLoaiMonNavigation)
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<MonAn?> LayKemLoaiVaDinhLuongAsync(string id)
    {
        return await Db.Set<MonAn>()
            .Include(m => m.MaLoaiMonNavigation)
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .FirstOrDefaultAsync(m => m.MaMon == id);
    }

    public async Task<MonAn?> LayKemDinhLuongAsync(string id)
    {
        return await Db.Set<MonAn>()
            .Include(m => m.DinhLuong)
            .FirstOrDefaultAsync(m => m.MaMon == id);
    }

    public async Task<MonAn?> LayKemLichSuAsync(string id)
    {
        return await Db.Set<MonAn>()
            .Include(m => m.ChiTietHoaDon)
            .Include(m => m.DanhGia)
            .Include(m => m.KmTheoSp)
            .Include(m => m.DinhLuong)
            .Include(m => m.TuyChonCauHoi)
                .ThenInclude(t => t.CauTraLoi)
            .FirstOrDefaultAsync(m => m.MaMon == id);
    }

    public async Task<bool> TrungTenAsync(string tenMonNorm)
    {
        return await Db.Set<MonAn>()
            .AnyAsync(m => m.TenMon.Trim().ToLower() == tenMonNorm.ToLower());
    }

    public async Task<bool> TrungTenKhacAsync(string id, string tenMonNormPut)
    {
        return await Db.Set<MonAn>()
            .AnyAsync(m => m.MaMon != id && m.TenMon.Trim().ToLower() == tenMonNormPut.ToLower());
    }

    public async Task<List<NguyenLieuRutGonDuLieu>> LayNguyenLieuTheoMaAsync(List<string> dsMaNl)
    {
        return await Db.Set<NguyenLieu>().AsNoTracking()
            .Where(nl => dsMaNl.Contains(nl.MaNguyenLieu))
            .Select(nl => new NguyenLieuRutGonDuLieu { MaNguyenLieu = nl.MaNguyenLieu, TenNguyenLieu = nl.TenNguyenLieu, TrangThai = nl.TrangThai })
            .ToListAsync();
    }

    public async Task<List<MonAn>> LayMonKhacKemDinhLuongAsync(string? boQuaMaMon)
    {
        return await Db.Set<MonAn>()
            .Where(m => boQuaMaMon == null || m.MaMon != boQuaMaMon)
            .Include(m => m.DinhLuong)
            .AsNoTracking()
            .ToListAsync();
    }

    public void Them(MonAn monAn) => Db.Set<MonAn>().Add(monAn);
    public void GhiDe(MonAn monAn) => Db.Set<MonAn>().Update(monAn);
    public void Xoa(MonAn monAn) => Db.Set<MonAn>().Remove(monAn);
    public void ThemDinhLuong(DinhLuong dinhLuong) => Db.Set<DinhLuong>().Add(dinhLuong);
    public void XoaDinhLuong(IEnumerable<DinhLuong> dinhLuongs) => Db.Set<DinhLuong>().RemoveRange(dinhLuongs);
}
