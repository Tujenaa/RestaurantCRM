using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class NhanVienRepository(RestaurantCrmContext db) : RepositoryBase(db), INhanVienRepository
{
    public async Task<List<NhanVien>> DanhSachAsync(string? search, string? maVaiTro, string? trangThai)
    {
        var query = Db.Set<NhanVien>()
            .Include(n => n.MaVaiTroNavigation)
                .ThenInclude(v => v!.VaiTroQuyen)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            query = query.Where(n =>
                (n.MaNhanVien != null && n.MaNhanVien.ToLower().Contains(s)) ||
                (n.HoTen != null && n.HoTen.ToLower().Contains(s)) ||
                (n.TenDangNhap != null && n.TenDangNhap.ToLower().Contains(s)));
        }

        if (!string.IsNullOrWhiteSpace(maVaiTro))
        {
            query = query.Where(n => n.MaVaiTro == maVaiTro);
        }

        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            query = query.Where(n => n.TrangThai == trangThai);
        }

        return await query
            .OrderByDescending(n => n.MaNhanVien)
            .ToListAsync();
    }

    public Task<bool> TrungTenDangNhapAsync(string username) =>
        Db.Set<NhanVien>().AnyAsync(n => n.TenDangNhap != null && n.TenDangNhap.ToLower() == username);

    public async Task<List<string>> LayMaNhanVienAsync()
    {
        return await Db.Set<NhanVien>()
            .Where(n => n.MaNhanVien.StartsWith("NV"))
            .Select(n => n.MaNhanVien)
            .ToListAsync();
    }

    public Task<bool> TonTaiMaAsync(string maNV) =>
        Db.Set<NhanVien>().AnyAsync(n => n.MaNhanVien == maNV);

    public Task<NhanVien?> LayAsync(string id) =>
        Db.Set<NhanVien>().FirstOrDefaultAsync(n => n.MaNhanVien == id);

    public async Task<NhanVien?> LayDeDangNhapAsync(AdminLoginRequest request)
    {
        return await Db.Set<NhanVien>()
            .Include(n => n.MaVaiTroNavigation)
                .ThenInclude(v => v.VaiTroQuyen)
            .FirstOrDefaultAsync(n => n.TenDangNhap == request.TenDangNhap);
    }

    public async Task<(bool TonTai, bool DangHoatDong, List<string> Quyen)> LayQuyenHoatDongAsync(string maNhanVien)
    {
        var row = await Db.Set<NhanVien>()
            .AsNoTracking()
            .Where(n => n.MaNhanVien == maNhanVien)
            .Select(n => new
            {
                n.TrangThai,
                Quyen = n.MaVaiTroNavigation != null
                    ? n.MaVaiTroNavigation.VaiTroQuyen.Select(q => q.MaQuyen).Distinct().ToList()
                    : new List<string>()
            })
            .FirstOrDefaultAsync();

        if (row == null) return (false, false, new List<string>());
        bool active = string.Equals(row.TrangThai, "Active", StringComparison.OrdinalIgnoreCase);
        return (true, active, active ? row.Quyen : new List<string>());
    }

    public void Them(NhanVien nhanVien) => Db.Set<NhanVien>().Add(nhanVien);
    public void GhiDe(NhanVien nhanVien) => Db.Set<NhanVien>().Update(nhanVien);
}

public sealed class VaiTroRepository(RestaurantCrmContext db) : RepositoryBase(db), IVaiTroRepository
{
    public async Task<List<Quyen>> DanhMucQuyenAsync()
    {
        return await Db.Set<Quyen>()
            .OrderBy(q => q.NhomQuyen)
            .ThenBy(q => q.MaQuyen)
            .ToListAsync();
    }

    public async Task<List<VaiTro>> DanhSachAsync()
    {
        return await Db.Set<VaiTro>()
            .Include(v => v.NhanVien)
            .Include(v => v.VaiTroQuyen)
            .OrderBy(v => v.MaVaiTro)
            .ToListAsync();
    }

    public Task<bool> TonTaiMaAsync(string ma) =>
        Db.Set<VaiTro>().AnyAsync(v => v.MaVaiTro == ma);

    public async Task<VaiTro?> LayKemQuyenAsync(string id)
    {
        return await Db.Set<VaiTro>()
            .Include(v => v.VaiTroQuyen)
            .FirstOrDefaultAsync(v => v.MaVaiTro == id);
    }

    public async Task<VaiTro?> LayKemNhanVienVaQuyenAsync(string id)
    {
        return await Db.Set<VaiTro>()
            .Include(v => v.NhanVien)
            .Include(v => v.VaiTroQuyen)
            .FirstOrDefaultAsync(v => v.MaVaiTro == id);
    }

    public void Them(VaiTro vaiTro) => Db.Set<VaiTro>().Add(vaiTro);
    public void GhiDe(VaiTro vaiTro) => Db.Set<VaiTro>().Update(vaiTro);
    public void Xoa(VaiTro vaiTro) => Db.Set<VaiTro>().Remove(vaiTro);
    public void ThemQuyen(VaiTroQuyen quyen) => Db.Set<VaiTroQuyen>().Add(quyen);
    public void XoaQuyen(VaiTroQuyen quyen) => Db.Set<VaiTroQuyen>().Remove(quyen);
}
