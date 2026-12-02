using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class LoaiMonRepository(RestaurantCrmContext db) : RepositoryBase(db), ILoaiMonRepository
{
    public async Task<List<LoaiMon>> DanhSachAsync()
    {
        return await Db.Set<LoaiMon>()
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<LoaiMon>> DanhSachMaGiamDanAsync()
    {
        return await Db.Set<LoaiMon>().OrderByDescending(l => l.MaLoaiMon).ToListAsync();
    }

    public Task<bool> TrungMaAsync(LoaiMon loaiMon) =>
        Db.Set<LoaiMon>().AnyAsync(x => x.MaLoaiMon == loaiMon.MaLoaiMon);

    public async Task<LoaiMon?> LayKemMonAnAsync(string id)
    {
        return await Db.Set<LoaiMon>()
            .Include(lm => lm.MonAn)
            .FirstOrDefaultAsync(lm => lm.MaLoaiMon == id);
    }

    public bool TonTai(string id)
    {
        return Db.Set<LoaiMon>().Any(e => e.MaLoaiMon == id);
    }

    public void Them(LoaiMon loaiMon) => Db.Set<LoaiMon>().Add(loaiMon);
    public void GhiDe(LoaiMon loaiMon) => Db.Set<LoaiMon>().Update(loaiMon);
    public void Xoa(LoaiMon loaiMon) => Db.Set<LoaiMon>().Remove(loaiMon);
}

public sealed class NhaCungCapRepository(RestaurantCrmContext db) : RepositoryBase(db), INhaCungCapRepository
{
    public async Task<List<NhaCungCap>> DanhSachAsync(string? trangThai)
    {
        IQueryable<NhaCungCap> query = Db.Set<NhaCungCap>();
        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            if (string.Equals(trangThai, "Active", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(n => n.TrangThai == null || n.TrangThai == "" || n.TrangThai == "Active");
            }
            else
            {
                query = query.Where(n => n.TrangThai == trangThai);
            }
        }
        var nhaCungCaps = await query.OrderByDescending(n => n.MaNhaCungCap).ToListAsync();
        return nhaCungCaps;
    }

    public ValueTask<NhaCungCap?> TimAsync(string id) => Db.Set<NhaCungCap>().FindAsync(id);

    public Task<bool> CoPhieuNhapAsync(string id) =>
        Db.Set<PhieuNhapHang>().AnyAsync(p => p.MaNhaCungCap == id);

    public bool TonTai(string id)
    {
        return Db.Set<NhaCungCap>().Any(e => e.MaNhaCungCap == id);
    }

    public void Them(NhaCungCap nhaCungCap) => Db.Set<NhaCungCap>().Add(nhaCungCap);
    public void GhiDe(NhaCungCap nhaCungCap) => Db.Set<NhaCungCap>().Update(nhaCungCap);
    public void Xoa(NhaCungCap nhaCungCap) => Db.Set<NhaCungCap>().Remove(nhaCungCap);
}

public sealed class NguyenLieuRepository(RestaurantCrmContext db) : RepositoryBase(db), INguyenLieuRepository
{
    public async Task<List<NguyenLieu>> DanhSachAsync(string? trangThai)
    {
        var query = Db.Set<NguyenLieu>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            query = query.Where(nl => nl.TrangThai == trangThai);
        }
        return await query
            .OrderBy(nl => nl.TenNguyenLieu)
            .ToListAsync();
    }

    public Task<NguyenLieu?> LayKhongTheoDoiAsync(string id) =>
        Db.Set<NguyenLieu>().AsNoTracking().FirstOrDefaultAsync(n => n.MaNguyenLieu == id);

    public Task<bool> TonTaiMaAsync(string maNl) =>
        Db.Set<NguyenLieu>().AnyAsync(n => n.MaNguyenLieu == maNl);

    public ValueTask<NguyenLieu?> TimAsync(string id) => Db.Set<NguyenLieu>().FindAsync(id);

    public async Task<NguyenLieu?> LayKemLichSuAsync(string id)
    {
        return await Db.Set<NguyenLieu>()
            .Include(n => n.DinhLuong)
            .Include(n => n.ChiTietPhieuNhap)
            .FirstOrDefaultAsync(n => n.MaNguyenLieu == id);
    }

    public Task<bool> CoSoKhoAsync(string id) =>
        Db.Set<LichSuKho>().AnyAsync(l => l.MaNguyenLieu == id);

    public void Them(NguyenLieu nguyenLieu) => Db.Set<NguyenLieu>().Add(nguyenLieu);
    public void Xoa(NguyenLieu nguyenLieu) => Db.Set<NguyenLieu>().Remove(nguyenLieu);
}
