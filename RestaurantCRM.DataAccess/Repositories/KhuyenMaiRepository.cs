using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class KhuyenMaiRepository(RestaurantCrmContext db) : RepositoryBase(db), IKhuyenMaiRepository
{
    // ── Voucher công khai (Web) ──
    public async Task<List<VoucherCongKhaiDto>> VoucherDonCongKhaiAsync(DateOnly today)
    {
        return await Db.Set<KmTheoDonHang>()
            .Include(v => v.MaChuongTrinhNavigation)
            .Include(v => v.HoaDon)
            .Where(v => v.MaChuongTrinhNavigation != null

                     && (v.MaVoucher == null || !v.MaVoucher.StartsWith("[DA_HUY]_"))
                     && ((v.PhanTramGiam.HasValue && v.PhanTramGiam > 0) || (v.TienGiam.HasValue && v.TienGiam > 0))
                     && (!v.SoLuongToiDa.HasValue || v.SoLuongToiDa <= 0 || v.HoaDon.Count(h => h.TrangThai != "Cancelled") < v.SoLuongToiDa.Value)
                     && (v.MaChuongTrinhNavigation.NgayBatDau == null || v.MaChuongTrinhNavigation.NgayBatDau <= today)
                     && (v.MaChuongTrinhNavigation.NgayKetThuc == null || v.MaChuongTrinhNavigation.NgayKetThuc >= today))
            .Select(v => new VoucherCongKhaiDto
            {
                MaKmvoucher = v.MaKMDonHang,
                MaVoucher = v.MaVoucher,
                TenChuongTrinh = v.MaChuongTrinhNavigation!.TenChuongTrinh,
                PhanTramGiam = v.PhanTramGiam,
                TienGiam = v.TienGiam,
                GiaTriDonToiThieu = v.GiaTriDonToiThieu,
                GiamToiDa = v.GiamToiDa,
                PhamViApDung = "TOAN_DON",
                MaLoaiMon = (string?)null,
                TenLoaiMon = (string?)null,
                MaMon = (string?)null,
                TenMon = (string?)null,
                SoLuongToiDa = v.SoLuongToiDa,
                NgayBatDau = v.MaChuongTrinhNavigation.NgayBatDau,
                NgayKetThuc = v.MaChuongTrinhNavigation.NgayKetThuc,
                MaChuongTrinh = v.MaChuongTrinh,
                TrangThai = "Đang áp dụng",
                HinhThuc = v.PhanTramGiam.HasValue ? "Giảm " + v.PhanTramGiam.Value + "%" : "Giảm " + (v.TienGiam ?? 0) + " đ"
            })
            .ToListAsync();
    }

    public async Task<List<VoucherCongKhaiDto>> VoucherLoaiCongKhaiAsync(DateOnly today)
    {
        return await Db.Set<KmTheoLoai>()
            .Include(v => v.MaChuongTrinhNavigation)
            .Include(v => v.MaLoaiMonNavigation)
            .Include(v => v.ChiTietHoaDon)
            .Where(v => v.MaChuongTrinhNavigation != null

                     && (v.MaVoucher == null || !v.MaVoucher.StartsWith("[DA_HUY]_"))
                     && ((v.PhanTramGiam.HasValue && v.PhanTramGiam > 0) || (v.TienGiam.HasValue && v.TienGiam > 0))
                     && (!v.SoLuongToiDa.HasValue || v.SoLuongToiDa <= 0 || v.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0) < v.SoLuongToiDa.Value)
                     && (v.MaChuongTrinhNavigation.NgayBatDau == null || v.MaChuongTrinhNavigation.NgayBatDau <= today)
                     && (v.MaChuongTrinhNavigation.NgayKetThuc == null || v.MaChuongTrinhNavigation.NgayKetThuc >= today))
            .Select(v => new VoucherCongKhaiDto
            {
                MaKmvoucher = v.MaKMLoai,
                MaVoucher = v.MaVoucher,
                TenChuongTrinh = v.MaChuongTrinhNavigation.TenChuongTrinh,
                PhanTramGiam = v.PhanTramGiam,
                TienGiam = v.TienGiam,
                GiaTriDonToiThieu = v.GiaTriDonToiThieu,
                GiamToiDa = v.GiamToiDa,
                PhamViApDung = "THEO_LOAI",
                MaLoaiMon = v.MaLoaiMon,
                TenLoaiMon = v.MaLoaiMonNavigation != null ? v.MaLoaiMonNavigation.TenLoaiMon : null,
                MaMon = (string?)null,
                TenMon = (string?)null,
                SoLuongToiDa = v.SoLuongToiDa,
                NgayBatDau = v.MaChuongTrinhNavigation.NgayBatDau,
                NgayKetThuc = v.MaChuongTrinhNavigation.NgayKetThuc,
                MaChuongTrinh = v.MaChuongTrinh,
                TrangThai = "Đang áp dụng",
                HinhThuc = v.PhanTramGiam.HasValue ? "Giảm " + v.PhanTramGiam.Value + "%" : "Giảm " + (v.TienGiam ?? 0) + " đ"
            })
            .ToListAsync();
    }

    public async Task<List<VoucherCongKhaiDto>> VoucherMonCongKhaiAsync(DateOnly today)
    {
        return await Db.Set<KmTheoSp>()
            .Include(v => v.MaChuongTrinhNavigation)
            .Include(v => v.MaMonNavigation)
            .Include(v => v.ChiTietHoaDon)
            .Where(v => v.MaChuongTrinhNavigation != null
                     && !string.IsNullOrEmpty(v.MaVoucher)

                     && !v.MaVoucher.StartsWith("[DA_HUY]_")
                     && ((v.PhanTramGiam.HasValue && v.PhanTramGiam > 0) || (v.TienGiam.HasValue && v.TienGiam > 0))
                     && (!v.SoLuongToiDa.HasValue || v.SoLuongToiDa <= 0 || v.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0) < v.SoLuongToiDa.Value)
                     && (v.MaChuongTrinhNavigation.NgayBatDau == null || v.MaChuongTrinhNavigation.NgayBatDau <= today)
                     && (v.MaChuongTrinhNavigation.NgayKetThuc == null || v.MaChuongTrinhNavigation.NgayKetThuc >= today))
            .Select(v => new VoucherCongKhaiDto
            {
                MaKmvoucher = v.MaKmsp,
                MaVoucher = v.MaVoucher,
                TenChuongTrinh = v.MaChuongTrinhNavigation.TenChuongTrinh,
                PhanTramGiam = v.PhanTramGiam,
                TienGiam = v.TienGiam,
                GiaTriDonToiThieu = (double?)null,
                GiamToiDa = v.GiamToiDa,
                PhamViApDung = "THEO_MON",
                MaLoaiMon = (string?)null,
                TenLoaiMon = (string?)null,
                MaMon = v.MaMon,
                TenMon = v.MaMonNavigation != null ? v.MaMonNavigation.TenMon : null,
                SoLuongToiDa = v.SoLuongToiDa,
                NgayBatDau = v.MaChuongTrinhNavigation.NgayBatDau,
                NgayKetThuc = v.MaChuongTrinhNavigation.NgayKetThuc,
                MaChuongTrinh = v.MaChuongTrinh,
                TrangThai = "Đang áp dụng",
                HinhThuc = v.PhanTramGiam.HasValue ? "Giảm " + v.PhanTramGiam.Value + "%" : "Giảm " + (v.TienGiam ?? 0) + " đ"
            })
            .ToListAsync();
    }

    public async Task<KmTheoDonHang?> LayVoucherDonTheoMaAsync(string searchCode)
    {
        return await Db.Set<KmTheoDonHang>()
            .Include(v => v.MaChuongTrinhNavigation)
            .FirstOrDefaultAsync(v => v.MaVoucher == searchCode || v.MaKMDonHang == searchCode);
    }

    public async Task<int> DemDonDungVoucherAsync(string maKmDon)
    {
        return await Db.Set<HoaDon>()
            .CountAsync(h => h.MaKMDonHang == maKmDon && h.TrangThai != "Cancelled");
    }

    public Task<bool> KhachDaDungVoucherDonAsync(string maKmDon, string maKhachHang) =>
        Db.Set<HoaDon>().AnyAsync(h => h.MaKMDonHang == maKmDon && h.MaKhachHang == maKhachHang && h.TrangThai != "Cancelled");

    public async Task<KmTheoLoai?> LayVoucherLoaiTheoMaAsync(string searchCode)
    {
        return await Db.Set<KmTheoLoai>()
            .Include(v => v.MaChuongTrinhNavigation)
            .Include(v => v.MaLoaiMonNavigation)
            .FirstOrDefaultAsync(v => v.MaVoucher == searchCode || v.MaKMLoai == searchCode);
    }

    public async Task<int> DemSuatDungKmLoaiAsync(string maKmLoai)
    {
        return await Db.Set<ChiTietHoaDon>()
            .Where(c => c.MaKmLoai == maKmLoai && c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled")
            .SumAsync(c => c.SoLuong ?? 0);
    }

    public async Task<KmTheoSp?> LayVoucherMonTheoMaAsync(string searchCode)
    {
        return await Db.Set<KmTheoSp>()
            .Include(v => v.MaChuongTrinhNavigation)
            .Include(v => v.MaMonNavigation)
            .FirstOrDefaultAsync(v => v.MaVoucher == searchCode || v.MaKmsp == searchCode);
    }

    public async Task<int> DemSuatDungKmSpAsync(string maKmSp)
    {
        return await Db.Set<ChiTietHoaDon>()
            .Where(c => c.MaKmsp == maKmSp && c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled")
            .SumAsync(c => c.SoLuong ?? 0);
    }

    // ── Khi lập đơn / tính tiền giỏ hàng ──
    public async Task<List<string>> LayMaKmSpCanKhoaAsync(List<string?> dsMaMon)
    {
        return await Db.Set<KmTheoSp>()
            .Where(c => c.MaMon != null && dsMaMon.Contains(c.MaMon)
                     && (c.MaVoucher == null || !c.MaVoucher.StartsWith("[DA_HUY]_")))
            .OrderBy(c => c.MaKmsp)
            .Select(c => c.MaKmsp)
            .ToListAsync();
    }

    public async Task KhoaQuyKmSpAsync(List<string> spIdsToLock)
    {
        foreach (var maKmsp in spIdsToLock)
        {
            await Db.Set<KmTheoSp>()
                .Where(c => c.MaKmsp == maKmsp)
                .ExecuteUpdateAsync(u => u.SetProperty(c => c.SoLuongToiDa, c => c.SoLuongToiDa));
        }
    }

    public async Task<List<string>> LayMaKmLoaiCanKhoaAsync(List<string> dsMaLoai)
    {
        return await Db.Set<KmTheoLoai>()
            .Where(c => dsMaLoai.Contains(c.MaLoaiMon)
                     && (c.MaVoucher == null || !c.MaVoucher.StartsWith("[DA_HUY]_")))
            .OrderBy(c => c.MaKMLoai)
            .Select(c => c.MaKMLoai)
            .ToListAsync();
    }

    public async Task KhoaQuyKmLoaiAsync(List<string> loaiIdsToLock)
    {
        foreach (var maKmLoai in loaiIdsToLock)
        {
            await Db.Set<KmTheoLoai>()
                .Where(c => c.MaKMLoai == maKmLoai)
                .ExecuteUpdateAsync(u => u.SetProperty(c => c.SoLuongToiDa, c => c.SoLuongToiDa));
        }
    }

    public async Task<List<KmTheoSp>> LayKmSpHieuLucAsync(DateOnly today)
    {
        return await Db.Set<KmTheoSp>()
            .Include(c => c.MaChuongTrinhNavigation)
            .Include(c => c.ChiTietHoaDon)
                .ThenInclude(ct => ct.MaHoaDonNavigation)
            .Where(c => c.MaChuongTrinhNavigation != null
                     && (c.MaVoucher == null || !c.MaVoucher.StartsWith("[DA_HUY]_"))
                     && ((c.PhanTramGiam.HasValue && c.PhanTramGiam > 0) || (c.TienGiam.HasValue && c.TienGiam > 0))
                     && (c.MaChuongTrinhNavigation.NgayBatDau == null || c.MaChuongTrinhNavigation.NgayBatDau <= today)
                     && (c.MaChuongTrinhNavigation.NgayKetThuc == null || c.MaChuongTrinhNavigation.NgayKetThuc >= today))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<KmTheoLoai>> LayKmLoaiHieuLucAsync(DateOnly today)
    {
        return await Db.Set<KmTheoLoai>()
            .Include(c => c.MaChuongTrinhNavigation)
            .Include(c => c.ChiTietHoaDon)
                .ThenInclude(ct => ct.MaHoaDonNavigation)
            .Where(c => c.MaChuongTrinhNavigation != null
                     && (c.MaVoucher == null || !c.MaVoucher.StartsWith("[DA_HUY]_"))
                     && ((c.PhanTramGiam.HasValue && c.PhanTramGiam > 0) || (c.TienGiam.HasValue && c.TienGiam > 0))
                     && (c.MaChuongTrinhNavigation.NgayBatDau == null || c.MaChuongTrinhNavigation.NgayBatDau <= today)
                     && (c.MaChuongTrinhNavigation.NgayKetThuc == null || c.MaChuongTrinhNavigation.NgayKetThuc >= today))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<KmTheoDonHang?> LayVoucherDonKhongTheoDoiAsync(string code)
    {
        return await Db.Set<KmTheoDonHang>().AsNoTracking()
            .Include(v => v.MaChuongTrinhNavigation)
            .FirstOrDefaultAsync(v => v.MaVoucher == code || v.MaKMDonHang == code);
    }

    public async Task<KmTheoDonHang?> LayVoucherDonAsync(string code)
    {
        return await Db.Set<KmTheoDonHang>()
            .Include(v => v.MaChuongTrinhNavigation)
            .FirstOrDefaultAsync(v => v.MaVoucher == code || v.MaKMDonHang == code);
    }

    public async Task<bool> LaMaTang1Async(string code)
    {
        return await Db.Set<KmTheoLoai>().AsNoTracking()
            .AnyAsync(v => v.MaVoucher == code || (v.MaKMLoai == code && v.MaVoucher != null && v.MaVoucher != ""))
            || await Db.Set<KmTheoSp>().AsNoTracking()
            .AnyAsync(v => v.MaVoucher == code || (v.MaKmsp == code && v.MaVoucher != null && v.MaVoucher != ""));
    }

    public async Task KhoaVoucherDonAsync(string maKm)
    {
        await Db.Set<KmTheoDonHang>()
            .Where(v => v.MaKMDonHang == maKm)
            .ExecuteUpdateAsync(u => u.SetProperty(v => v.SoLuongToiDa, v => v.SoLuongToiDa));
    }

    public Task<int> DemDonDungVoucherKhiLapDonAsync(string maKm) =>
        Db.Set<HoaDon>().CountAsync(h => h.MaKMDonHang == maKm && h.TrangThai != "Cancelled");

    // ── Quản trị chương trình ──
    public async Task<List<ChuongTrinhKhuyenMaiDto>> DanhSachChuongTrinhAsync(DateOnly today)
    {
        return await Db.Set<ChuongTrinhKhuyenMai>()
            .Include(k => k.KmTheoDonHang)
            .Include(k => k.KmTheoLoai)
            .Include(k => k.KmTheoSp)
            .OrderByDescending(k => k.NgayBatDau)
            .Select(k => new ChuongTrinhKhuyenMaiDto
            {
                MaChuongTrinh = k.MaChuongTrinh,
                TenChuongTrinh = k.TenChuongTrinh,
                NgayBatDau = k.NgayBatDau,
                NgayKetThuc = k.NgayKetThuc,
                TrangThai = (k.NgayKetThuc != null && today > k.NgayKetThuc) ? "Đã kết thúc" :
                            (k.NgayBatDau != null && today < k.NgayBatDau) ? "Chưa diễn ra" : "Đang áp dụng",
                SoLuongVoucher = k.KmTheoDonHang.Count
                               + k.KmTheoLoai.Count(l => !string.IsNullOrEmpty(l.MaVoucher))
                               + k.KmTheoSp.Count(s => !string.IsNullOrEmpty(s.MaVoucher))
            })
            .ToListAsync();
    }

    public ValueTask<ChuongTrinhKhuyenMai?> TimChuongTrinhAsync(string id) => Db.Set<ChuongTrinhKhuyenMai>().FindAsync(id);

    public async Task<ChuongTrinhKhuyenMai?> LayChuongTrinhKemVoucherAsync(string id)
    {
        return await Db.Set<ChuongTrinhKhuyenMai>()
            .Include(k => k.KmTheoDonHang).ThenInclude(v => v.HoaDon)
            .Include(k => k.KmTheoLoai).ThenInclude(l => l.ChiTietHoaDon)
            .Include(k => k.KmTheoSp).ThenInclude(sp => sp.ChiTietHoaDon)
            .FirstOrDefaultAsync(k => k.MaChuongTrinh == id);
    }

    // ── Quản trị voucher ──
    public async Task<List<VoucherThoDuLieu>> VoucherDonQuanTriAsync()
    {
        var rawDon = await Db.Set<KmTheoDonHang>()
            .Include(v => v.MaChuongTrinhNavigation)
            .Include(v => v.HoaDon)
            .OrderByDescending(v => v.MaKMDonHang)
            .Select(v => new
            {
                MaKmvoucher = v.MaKMDonHang,
                v.MaVoucher,
                v.MaChuongTrinh,
                TenChuongTrinh = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.TenChuongTrinh : "",
                NgayBatDau = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayBatDau : null,
                NgayKetThuc = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayKetThuc : null,
                SoLuongDaDung = v.HoaDon.Count(h => h.TrangThai != "Cancelled"),
                SoLuongToiDa = v.SoLuongToiDa,
                IsDeleted = v.MaVoucher != null && v.MaVoucher.StartsWith("[DA_HUY]_"),
                v.PhanTramGiam,
                v.TienGiam,
                v.GiaTriDonToiThieu,
                v.GiamToiDa
            })
            .ToListAsync();

        return rawDon.Select(v => new VoucherThoDuLieu
        {
            MaKmvoucher = v.MaKmvoucher,
            MaVoucher = v.MaVoucher,
            MaChuongTrinh = v.MaChuongTrinh,
            TenChuongTrinh = v.TenChuongTrinh,
            NgayBatDau = v.NgayBatDau,
            NgayKetThuc = v.NgayKetThuc,
            SoLuongDaDung = v.SoLuongDaDung,
            SoLuongToiDa = v.SoLuongToiDa,
            IsDeleted = v.IsDeleted,
            PhanTramGiam = v.PhanTramGiam,
            TienGiam = v.TienGiam,
            GiaTriDonToiThieu = v.GiaTriDonToiThieu,
            GiamToiDa = v.GiamToiDa
        }).ToList();
    }

    public async Task<List<VoucherThoDuLieu>> VoucherLoaiQuanTriAsync()
    {
        var rawLoai = await Db.Set<KmTheoLoai>()
            .Include(v => v.MaChuongTrinhNavigation)
            .Include(v => v.MaLoaiMonNavigation)
            .Include(v => v.ChiTietHoaDon)
            .OrderByDescending(v => v.MaKMLoai)
            .Select(v => new
            {
                MaKmvoucher = v.MaKMLoai,
                v.MaVoucher,
                v.MaChuongTrinh,
                TenChuongTrinh = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.TenChuongTrinh : "",
                NgayBatDau = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayBatDau : null,
                NgayKetThuc = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayKetThuc : null,
                SoLuongDaDung = v.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0),
                SoLuongToiDa = v.SoLuongToiDa,
                IsDeleted = v.MaVoucher != null && v.MaVoucher.StartsWith("[DA_HUY]_"),
                v.PhanTramGiam,
                v.TienGiam,
                v.GiaTriDonToiThieu,
                v.GiamToiDa,
                v.MaLoaiMon,
                TenLoaiMon = v.MaLoaiMonNavigation != null ? v.MaLoaiMonNavigation.TenLoaiMon : null
            })
            .ToListAsync();

        return rawLoai.Select(v => new VoucherThoDuLieu
        {
            MaKmvoucher = v.MaKmvoucher,
            MaVoucher = v.MaVoucher,
            MaChuongTrinh = v.MaChuongTrinh,
            TenChuongTrinh = v.TenChuongTrinh,
            NgayBatDau = v.NgayBatDau,
            NgayKetThuc = v.NgayKetThuc,
            SoLuongDaDung = v.SoLuongDaDung,
            SoLuongToiDa = v.SoLuongToiDa,
            IsDeleted = v.IsDeleted,
            PhanTramGiam = v.PhanTramGiam,
            TienGiam = v.TienGiam,
            GiaTriDonToiThieu = v.GiaTriDonToiThieu,
            GiamToiDa = v.GiamToiDa,
            MaLoaiMon = v.MaLoaiMon,
            TenLoaiMon = v.TenLoaiMon
        }).ToList();
    }

    public async Task<List<VoucherThoDuLieu>> VoucherMonQuanTriAsync()
    {
        var rawMon = await Db.Set<KmTheoSp>()
            .Include(v => v.MaChuongTrinhNavigation)
            .Include(v => v.MaMonNavigation)
            .Include(v => v.ChiTietHoaDon)
            .Where(v => !string.IsNullOrEmpty(v.MaVoucher))
            .OrderByDescending(v => v.MaKmsp)
            .Select(v => new
            {
                MaKmvoucher = v.MaKmsp,
                v.MaVoucher,
                v.MaChuongTrinh,
                TenChuongTrinh = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.TenChuongTrinh : "",
                NgayBatDau = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayBatDau : null,
                NgayKetThuc = v.MaChuongTrinhNavigation != null ? v.MaChuongTrinhNavigation.NgayKetThuc : null,
                SoLuongDaDung = v.ChiTietHoaDon.Where(c => c.MaHoaDonNavigation != null && c.MaHoaDonNavigation.TrangThai != "Cancelled").Sum(c => c.SoLuong ?? 0),
                SoLuongToiDa = v.SoLuongToiDa,
                IsDeleted = v.MaVoucher != null && v.MaVoucher.StartsWith("[DA_HUY]_"),
                v.PhanTramGiam,
                v.TienGiam,
                v.GiamToiDa,
                v.MaMon,
                TenMon = v.MaMonNavigation != null ? v.MaMonNavigation.TenMon : null
            })
            .ToListAsync();

        return rawMon.Select(v => new VoucherThoDuLieu
        {
            MaKmvoucher = v.MaKmvoucher,
            MaVoucher = v.MaVoucher,
            MaChuongTrinh = v.MaChuongTrinh,
            TenChuongTrinh = v.TenChuongTrinh,
            NgayBatDau = v.NgayBatDau,
            NgayKetThuc = v.NgayKetThuc,
            SoLuongDaDung = v.SoLuongDaDung,
            SoLuongToiDa = v.SoLuongToiDa,
            IsDeleted = v.IsDeleted,
            PhanTramGiam = v.PhanTramGiam,
            TienGiam = v.TienGiam,
            GiamToiDa = v.GiamToiDa,
            MaMon = v.MaMon,
            TenMon = v.TenMon
        }).ToList();
    }

    public Task<bool> CoVoucherDonMaAsync(string maVoucherUpper) => Db.Set<KmTheoDonHang>().AnyAsync(v => v.MaVoucher == maVoucherUpper);
    public Task<bool> CoVoucherLoaiMaAsync(string maVoucherUpper) => Db.Set<KmTheoLoai>().AnyAsync(v => v.MaVoucher == maVoucherUpper);
    public Task<bool> CoVoucherSpMaAsync(string maVoucherUpper) => Db.Set<KmTheoSp>().AnyAsync(v => v.MaVoucher == maVoucherUpper);

    public async Task<MonAn?> LayMonKemDinhLuongAsync(VoucherCreateRequest req)
    {
        return await Db.Set<MonAn>()
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .FirstOrDefaultAsync(m => m.MaMon == req.MaMon);
    }

    public async Task<MonAn?> LayMonKemDinhLuongAsync(KmTheoSp vSp)
    {
        return await Db.Set<MonAn>()
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .FirstOrDefaultAsync(m => m.MaMon == vSp.MaMon);
    }

    public Task<KmTheoDonHang?> LayKmDonTheoIdAsync(string id) => Db.Set<KmTheoDonHang>().FirstOrDefaultAsync(v => v.MaKMDonHang == id || v.MaVoucher == id);
    public Task<KmTheoLoai?> LayKmLoaiTheoIdAsync(string id) => Db.Set<KmTheoLoai>().FirstOrDefaultAsync(v => v.MaKMLoai == id || v.MaVoucher == id);
    public Task<KmTheoSp?> LayKmSpTheoIdAsync(string id) => Db.Set<KmTheoSp>().FirstOrDefaultAsync(v => v.MaKmsp == id || v.MaVoucher == id);

    public Task<bool> CoVoucherDonMaKhacAsync(string maUpper, KmTheoDonHang vDon) => Db.Set<KmTheoDonHang>().AnyAsync(v => v.MaVoucher == maUpper && v.MaKMDonHang != vDon.MaKMDonHang);
    public Task<bool> CoVoucherDonMaUpperAsync(string maUpper) => Db.Set<KmTheoDonHang>().AnyAsync(v => v.MaVoucher == maUpper);
    public Task<bool> CoVoucherLoaiMaKhacAsync(string maUpper, KmTheoLoai vLoai) => Db.Set<KmTheoLoai>().AnyAsync(v => v.MaVoucher == maUpper && v.MaKMLoai != vLoai.MaKMLoai);
    public Task<bool> CoVoucherLoaiMaUpperAsync(string maUpper) => Db.Set<KmTheoLoai>().AnyAsync(v => v.MaVoucher == maUpper);
    public Task<bool> CoVoucherSpMaKhacAsync(string maUpper, KmTheoSp vSp) => Db.Set<KmTheoSp>().AnyAsync(v => v.MaVoucher == maUpper && v.MaKmsp != vSp.MaKmsp);
    public Task<bool> CoVoucherSpMaUpperAsync(string maUpper) => Db.Set<KmTheoSp>().AnyAsync(v => v.MaVoucher == maUpper);

    public async Task<KmTheoDonHang?> LayKmDonKemHoaDonAsync(string id)
    {
        return await Db.Set<KmTheoDonHang>()
            .Include(v => v.HoaDon)
            .FirstOrDefaultAsync(v => v.MaKMDonHang == id || v.MaVoucher == id);
    }

    public async Task<KmTheoLoai?> LayKmLoaiKemChiTietAsync(string id)
    {
        return await Db.Set<KmTheoLoai>()
            .Include(v => v.ChiTietHoaDon)
                .ThenInclude(c => c.MaHoaDonNavigation)
            .FirstOrDefaultAsync(v => v.MaKMLoai == id || v.MaVoucher == id);
    }

    public async Task<KmTheoSp?> LayKmSpKemChiTietAsync(string id)
    {
        return await Db.Set<KmTheoSp>()
            .Include(v => v.ChiTietHoaDon)
                .ThenInclude(c => c.MaHoaDonNavigation)
            .FirstOrDefaultAsync(v => v.MaKmsp == id || v.MaVoucher == id);
    }

    public async Task<List<MonAn>> DanhSachMonApDungAsync(IReadOnlyCollection<string> trangThaiLoaiTru)
    {
        var loaiTru = trangThaiLoaiTru.ToList();
        return await Db.Set<MonAn>()
            .Where(m => m.TrangThai == null || !loaiTru.Contains(m.TrangThai))
            .Include(m => m.DinhLuong)
                .ThenInclude(dl => dl.MaNguyenLieuNavigation)
            .OrderBy(m => m.TenMon)
            .ToListAsync();
    }

    public async Task<List<LoaiMonRutGonDto>> DanhSachLoaiMonAsync()
    {
        return await Db.Set<LoaiMon>()
            .OrderBy(l => l.MaLoaiMon)
            .Select(l => new LoaiMonRutGonDto { MaLoaiMon = l.MaLoaiMon, TenLoaiMon = l.TenLoaiMon })
            .ToListAsync();
    }

    // ── Lịch sử sử dụng ──
    public async Task<List<LuotDungThoDuLieu>> LichSuSuDungAsync(LichSuKhuyenMaiQuery q)
    {
        // Bộ lọc đã được service chuẩn hóa (trim, chữ hoa, null nếu rỗng).
        // Chỉ đọc dữ liệu thô; trạng thái chương trình / mã do service tính.
        string? maCt = q.MaChuongTrinh;
        string? phamVi = q.PhamVi;
        DateTime? tu = q.TuNgay?.Date;
        DateTime? denTruoc = q.DenNgay?.Date.AddDays(1); // hết ngày DenNgay

        var ketQua = new List<LuotDungThoDuLieu>();

        // 1. Voucher toàn đơn: mỗi hóa đơn là 1 lượt.
        if (phamVi == null || phamVi == "TOAN_DON")
        {
            var don = Db.Set<HoaDon>().AsNoTracking().Where(h => h.MaKMDonHang != null);
            if (maCt != null) don = don.Where(h => h.MaKMDonHangNavigation!.MaChuongTrinh == maCt);
            if (tu != null) don = don.Where(h => h.NgayDat >= tu);
            if (denTruoc != null) don = don.Where(h => h.NgayDat < denTruoc);

            ketQua.AddRange(await don.Select(h => new LuotDungThoDuLieu
            {
                MaHoaDon = h.MaHoaDon,
                ThoiGian = h.NgayDat,
                MaKhachHang = h.MaKhachHang,
                TenKhachHang = h.TenKhachHang ?? (h.MaKhachHangNavigation != null ? h.MaKhachHangNavigation.HoTen : null),
                TenNhanVien = h.MaNhanVienNavigation != null ? h.MaNhanVienNavigation.HoTen : null,
                TrangThaiDon = h.TrangThai,
                MaChuongTrinh = h.MaKMDonHangNavigation!.MaChuongTrinh,
                TenChuongTrinh = h.MaKMDonHangNavigation.MaChuongTrinhNavigation != null ? h.MaKMDonHangNavigation.MaChuongTrinhNavigation.TenChuongTrinh : null,
                MaKmvoucher = h.MaKMDonHang!,
                MaVoucher = h.MaKMDonHangNavigation.MaVoucher,
                PhamViApDung = "TOAN_DON",
                TienGiam = h.TienGiamVoucher ?? 0,
                TongThanhToan = h.TongThanhToan,
                NgayBatDau = h.MaKMDonHangNavigation.MaChuongTrinhNavigation != null ? h.MaKMDonHangNavigation.MaChuongTrinhNavigation.NgayBatDau : null,
                NgayKetThuc = h.MaKMDonHangNavigation.MaChuongTrinhNavigation != null ? h.MaKMDonHangNavigation.MaChuongTrinhNavigation.NgayKetThuc : null,
                // Cùng cách đếm với VoucherDonQuanTriAsync
                SoLuongDaDung = h.MaKMDonHangNavigation.HoaDon.Count(x => x.TrangThai != "Cancelled"),
                SoLuongToiDa = h.MaKMDonHangNavigation.SoLuongToiDa,
                IsDeleted = h.MaKMDonHangNavigation.MaVoucher != null && h.MaKMDonHangNavigation.MaVoucher.StartsWith("[DA_HUY]_")
            }).ToListAsync());
        }

        // 2. KM theo loại món: mỗi dòng chi tiết là 1 lượt.
        if (phamVi == null || phamVi == "THEO_LOAI")
        {
            var loai = Db.Set<ChiTietHoaDon>().AsNoTracking().Where(c => c.MaKmLoai != null && c.MaHoaDon != null);
            if (maCt != null) loai = loai.Where(c => c.MaKmLoaiNavigation!.MaChuongTrinh == maCt);
            if (tu != null) loai = loai.Where(c => c.MaHoaDonNavigation!.NgayDat >= tu);
            if (denTruoc != null) loai = loai.Where(c => c.MaHoaDonNavigation!.NgayDat < denTruoc);

            ketQua.AddRange(await loai.Select(c => new LuotDungThoDuLieu
            {
                MaHoaDon = c.MaHoaDon!,
                ThoiGian = c.MaHoaDonNavigation!.NgayDat,
                MaKhachHang = c.MaHoaDonNavigation.MaKhachHang,
                TenKhachHang = c.MaHoaDonNavigation.TenKhachHang ?? (c.MaHoaDonNavigation.MaKhachHangNavigation != null ? c.MaHoaDonNavigation.MaKhachHangNavigation.HoTen : null),
                TenNhanVien = c.MaHoaDonNavigation.MaNhanVienNavigation != null ? c.MaHoaDonNavigation.MaNhanVienNavigation.HoTen : null,
                TrangThaiDon = c.MaHoaDonNavigation.TrangThai,
                MaChuongTrinh = c.MaKmLoaiNavigation!.MaChuongTrinh,
                TenChuongTrinh = c.MaKmLoaiNavigation.MaChuongTrinhNavigation != null ? c.MaKmLoaiNavigation.MaChuongTrinhNavigation.TenChuongTrinh : null,
                MaKmvoucher = c.MaKmLoai!,
                MaVoucher = c.MaKmLoaiNavigation.MaVoucher,
                PhamViApDung = "THEO_LOAI",
                TenMon = c.TenMon,
                SoLuong = c.SoLuong,
                TienGiam = c.TienGiamMon ?? 0,
                TongThanhToan = c.MaHoaDonNavigation.TongThanhToan,
                NgayBatDau = c.MaKmLoaiNavigation.MaChuongTrinhNavigation != null ? c.MaKmLoaiNavigation.MaChuongTrinhNavigation.NgayBatDau : null,
                NgayKetThuc = c.MaKmLoaiNavigation.MaChuongTrinhNavigation != null ? c.MaKmLoaiNavigation.MaChuongTrinhNavigation.NgayKetThuc : null,
                // Cùng cách đếm với VoucherLoaiQuanTriAsync
                SoLuongDaDung = c.MaKmLoaiNavigation.ChiTietHoaDon
                    .Where(x => x.MaHoaDonNavigation != null && x.MaHoaDonNavigation.TrangThai != "Cancelled")
                    .Sum(x => x.SoLuong ?? 0),
                SoLuongToiDa = c.MaKmLoaiNavigation.SoLuongToiDa,
                IsDeleted = c.MaKmLoaiNavigation.MaVoucher != null && c.MaKmLoaiNavigation.MaVoucher.StartsWith("[DA_HUY]_")
            }).ToListAsync());
        }

        // 3. KM theo món: mỗi dòng chi tiết là 1 lượt.
        if (phamVi == null || phamVi == "THEO_MON")
        {
            var mon = Db.Set<ChiTietHoaDon>().AsNoTracking().Where(c => c.MaKmsp != null && c.MaHoaDon != null);
            if (maCt != null) mon = mon.Where(c => c.MaKmspNavigation!.MaChuongTrinh == maCt);
            if (tu != null) mon = mon.Where(c => c.MaHoaDonNavigation!.NgayDat >= tu);
            if (denTruoc != null) mon = mon.Where(c => c.MaHoaDonNavigation!.NgayDat < denTruoc);

            ketQua.AddRange(await mon.Select(c => new LuotDungThoDuLieu
            {
                MaHoaDon = c.MaHoaDon!,
                ThoiGian = c.MaHoaDonNavigation!.NgayDat,
                MaKhachHang = c.MaHoaDonNavigation.MaKhachHang,
                TenKhachHang = c.MaHoaDonNavigation.TenKhachHang ?? (c.MaHoaDonNavigation.MaKhachHangNavigation != null ? c.MaHoaDonNavigation.MaKhachHangNavigation.HoTen : null),
                TenNhanVien = c.MaHoaDonNavigation.MaNhanVienNavigation != null ? c.MaHoaDonNavigation.MaNhanVienNavigation.HoTen : null,
                TrangThaiDon = c.MaHoaDonNavigation.TrangThai,
                MaChuongTrinh = c.MaKmspNavigation!.MaChuongTrinh,
                TenChuongTrinh = c.MaKmspNavigation.MaChuongTrinhNavigation != null ? c.MaKmspNavigation.MaChuongTrinhNavigation.TenChuongTrinh : null,
                MaKmvoucher = c.MaKmsp!,
                MaVoucher = c.MaKmspNavigation.MaVoucher,
                PhamViApDung = "THEO_MON",
                TenMon = c.TenMon,
                SoLuong = c.SoLuong,
                TienGiam = c.TienGiamMon ?? 0,
                TongThanhToan = c.MaHoaDonNavigation.TongThanhToan,
                NgayBatDau = c.MaKmspNavigation.MaChuongTrinhNavigation != null ? c.MaKmspNavigation.MaChuongTrinhNavigation.NgayBatDau : null,
                NgayKetThuc = c.MaKmspNavigation.MaChuongTrinhNavigation != null ? c.MaKmspNavigation.MaChuongTrinhNavigation.NgayKetThuc : null,
                // Cùng cách đếm với VoucherMonQuanTriAsync
                SoLuongDaDung = c.MaKmspNavigation.ChiTietHoaDon
                    .Where(x => x.MaHoaDonNavigation != null && x.MaHoaDonNavigation.TrangThai != "Cancelled")
                    .Sum(x => x.SoLuong ?? 0),
                SoLuongToiDa = c.MaKmspNavigation.SoLuongToiDa,
                IsDeleted = c.MaKmspNavigation.MaVoucher != null && c.MaKmspNavigation.MaVoucher.StartsWith("[DA_HUY]_")
            }).ToListAsync());
        }

        return ketQua
            .OrderByDescending(x => x.ThoiGian)
            .ThenBy(x => x.MaHoaDon)
            .ToList();
    }

    // ── Ghi ──
    public void ThemChuongTrinh(ChuongTrinhKhuyenMai ct) => Db.Set<ChuongTrinhKhuyenMai>().Add(ct);
    public void XoaChuongTrinh(ChuongTrinhKhuyenMai ct) => Db.Set<ChuongTrinhKhuyenMai>().Remove(ct);
    public void ThemKmDon(KmTheoDonHang v) => Db.Set<KmTheoDonHang>().Add(v);
    public void ThemKmLoai(KmTheoLoai v) => Db.Set<KmTheoLoai>().Add(v);
    public void ThemKmSp(KmTheoSp v) => Db.Set<KmTheoSp>().Add(v);
    public void XoaKmDon(KmTheoDonHang v) => Db.Set<KmTheoDonHang>().Remove(v);
    public void XoaKmLoai(KmTheoLoai v) => Db.Set<KmTheoLoai>().Remove(v);
    public void XoaKmSp(KmTheoSp v) => Db.Set<KmTheoSp>().Remove(v);
    public void XoaKmDon(IEnumerable<KmTheoDonHang> ds) => Db.Set<KmTheoDonHang>().RemoveRange(ds);
    public void XoaKmLoai(IEnumerable<KmTheoLoai> ds) => Db.Set<KmTheoLoai>().RemoveRange(ds);
    public void XoaKmSp(IEnumerable<KmTheoSp> ds) => Db.Set<KmTheoSp>().RemoveRange(ds);
}
