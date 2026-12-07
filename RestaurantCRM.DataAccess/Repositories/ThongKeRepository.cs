using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class ThongKeRepository(RestaurantCrmContext db) : RepositoryBase(db), IThongKeRepository
{
    public async Task<List<DoanhThuNgayDuLieu>> DoanhThuTheoTrangThaiAsync(DateTime startDate, DateTime endDate, IReadOnlyCollection<string> trangThai)
    {
        var ds = trangThai.ToList();
        return await Db.Set<HoaDon>()
            .Where(d => (d.NgayHoanTat ?? d.NgayDat) >= startDate && (d.NgayHoanTat ?? d.NgayDat) < endDate
                        && ds.Contains(d.TrangThai!))
            .Select(d => new DoanhThuNgayDuLieu { Ngay = d.NgayHoanTat ?? d.NgayDat, TongThanhToan = d.TongThanhToan })
            .ToListAsync();
    }

    public async Task<List<MonDaBanDuLieu>> DongMonDaBanAsync(IReadOnlyCollection<string> trangThai)
    {
        var ds = trangThai.ToList();
        return await Db.Set<ChiTietHoaDon>()
            .Where(c => c.MaHoaDonNavigation != null
                        && ds.Contains(c.MaHoaDonNavigation.TrangThai!))
            .Select(c => new MonDaBanDuLieu { MaMon = c.MaMon, TenMon = c.MaMonNavigation != null ? c.MaMonNavigation.TenMon : "Không xác định", SoLuong = c.SoLuong })
            .ToListAsync();
    }

    // ── Dashboard ──
    public Task<int> DemMonAnAsync() => Db.Set<MonAn>().CountAsync();
    public Task<int> DemNhaCungCapAsync() => Db.Set<NhaCungCap>().CountAsync();

    public async Task<int> DemPhieuNhapTuAsync(DateTime startOfMonth)
    {
        return await Db.Set<PhieuNhapHang>()
            .CountAsync(p => p.NgayNhap >= startOfMonth);
    }

    public Task<int> DemNhanVienAsync() => Db.Set<NhanVien>().CountAsync();

    public async Task<List<double?>> TongThanhToanTheoTrangThaiAsync(DateTime startOfDay, DateTime endOfDay, IReadOnlyCollection<string> trangThai)
    {
        var ds = trangThai.ToList();
        return await Db.Set<HoaDon>()
            .Where(d => ds.Contains(d.TrangThai!)
                        && (d.NgayHoanTat ?? d.NgayDat) >= startOfDay
                        && (d.NgayHoanTat ?? d.NgayDat) < endOfDay)
            .Select(d => d.TongThanhToan)
            .ToListAsync();
    }

    public async Task<int> DemDonTheoTrangThaiAsync(IReadOnlyCollection<string> trangThai)
    {
        var ds = trangThai.ToList();
        return await Db.Set<HoaDon>()
            .CountAsync(d => ds.Contains(d.TrangThai!));
    }

    public Task<int> DemKhachHangAsync() => Db.Set<KhachHang>().CountAsync();
    public Task<bool> CoDanhGiaAsync() => Db.Set<DanhGia>().AnyAsync();
    public Task<double?> DiemDanhGiaTrungBinhAsync() => Db.Set<DanhGia>().AverageAsync(d => (double?)d.SoSao);
    public Task<int> DemDanhGiaAsync() => Db.Set<DanhGia>().CountAsync();

    public async Task<int> DemDanhGiaSuaSauPhanHoiAsync()
    {
        return await Db.Set<DanhGia>().CountAsync(d =>
            d.NgayCapNhat != null && d.TraLoiDanhGia.Any() &&
            d.NgayCapNhat > d.TraLoiDanhGia.Max(t => t.NgayGui));
    }

    public async Task<int> DemKhaoSatDangMoAsync()
    {
        // CSDL lưu 'Open' (CK_KHAO_SAT_trangThai); không tính bộ hồ sơ sở thích (luôn Open)
        return await Db.Set<KhaoSat>().ChiKhaoSatThuong()
            .CountAsync(k => k.TrangThai == "Open");
    }

    // ── Phân tích khách hàng ──
    public async Task<List<KhachHangNhanKhauDuLieu>> KhachHangNhanKhauAsync()
    {
        return await Db.Set<KhachHang>()
            .Select(k => new KhachHangNhanKhauDuLieu { MaKhachHang = k.MaKhachHang, NgaySinh = k.NgaySinh, GioiTinh = k.GioiTinh })
            .ToListAsync();
    }

    public async Task<List<HoaDon>> DonKemMonTheoTrangThaiAsync(IReadOnlyCollection<string> trangThai)
    {
        var ds = trangThai.ToList();
        return await Db.Set<HoaDon>()
            .Include(h => h.ChiTietHoaDon)
                .ThenInclude(c => c.MaMonNavigation)
                    .ThenInclude(m => m.MaLoaiMonNavigation)
            .Where(h => ds.Contains(h.TrangThai!))
            .AsNoTracking()
            .ToListAsync();
    }

    // ── Báo cáo quý ──
    public async Task<List<int>> NamCoHoaDonAsync()
    {
        return await Db.Set<HoaDon>()
            .Where(h => (h.NgayHoanTat ?? h.NgayDat).HasValue)
            .Select(h => (h.NgayHoanTat ?? h.NgayDat)!.Value.Year)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<HoaDon>> DonTheoTrangThaiTrongKhoangAsync(DateTime startDate, DateTime endDate, IReadOnlyCollection<string> trangThai)
    {
        var ds = trangThai.ToList();
        return await Db.Set<HoaDon>()
            .Include(h => h.MaKhachHangNavigation)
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
                        && ds.Contains(h.TrangThai!))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<KiemKeAmDuLieu>> KiemKeAmTrongNamAsync(DateTime startDate, DateTime endDate)
    {
        return await Db.Set<LichSuKho>()
            .Where(l => l.Loai == LoaiBienDongKho.KiemKe && l.SoLuong < 0
                        && l.ThoiGian >= startDate && l.ThoiGian < endDate)
            .Select(l => new KiemKeAmDuLieu { ThoiGian = l.ThoiGian, SoLuong = l.SoLuong, DonGia = l.DonGia })
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<DonHuyDuLieu>> DonTheoTrangThaiDatTrongKhoangAsync(DateTime startDate, DateTime endDate, IReadOnlyCollection<string> trangThai)
    {
        var ds = trangThai.ToList();
        return await Db.Set<HoaDon>()
            .Where(h => ds.Contains(h.TrangThai!)
                        && h.NgayDat >= startDate && h.NgayDat < endDate)
            .Select(h => new DonHuyDuLieu { MaHoaDon = h.MaHoaDon, NgayDat = h.NgayDat })
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<SoKhoDonHuyDuLieu>> SoKhoDonHuyAsync(List<string> dsMaDonHuy)
    {
        return await Db.Set<LichSuKho>()
            .Where(l => l.MaChungTu != null && dsMaDonHuy.Contains(l.MaChungTu)
                        && (l.Loai == LoaiBienDongKho.XuatBan || l.Loai == LoaiBienDongKho.HoanHuy))
            .Select(l => new SoKhoDonHuyDuLieu { MaChungTu = l.MaChungTu, MaNguyenLieu = l.MaNguyenLieu, Loai = l.Loai, SoLuong = l.SoLuong, DonGia = l.DonGia, ThoiGian = l.ThoiGian })
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<NhanVien>> NhanVienKemVaiTroAsync()
    {
        return await Db.Set<NhanVien>()
            .Include(nv => nv.MaVaiTroNavigation)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<MonAn>> MonAnKemLoaiAsync()
    {
        return await Db.Set<MonAn>()
            .Include(m => m.MaLoaiMonNavigation)
            .AsNoTracking()
            .ToListAsync();
    }
}
