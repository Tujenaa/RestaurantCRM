using RestaurantCRM.DataAccess.Helpers;
using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class KhachHangRepository(RestaurantCrmContext db) : RepositoryBase(db), IKhachHangRepository
{
    public async Task<List<KhachHangQuanTriDto>> DanhSachQuanTriAsync(string? search, string? trangThai, IReadOnlyCollection<string> trangThaiTinhChiTieu)
    {
        var dsTinh = trangThaiTinhChiTieu.ToList();
        var query = Db.Set<KhachHang>().AsQueryable();

        // Tìm kiếm theo quy tắc chung (không dấu, khớp đầu chữ) – xem TimKiemQueryable
        query = query.ApDungTimKiem(search, k => k.MaKhachHang, k => k.HoTen, k => k.SoDienThoai, k => k.Email);

        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            var tt = trangThai.Trim();
            query = query.Where(k => k.TrangThai == tt);
        }

        var khachHangs = await query
            .OrderByDescending(k => k.MaKhachHang)
            .Select(k => new KhachHangQuanTriDto
            {
                MaKhachHang = k.MaKhachHang,
                HoTen = k.HoTen,
                SoDienThoai = k.SoDienThoai,
                Email = k.Email,
                NgaySinh = k.NgaySinh,
                GioiTinh = k.GioiTinh,
                DiaChi = k.DiaChi,
                TrangThai = k.TrangThai,
                SoDonHang = k.HoaDon.Count(),
                TongChiTieu = k.HoaDon.Where(d => dsTinh.Contains(d.TrangThai!)).Sum(d => d.TongThanhToan) ?? 0
            })
            .ToListAsync();

        return khachHangs;
    }

    public async Task<List<KhachHangTraCuuItemDto>> TraCuuNhanhAsync(string? search, IReadOnlyCollection<string> trangThaiTinhChiTieu)
    {
        var dsTinh = trangThaiTinhChiTieu.ToList();
        var query = Db.Set<KhachHang>()
            .AsNoTracking()
            .Where(k => k.TrangThai == "Active");

        query = query.ApDungTimKiem(search, k => k.MaKhachHang, k => k.HoTen, k => k.SoDienThoai);

        return await query
            .OrderBy(k => k.HoTen)
            .ThenBy(k => k.MaKhachHang)
            .Select(k => new KhachHangTraCuuItemDto
            {
                MaKhachHang = k.MaKhachHang,
                HoTen = k.HoTen,
                SoDienThoai = k.SoDienThoai,
                SoDonHang = k.HoaDon.Count(),
                TongChiTieu = k.HoaDon.Where(d => dsTinh.Contains(d.TrangThai!)).Sum(d => d.TongThanhToan) ?? 0
            })
            .ToListAsync();
    }

    public async Task<KhachHangChiTietDuLieu?> LayChiTietQuanTriAsync(string id, IReadOnlyCollection<string> trangThaiTinhChiTieu)
    {
        var dsTinh = trangThaiTinhChiTieu.ToList();
        return await Db.Set<KhachHang>()
            .AsSplitQuery()
            .Where(k => k.MaKhachHang == id)
            .Select(k => new KhachHangChiTietDuLieu
            {
                MaKhachHang = k.MaKhachHang,
                HoTen = k.HoTen,
                SoDienThoai = k.SoDienThoai,
                Email = k.Email,
                NgaySinh = k.NgaySinh,
                GioiTinh = k.GioiTinh,
                DiaChi = k.DiaChi,
                TrangThai = k.TrangThai,
                SoDonHang = k.HoaDon.Count(),
                TongChiTieu = k.HoaDon.Where(d => dsTinh.Contains(d.TrangThai!)).Sum(d => d.TongThanhToan) ?? 0,
                SoDanhGia = k.DanhGia.Count(),
                // Không tính phiếu hồ sơ sở thích (không phải khảo sát)
                SoKhaoSatDaTraLoi = k.PhieuTraLoi.Count(p => !(p.MaKhaoSatNavigation != null && p.MaKhaoSatNavigation.LaSoThich)),
                // Mới nhất trước: ngày khách sửa gần nhất, chưa sửa thì ngày gửi
                LichSuDanhGia = k.DanhGia
                    .OrderByDescending(d => d.NgayCapNhat ?? d.NgayDanhGia)
                    .Select(d => new LichSuDanhGiaKhachDto
                    {
                        MaDanhGia = d.MaDanhGia,
                        MaMon = d.MaMon,
                        TenMon = d.MaMonNavigation != null ? d.MaMonNavigation.TenMon : null,
                        SoSao = d.SoSao,
                        NoiDung = d.NoiDung,
                        NgayDanhGia = d.NgayDanhGia,
                        NgayCapNhat = d.NgayCapNhat,
                        HienThi = d.TrangThai
                    })
                    .ToList(),
                LichSuKhaoSat = k.PhieuTraLoi
                    .Where(p => !(p.MaKhaoSatNavigation != null && p.MaKhaoSatNavigation.LaSoThich))
                    .OrderByDescending(p => p.NgayTraLoi)
                    .Select(p => new LichSuKhaoSatKhachDto
                    {
                        MaPhieuTraLoi = p.MaPhieuTraLoi,
                        MaKhaoSat = p.MaKhaoSat,
                        TenKhaoSat = p.MaKhaoSatNavigation != null ? p.MaKhaoSatNavigation.TieuDe : null,
                        NgayTraLoi = p.NgayTraLoi
                    })
                    .ToList(),
                LichSuHoaDon = k.HoaDon
                    .OrderByDescending(d => d.NgayDat)
                    .Select(d => new LichSuHoaDonKhachDto
                    {
                        MaHoaDon = d.MaHoaDon,
                        NgayDat = d.NgayDat,
                        TongTien = d.TongThanhToan,
                        TrangThai = d.TrangThai
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<MonDaMuaDuLieu>> LayMonDaMuaAsync(string id, IReadOnlyCollection<string> trangThaiDon)
    {
        var dsTrangThai = trangThaiDon.ToList();
        return await Db.Set<ChiTietHoaDon>()
            .Where(ct => ct.MaHoaDonNavigation != null
                && ct.MaHoaDonNavigation.MaKhachHang == id
                && dsTrangThai.Contains(ct.MaHoaDonNavigation.TrangThai!)
                && ct.SoLuong > 0
                && ct.MaMon != null)
            .Select(ct => new MonDaMuaDuLieu
            {
                MaHoaDon = ct.MaHoaDon,
                MaMon = ct.MaMon!,
                // Chỉ dùng tên lưu trên hóa đơn khi món không còn trong MON_AN
                TenMon = ct.MaMonNavigation != null ? ct.MaMonNavigation.TenMon : ct.TenMon,
                TenLoaiMon = ct.MaMonNavigation != null && ct.MaMonNavigation.MaLoaiMonNavigation != null
                    ? ct.MaMonNavigation.MaLoaiMonNavigation.TenLoaiMon : null,
                SoLuong = ct.SoLuong ?? 0,
                Ngay = ct.MaHoaDonNavigation!.NgayHoanTat ?? ct.MaHoaDonNavigation.NgayDat
            })
            .ToListAsync();
    }

    public async Task<int> DemDonTheoTrangThaiAsync(string id, IReadOnlyCollection<string> trangThaiDon)
    {
        var dsTrangThai = trangThaiDon.ToList();
        return await Db.Set<HoaDon>()
            .CountAsync(d => d.MaKhachHang == id && dsTrangThai.Contains(d.TrangThai!));
    }

    public async Task<List<string>> LayMaMonYeuThichAsync(string id)
    {
        return await Db.Set<CauTraLoi>()
            .Where(c => c.MaPhieuTraLoiNavigation != null
                && c.MaPhieuTraLoiNavigation.MaKhachHang == id
                && c.MaPhieuTraLoiNavigation.MaKhaoSatNavigation != null
                && c.MaPhieuTraLoiNavigation.MaKhaoSatNavigation.LaSoThich
                && c.MaTuyChonNavigation != null && c.MaTuyChonNavigation.MaMon != null)
            .Select(c => c.MaTuyChonNavigation!.MaMon!)
            .ToListAsync();
    }

    public async Task<PhieuTraLoi?> LayPhieuSoThichAsync(string id)
    {
        return await Db.Set<PhieuTraLoi>()
            .Include(p => p.CauTraLoi).ThenInclude(c => c.MaCauHoiNavigation)
            .Include(p => p.CauTraLoi).ThenInclude(c => c.MaTuyChonNavigation!).ThenInclude(t => t.MaMonNavigation)
            .FirstOrDefaultAsync(p => p.MaKhachHang == id && p.MaKhaoSatNavigation != null && p.MaKhaoSatNavigation.LaSoThich);
    }

    public Task<bool> TonTaiAsync(string id) => Db.Set<KhachHang>().AnyAsync(k => k.MaKhachHang == id);

    public ValueTask<KhachHang?> TimAsync(string id) => Db.Set<KhachHang>().FindAsync(id);

    public async Task<KhachHang?> LayKhongTheoDoiAsync(string id)
    {
        return await Db.Set<KhachHang>()
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.MaKhachHang == id);
    }

    public async Task<KhachHang?> LayKemDuLieuLienQuanAsync(string id)
    {
        return await Db.Set<KhachHang>()
            .Include(k => k.HoaDon)
            .Include(k => k.DanhGia)
            .Include(k => k.PhieuTraLoi)
            .Include(k => k.DoiTuongKhaoSat)
            .FirstOrDefaultAsync(k => k.MaKhachHang == id);
    }

    public async Task<KhachHang?> LayTheoLienHeAsync(LoginRequest request)
    {
        return await Db.Set<KhachHang>().FirstOrDefaultAsync(k =>
            (k.Email == request.EmailOrPhone || k.SoDienThoai == request.EmailOrPhone));
    }

    public Task<KhachHang?> LayTheoSoDienThoaiAsync(string sdt)
    {
        return Db.Set<KhachHang>().AsNoTracking().FirstOrDefaultAsync(k => k.SoDienThoai == sdt);
    }

    public async Task<(bool TonTai, string? TrangThai)> LayTrangThaiAsync(string? maKhachHang)
    {
        var kh = await Db.Set<KhachHang>()
            .Where(k => k.MaKhachHang == maKhachHang)
            .Select(k => new { k.TrangThai })
            .FirstOrDefaultAsync();
        return kh == null ? (false, null) : (true, kh.TrangThai);
    }

    public Task<bool> TrungEmailAsync(string email) => Db.Set<KhachHang>().AnyAsync(k => k.Email == email);
    public Task<bool> TrungSdtAsync(string sdt) => Db.Set<KhachHang>().AnyAsync(k => k.SoDienThoai == sdt);
    public Task<bool> TrungEmailKhacAsync(string email, string id) => Db.Set<KhachHang>().AnyAsync(k => k.Email == email && k.MaKhachHang != id);
    public Task<bool> TrungSdtKhacAsync(string sdt, string id) => Db.Set<KhachHang>().AnyAsync(k => k.SoDienThoai == sdt && k.MaKhachHang != id);
    public Task<bool> TrungSoDienThoaiKhacAsync(string soDienThoai, string id) => Db.Set<KhachHang>().AnyAsync(k => k.SoDienThoai == soDienThoai && k.MaKhachHang != id);
    public Task<bool> TrungMaAsync(KhachHang khachHang) => Db.Set<KhachHang>().AnyAsync(k => k.MaKhachHang == khachHang.MaKhachHang);

    public void Them(KhachHang khachHang) => Db.Set<KhachHang>().Add(khachHang);
    public void Xoa(KhachHang khachHang) => Db.Set<KhachHang>().Remove(khachHang);
}
