using RestaurantCRM.BusinessLogic.Common;
using Microsoft.EntityFrameworkCore;
using RestaurantCRM.Shared;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class HoaDonRepository(RestaurantCrmContext db) : RepositoryBase(db), IHoaDonRepository
{
    
    public async Task<List<MonAn>> LayMonDeLapDonAsync(List<string> maMons)
    {
        return await Db.Set<MonAn>()
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .Where(m => maMons.Contains(m.MaMon))
            .ToListAsync();
    }

    public async Task<Dictionary<string, decimal>> LayTonTheoMaAsync(List<string> dsMaNl)
    {
        return await Db.Set<NguyenLieu>().AsNoTracking()
            .Where(nl => dsMaNl.Contains(nl.MaNguyenLieu))
            .ToDictionaryAsync(nl => nl.MaNguyenLieu, nl => nl.SoLuongTon ?? 0, StringComparer.OrdinalIgnoreCase);
    }

    public async Task<HoaDon?> LayDonCuaKhachKemThanhToanAsync(string id, string? maKhachHang)
    {
        return await Db.Set<HoaDon>()
            .Include(d => d.ThanhToan)
            .FirstOrDefaultAsync(d => d.MaHoaDon == id && d.MaKhachHang == maKhachHang);
    }

    public async Task<List<HoaDon>> LichSuChiTietCuaKhachAsync(string maKhachHang, IReadOnlyCollection<string>? trangThai,
        IReadOnlyCollection<string>? trangThaiLoaiTru, DateTime? tuNgay)
    {
        var query = Db.Set<HoaDon>().Where(d => d.MaKhachHang == maKhachHang);
        if (trangThai != null)
        {
            var ds = trangThai.ToList();
            query = query.Where(d => ds.Contains(d.TrangThai!));
        }
        if (trangThaiLoaiTru != null)
        {
            var loaiTru = trangThaiLoaiTru.ToList();
            query = query.Where(d => !loaiTru.Contains(d.TrangThai!));
        }
        if (tuNgay.HasValue)
        {
            var tu = tuNgay.Value;
            query = query.Where(d => d.NgayDat >= tu);
        }
        return await query
            .Include(d => d.ChiTietHoaDon)
                .ThenInclude(c => c.MaMonNavigation)
            .Include(d => d.ThanhToan)
            .OrderByDescending(d => d.NgayDat)
            .AsSplitQuery()
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<HoaDon?> LayChiTietKhongTheoDoiAsync(string id)
    {
        return await Db.Set<HoaDon>()
            .Include(d => d.ChiTietHoaDon)
                .ThenInclude(c => c.MaMonNavigation)
            .Include(d => d.ThanhToan)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.MaHoaDon == id);
    }

    public async Task<string?> KhoaVaDocTrangThaiAsync(string maHoaDon)
    {
        int rows = await Db.Set<HoaDon>()
            .Where(h => h.MaHoaDon == maHoaDon)
            .ExecuteUpdateAsync(u => u.SetProperty(h => h.TrangThai, h => h.TrangThai));
        if (rows == 0) return null;

        return await Db.Set<HoaDon>().AsNoTracking()
            .Where(h => h.MaHoaDon == maHoaDon)
            .Select(h => h.TrangThai ?? TrangThaiHoaDon.Pending)
            .FirstAsync();
    }

    // ── Quản trị ──
    public async Task<List<HoaDonQuanTriDto>> DanhSachQuanTriAsync()
    {
        return await Db.Set<HoaDon>()
            .Include(d => d.MaKhachHangNavigation)
            .Include(d => d.MaNhanVienNavigation)
            .Include(d => d.ThanhToan)
            .OrderByDescending(d => d.NgayDat)
            .AsNoTracking()
            .Select(d => new HoaDonQuanTriDto
            {
                MaHoaDon = d.MaHoaDon,
                NgayDat = d.NgayDat,
                MaKhachHang = d.MaKhachHang,
                TenKhachHang = d.MaKhachHangNavigation != null ? d.MaKhachHangNavigation.HoTen : (!string.IsNullOrEmpty(d.TenKhachHang) ? d.TenKhachHang : "Khách vãng lai"),
                SoDienThoai = d.MaKhachHangNavigation != null ? (d.MaKhachHangNavigation.SoDienThoai ?? "") : (d.SoDienThoai ?? ""),
                DiaChiGiao = d.DiaChiGiao ?? "",
                TrangThai = d.TrangThai,
                TongTienHang = d.TongTienHang,
                TongThanhToan = d.TongThanhToan,
                MaNhanVien = d.MaNhanVien,
                TenNhanVien = d.MaNhanVienNavigation != null ? d.MaNhanVienNavigation.HoTen : null,
                PhuongThucThanhToan = d.ThanhToan.OrderByDescending(t => t.NgayThanhToan).Select(t => t.PhuongThuc).FirstOrDefault() ?? "Tiền mặt (Tại quầy)"
            })
            .ToListAsync();
    }

    public async Task<HoaDon?> LayChiTietQuanTriAsync(string id)
    {
        return await Db.Set<HoaDon>()
            .Include(d => d.MaKhachHangNavigation)
            .Include(d => d.MaNhanVienNavigation)
            .Include(d => d.MaKMDonHangNavigation)
                .ThenInclude(v => v.MaChuongTrinhNavigation)
            .Include(d => d.ThanhToan)
            .Include(d => d.ChiTietHoaDon)
                .ThenInclude(c => c.MaMonNavigation)
            .Include(d => d.ChiTietHoaDon)
                .ThenInclude(c => c.MaKmspNavigation)
                    .ThenInclude(k => k!.MaChuongTrinhNavigation)
            .Include(d => d.ChiTietHoaDon)
                .ThenInclude(c => c.MaKmLoaiNavigation)
                    .ThenInclude(k => k!.MaChuongTrinhNavigation)
            .Include(d => d.ChiTietHoaDon)
                .ThenInclude(c => c.MaKmLoaiNavigation)
                    .ThenInclude(k => k!.MaLoaiMonNavigation)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.MaHoaDon == id);
    }

    public async Task<List<LichSuTrangThaiDto>> LichSuTrangThaiAsync(string id)
    {
        return await Db.Set<LichSuTrangThai>()
            .Where(l => l.MaHoaDon == id)
            .OrderByDescending(l => l.ThoiGian)
            .Select(l => new LichSuTrangThaiDto
            {
                MaLichSu = l.MaLichSu,
                TrangThai = l.TrangThai,
                ThoiGian = l.ThoiGian,
                GhiChu = l.GhiChu
            })
            .ToListAsync();
    }
/// SỬA ĐƠN HÀNG 8
    public async Task<HoaDon?> LayKemThanhToanAsync(string id)
    {
        return await Db.Set<HoaDon>()
            .Include(d => d.ThanhToan)
            .FirstOrDefaultAsync(d => d.MaHoaDon == id);
    }

    public Task NapNhanVienAsync(HoaDon hoaDon) =>
        Db.Entry(hoaDon).Reference(h => h.MaNhanVienNavigation).LoadAsync();
/// THÊM ĐƠN HÀNG 8
    public void Them(HoaDon hoaDon) => Db.Set<HoaDon>().Add(hoaDon);
    public void ThemChiTiet(ChiTietHoaDon chiTiet) => Db.Set<ChiTietHoaDon>().Add(chiTiet);
    public void ThemThanhToan(ThanhToan thanhToan) => Db.Set<ThanhToan>().Add(thanhToan);
    public void ThemLichSu(LichSuTrangThai lichSu) => Db.Set<LichSuTrangThai>().Add(lichSu);
}
