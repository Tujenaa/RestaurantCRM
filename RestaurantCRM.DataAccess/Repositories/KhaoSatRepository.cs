using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Services;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class KhaoSatRepository(RestaurantCrmContext db) : RepositoryBase(db), IKhaoSatRepository
{
    // ── Hồ sơ sở thích ──
    public Task<KhaoSat?> LayBoSoThichAsync() =>
        Db.Set<KhaoSat>()
            .Include(k => k.CauHoiKhaoSat)
                .ThenInclude(c => c.TuyChonCauHoi)
                    .ThenInclude(t => t.MaMonNavigation)
            .FirstOrDefaultAsync(k => k.LaSoThich);

    public Task<string?> LayMaBoSoThichAsync() =>
        Db.Set<KhaoSat>().Where(k => k.LaSoThich).Select(k => (string?)k.MaKhaoSat).FirstOrDefaultAsync();

    public async Task<PhieuTraLoi?> LayPhieuKemCauTraLoiAsync(KhaoSat bo, string? maKhachHang)
    {
        return await Db.Set<PhieuTraLoi>()
            .Include(p => p.CauTraLoi)
            .FirstOrDefaultAsync(p => p.MaKhaoSat == bo.MaKhaoSat && p.MaKhachHang == maKhachHang);
    }

    public async Task<List<string>> LayMaMonYeuThichAsync(CauHoiKhaoSat cauMon, string? maKhachHang)
    {
        return await Db.Set<CauTraLoi>()
            .Where(c => c.MaCauHoi == cauMon.MaCauHoi && c.MaTuyChonNavigation != null && c.MaTuyChonNavigation.MaMon != null
                        && c.MaPhieuTraLoiNavigation != null && c.MaPhieuTraLoiNavigation.MaKhachHang == maKhachHang)
            .Select(c => c.MaTuyChonNavigation!.MaMon!)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<PhieuTraLoi>> LayPhieuSoThichCuaKhachAsync(string maKhachHang)
    {
        return await Db.Set<PhieuTraLoi>()
            .Include(p => p.CauTraLoi)
            .Where(p => p.MaKhachHang == maKhachHang && p.MaKhaoSatNavigation != null && p.MaKhaoSatNavigation.LaSoThich)
            .ToListAsync();
    }

    public Task<MonAn?> LayMonAsync(string maMon) =>
        Db.Set<MonAn>().FirstOrDefaultAsync(m => m.MaMon == maMon);

    // ── Khảo sát phía khách ──
    public async Task<KhaoSat?> LayKhaoSatMoDeTraLoiAsync(SurveyAnswerRequest request)
    {
        return await Db.Set<KhaoSat>()
            .Include(k => k.DoiTuongKhaoSat)
            .Include(k => k.CauHoiKhaoSat)
                .ThenInclude(c => c.TuyChonCauHoi)
            .FirstOrDefaultAsync(k => k.MaKhaoSat == request.MaKhaoSat && k.TrangThai == "Open");
    }

    public async Task<bool> DaGuiPhieuAsync(SurveyAnswerRequest request)
    {
        return await Db.Set<PhieuTraLoi>()
        .AnyAsync(p => p.MaKhaoSat == request.MaKhaoSat && p.MaKhachHang == request.MaKhachHang);
    }

    public async Task<List<KhaoSat>> DanhSachKhaoSatMoAsync()
    {
        return await Db.Set<KhaoSat>().ChiKhaoSatThuong()
            .Include(k => k.CauHoiKhaoSat)
            .Include(k => k.DoiTuongKhaoSat)
            .Where(k => k.TrangThai == "Open")
            .OrderByDescending(k => k.NgayTao)
            .ToListAsync();
    }

    public async Task<List<string?>> LayMaKhaoSatDaTraLoiAsync(string? maKhachHang)
    {
        return await Db.Set<PhieuTraLoi>()
            .Where(p => p.MaKhachHang == maKhachHang)
            .Select(p => p.MaKhaoSat)
            .ToListAsync();
    }

    public async Task<List<PhieuTraLoi>> LichSuPhieuAsync(string maKhachHang)
    {
        return await Db.Set<PhieuTraLoi>()
            .Where(p => p.MaKhachHang == maKhachHang
                        && !(p.MaKhaoSatNavigation != null && p.MaKhaoSatNavigation.LaSoThich))
            .OrderByDescending(p => p.NgayTraLoi)
            .ToListAsync();
    }

    public async Task<Dictionary<string, string?>> LayTieuDeTheoMaAsync(List<string?> maKs)
    {
        return await Db.Set<KhaoSat>()
            .Where(k => maKs.Contains(k.MaKhaoSat))
            .ToDictionaryAsync(k => k.MaKhaoSat, k => k.TieuDe);
    }

    public async Task<KhaoSat?> LayKhaoSatMoChiTietAsync(string id)
    {
        return await Db.Set<KhaoSat>()
            .Include(k => k.CauHoiKhaoSat).ThenInclude(c => c.TuyChonCauHoi)
            .Include(k => k.DoiTuongKhaoSat)
            .FirstOrDefaultAsync(k => k.MaKhaoSat == id && k.TrangThai == "Open" && !k.LaSoThich);
    }

    // ── Quản trị khảo sát ──
    public async Task<List<KhaoSatQuanTriDto>> DanhSachQuanTriAsync(string? search, string? tt)
    {
        // Bộ hồ sơ sở thích có màn hình riêng, không nằm trong danh sách khảo sát thường
        var query = Db.Set<KhaoSat>().ChiKhaoSatThuong();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(k => k.MaKhaoSat.Contains(s) || (k.TieuDe != null && k.TieuDe.Contains(s)));
        }

        if (tt != null)
        {
            query = query.Where(k => k.TrangThai == tt);
        }

        return await query
            .OrderByDescending(k => k.NgayTao)
            .Select(k => new KhaoSatQuanTriDto
            {
                MaKhaoSat = k.MaKhaoSat,
                TieuDe = k.TieuDe,
                TrangThai = k.TrangThai,
                NgayTao = k.NgayTao,
                MaNhanVien = k.MaNhanVien,
                NguoiTao = k.MaNhanVienNavigation != null ? k.MaNhanVienNavigation.HoTen : null,
                SoCauHoi = k.CauHoiKhaoSat.Count(),
                SoNguoiTraLoi = k.PhieuTraLoi.Count(),
                SoDoiTuong = k.DoiTuongKhaoSat.Count()
            })
            .ToListAsync();
    }

    public async Task<KhaoSat?> LayKemCauHoiTuyChonMonAsync(string id)
    {
        return await Db.Set<KhaoSat>()
            .Include(k => k.CauHoiKhaoSat)
                .ThenInclude(c => c.TuyChonCauHoi)
                    .ThenInclude(t => t.MaMonNavigation)
            .FirstOrDefaultAsync(k => k.MaKhaoSat == id);
    }

    public async Task<KhaoSat?> LayKemCauHoiTuyChonAsync(string id)
    {
        return await Db.Set<KhaoSat>()
            .Include(k => k.CauHoiKhaoSat)
                .ThenInclude(c => c.TuyChonCauHoi)
            .FirstOrDefaultAsync(k => k.MaKhaoSat == id);
    }

    public ValueTask<KhaoSat?> TimAsync(string id) => Db.Set<KhaoSat>().FindAsync(id);
    public Task<bool> TonTaiAsync(string id) => Db.Set<KhaoSat>().AnyAsync(k => k.MaKhaoSat == id);
    public Task<int> DemPhieuAsync(string id) => Db.Set<PhieuTraLoi>().CountAsync(p => p.MaKhaoSat == id);
    public Task<int> DemDoiTuongAsync(string id) => Db.Set<DoiTuongKhaoSat>().CountAsync(d => d.MaKhaoSat == id);
    public Task<bool> CoPhieuAsync(string id) => Db.Set<PhieuTraLoi>().AnyAsync(p => p.MaKhaoSat == id);

    public async Task<(string? TrangThai, bool LaSoThich)?> LayTrangThaiAsync(string maKhaoSat)
    {
        var ks = await Db.Set<KhaoSat>()
            .Where(k => k.MaKhaoSat == maKhaoSat)
            .Select(k => new { k.TrangThai, k.LaSoThich })
            .FirstOrDefaultAsync();
        return ks == null ? null : (ks.TrangThai, ks.LaSoThich);
    }

    public Task<bool> CoPhieuTheoMaAsync(string maKhaoSat) => Db.Set<PhieuTraLoi>().AnyAsync(p => p.MaKhaoSat == maKhaoSat);

    public async Task<List<string?>> LayMaCauHoiDaCoTraLoiAsync(string id)
    {
        return await Db.Set<CauTraLoi>()
            .Where(c => c.MaCauHoiNavigation != null && c.MaCauHoiNavigation.MaKhaoSat == id)
            .Select(c => c.MaCauHoi)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<string>> LayMaTuyChonDaChonAsync(string id)
    {
        return await Db.Set<CauTraLoi>()
            .Where(c => c.MaTuyChon != null && c.MaCauHoiNavigation != null && c.MaCauHoiNavigation.MaKhaoSat == id)
            .Select(c => c.MaTuyChon!)
            .Distinct()
            .ToListAsync();
    }

    public Task<bool> TonTaiNhanVienAsync(string maNhanVien) => Db.Set<NhanVien>().AnyAsync(n => n.MaNhanVien == maNhanVien);
    public Task<bool> TonTaiNhanVienMaNVAsync(string maNV) => Db.Set<NhanVien>().AnyAsync(n => n.MaNhanVien == maNV);

    public Task<List<string>> LayMaKhaoSatAsync() =>
        Db.Set<KhaoSat>().Where(k => k.MaKhaoSat.StartsWith("KS")).Select(k => k.MaKhaoSat).ToListAsync();
    public Task<List<string>> LayMaCauHoiAsync() =>
        Db.Set<CauHoiKhaoSat>().Where(c => c.MaCauHoi.StartsWith("CH")).Select(c => c.MaCauHoi).ToListAsync();
    public Task<List<string>> LayMaTuyChonAsync() =>
        Db.Set<TuyChonCauHoi>().Where(t => t.MaTuyChon.StartsWith("TC")).Select(t => t.MaTuyChon).ToListAsync();
    public Task<List<string>> LayMaDoiTuongAsync() =>
        Db.Set<DoiTuongKhaoSat>().Where(d => d.MaDoiTuong.StartsWith("DT")).Select(d => d.MaDoiTuong).ToListAsync();

    public Task<List<CauHoiKhaoSat>> LayCauHoiKemTuyChonCuaKhaoSatAsync(string id) =>
        Db.Set<CauHoiKhaoSat>().Include(c => c.TuyChonCauHoi).Where(c => c.MaKhaoSat == id).ToListAsync();

    public async Task<List<DoiTuongKhaoSat>> LayDoiTuongCuaKhaoSatAsync(string id)
    {
        return await Db.Set<DoiTuongKhaoSat>()
            .Where(d => d.MaKhaoSat == id)
            .ToListAsync();
    }

    public async Task<CauHoiKhaoSat?> LayCauHoiKemTuyChonAsync(string cauHoiId, string id)
    {
        return await Db.Set<CauHoiKhaoSat>()
            .Include(c => c.TuyChonCauHoi)
            .FirstOrDefaultAsync(c => c.MaCauHoi == cauHoiId && c.MaKhaoSat == id);
    }

    public async Task<bool> CauHoiTonTaiAsync(string cauHoiId, string id)
    {
        return await Db.Set<CauHoiKhaoSat>()
            .AnyAsync(c => c.MaCauHoi == cauHoiId && c.MaKhaoSat == id);
    }

    public Task<bool> CauHoiDaCoTraLoiAsync(string cauHoiId) => Db.Set<CauTraLoi>().AnyAsync(ct => ct.MaCauHoi == cauHoiId);

    public async Task<bool> CoPhieuNhieuDapAnAsync(string cauHoiId)
    {
        return await Db.Set<CauTraLoi>()
            .Where(ct => ct.MaCauHoi == cauHoiId && ct.MaTuyChon != null)
            .GroupBy(ct => ct.MaPhieuTraLoi)
            .Where(g => g.Count() > 1)
            .AnyAsync();
    }

    public Task<string?> LayTuyChonDaChonAsync(List<string> maXoa) =>
        Db.Set<CauTraLoi>().Where(ct => ct.MaTuyChon != null && maXoa.Contains(ct.MaTuyChon)).Select(ct => ct.MaTuyChon).FirstOrDefaultAsync();

    public async Task<TuyChonCauHoi?> LayTuyChonKemMonAsync(string tuyChonId, string cauHoiId)
    {
        return await Db.Set<TuyChonCauHoi>()
            .Include(t => t.MaMonNavigation)
            .FirstOrDefaultAsync(t => t.MaTuyChon == tuyChonId && t.MaCauHoi == cauHoiId);
    }

    public async Task<bool> CoCauMonYeuThichKhacAsync(KhaoSat khaoSat, string? maCauHoiHienTai)
    {
        return await Db.Set<CauHoiKhaoSat>()
            .AnyAsync(c => c.MaKhaoSat == khaoSat.MaKhaoSat && c.MaCauHoi != maCauHoiHienTai
                           && c.TuyChonCauHoi.Any(t => t.MaMon != null));
    }

    public Task<List<MonAn>> LayMonTheoMaAsync(List<string> maMons) =>
        Db.Set<MonAn>().Where(m => m.MaMon != null && maMons.Contains(m.MaMon)).ToListAsync();

    public async Task<List<DapAnSoThichDuLieu>> LayDapAnSoThichAsync()
    {
        return await Db.Set<CauTraLoi>()
            .Where(c => c.MaTuyChon != null && c.MaPhieuTraLoiNavigation != null
                        && c.MaPhieuTraLoiNavigation.MaKhachHang != null
                        && c.MaPhieuTraLoiNavigation.MaKhaoSatNavigation != null
                        && c.MaPhieuTraLoiNavigation.MaKhaoSatNavigation.LaSoThich)
            .Select(c => new DapAnSoThichDuLieu { MaKhachHang = c.MaPhieuTraLoiNavigation!.MaKhachHang!, MaTuyChon = c.MaTuyChon!, MaCauHoi = c.MaCauHoi })
            .ToListAsync();
    }

    public async Task<List<KhachCoPhieuSoThichDuLieu>> LayKhachCoPhieuSoThichAsync()
    {
        return await Db.Set<PhieuTraLoi>()
            .Where(p => p.MaKhachHang != null && p.MaKhaoSatNavigation != null && p.MaKhaoSatNavigation.LaSoThich)
            .Select(p => new KhachCoPhieuSoThichDuLieu { MaKhachHang = p.MaKhachHang!, MaCauHois = p.CauTraLoi.Select(c => c.MaCauHoi).Distinct().ToList() })
            .ToListAsync();
    }

    public async Task<List<string>> LayKhachDaTraLoiAsync(string id)
    {
        return await Db.Set<PhieuTraLoi>()
            .Where(p => p.MaKhaoSat == id && p.MaKhachHang != null)
            .Select(p => p.MaKhachHang!)
            .ToListAsync();
    }

    public async Task<List<string>> LayKhachDaTraLoiKhacNhauAsync(string id)
    {
        return await Db.Set<PhieuTraLoi>()
            .Where(p => p.MaKhaoSat == id && p.MaKhachHang != null)
            .Select(p => p.MaKhachHang!)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<DoiTuongKhaoSatDuLieu>> LayDoiTuongKemKhachAsync(string id)
    {
        return await Db.Set<DoiTuongKhaoSat>()
            .Where(d => d.MaKhaoSat == id && d.MaKhachHang != null)
            .Select(d => new DoiTuongKhaoSatDuLieu
            {
                MaKhachHang = d.MaKhachHang!,
                HoTen = d.MaKhachHangNavigation != null ? d.MaKhachHangNavigation.HoTen : null,
                SoDienThoai = d.MaKhachHangNavigation != null ? d.MaKhachHangNavigation.SoDienThoai : null,
                DaHoanThanh = d.DaHoanThanh
            })
            .ToListAsync();
    }

    public async Task<List<string>> LayMaKhachHopLeAsync(List<string> yeuCau)
    {
        return await Db.Set<KhachHang>()
            .Where(k => yeuCau.Contains(k.MaKhachHang))
            .Select(k => k.MaKhachHang)
            .ToListAsync();
    }

    public async Task<List<string>> LayTenKhachAsync(List<string> viDu)
    {
        return await Db.Set<KhachHang>()
            .Where(k => viDu.Contains(k.MaKhachHang))
            .Select(k => k.HoTen ?? k.MaKhachHang)
            .ToListAsync();
    }

    public async Task<List<KhaoSatAnswerItem>> LayCauTraLoiThongKeAsync(string id)
    {
        return await Db.Set<CauTraLoi>()
            .Where(c => c.MaPhieuTraLoiNavigation != null && c.MaPhieuTraLoiNavigation.MaKhaoSat == id)
            .Select(c => new KhaoSatAnswerItem
            {
                MaCauHoi = c.MaCauHoi,
                MaTuyChon = c.MaTuyChon,
                MaPhieuTraLoi = c.MaPhieuTraLoi,
                NoiDungTuDien = c.NoiDungTuDien,
                TenKhachHang = c.MaPhieuTraLoiNavigation!.MaKhachHangNavigation != null ? c.MaPhieuTraLoiNavigation.MaKhachHangNavigation.HoTen : null,
                NgayTraLoi = c.MaPhieuTraLoiNavigation.NgayTraLoi
            })
            .ToListAsync();
    }

    // ── Ghi ──
    public void ThemKhaoSat(KhaoSat khaoSat) => Db.Set<KhaoSat>().Add(khaoSat);
    public void GhiDeKhaoSat(KhaoSat khaoSat) => Db.Set<KhaoSat>().Update(khaoSat);
    public void XoaKhaoSat(KhaoSat khaoSat) => Db.Set<KhaoSat>().Remove(khaoSat);
    public void ThemCauHoi(CauHoiKhaoSat cauHoi) => Db.Set<CauHoiKhaoSat>().Add(cauHoi);
    public void XoaCauHoi(CauHoiKhaoSat cauHoi) => Db.Set<CauHoiKhaoSat>().Remove(cauHoi);
    public void XoaCauHoi(IEnumerable<CauHoiKhaoSat> cauHois) => Db.Set<CauHoiKhaoSat>().RemoveRange(cauHois);
    public void ThemTuyChon(TuyChonCauHoi tuyChon) => Db.Set<TuyChonCauHoi>().Add(tuyChon);
    public void GhiDeTuyChon(TuyChonCauHoi tuyChon) => Db.Set<TuyChonCauHoi>().Update(tuyChon);
    public void XoaTuyChon(IEnumerable<TuyChonCauHoi> tuyChons) => Db.Set<TuyChonCauHoi>().RemoveRange(tuyChons);
    public void ThemDoiTuong(DoiTuongKhaoSat doiTuong) => Db.Set<DoiTuongKhaoSat>().Add(doiTuong);
    public void XoaDoiTuong(IEnumerable<DoiTuongKhaoSat> doiTuongs) => Db.Set<DoiTuongKhaoSat>().RemoveRange(doiTuongs);
    public void ThemPhieu(PhieuTraLoi phieu) => Db.Set<PhieuTraLoi>().Add(phieu);
    public void XoaPhieu(PhieuTraLoi phieu) => Db.Set<PhieuTraLoi>().Remove(phieu);
    public void XoaPhieu(IEnumerable<PhieuTraLoi> phieus) => Db.Set<PhieuTraLoi>().RemoveRange(phieus);
    public void ThemCauTraLoi(CauTraLoi cauTraLoi) => Db.Set<CauTraLoi>().Add(cauTraLoi);
    public void XoaCauTraLoi(CauTraLoi cauTraLoi) => Db.Set<CauTraLoi>().Remove(cauTraLoi);
    public void XoaCauTraLoi(IEnumerable<CauTraLoi> cauTraLois) => Db.Set<CauTraLoi>().RemoveRange(cauTraLois);
}
