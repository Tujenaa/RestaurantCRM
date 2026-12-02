using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

/// <summary>
/// Truy vấn sinh mã chứng từ. Tiền tố cố định giữ dạng hằng trong biểu thức (SQL dùng literal như trước),
/// mã cần kiểm tra ghép ngay trong biểu thức như code cũ.
/// </summary>
public sealed class MaChungTuRepository(RestaurantCrmContext db) : RepositoryBase(db), IMaChungTuRepository
{
    public async Task KhoaSinhMaAsync(string khoaTaiNguyen)
    {
        // Chỉ khóa khi đang nằm trong transaction (LockOwner = Transaction tự nhả khi Commit/Rollback)
        if (Db.Database.CurrentTransaction == null) return;

        await Db.Database.ExecuteSqlRawAsync(
            "EXEC sp_getapplock @Resource = {0}, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;",
            khoaTaiNguyen);
    }

    public Task<List<string>> LayMaLoaiMonAsync()
    {
        const string prefix = "LM";
        return Db.Set<LoaiMon>().Where(x => x.MaLoaiMon != null && x.MaLoaiMon.StartsWith(prefix)).Select(x => x.MaLoaiMon!).ToListAsync();
    }

    public Task<bool> TonTaiMaLoaiMonAsync(int nextNum)
    {
        const string prefix = "LM";
        return Db.Set<LoaiMon>().AnyAsync(x => x.MaLoaiMon == $"{prefix}{nextNum:D3}");
    }

    public Task<List<string>> LayMaMonAnAsync()
    {
        const string prefix = "MA";
        return Db.Set<MonAn>().Where(x => x.MaMon != null && x.MaMon.StartsWith(prefix)).Select(x => x.MaMon!).ToListAsync();
    }

    public Task<bool> TonTaiMaMonAnAsync(int nextNum)
    {
        const string prefix = "MA";
        return Db.Set<MonAn>().AnyAsync(x => x.MaMon == $"{prefix}{nextNum:D3}");
    }

    public Task<List<string>> LayMaNhaCungCapAsync() =>
        Db.Set<NhaCungCap>().Where(x => x.MaNhaCungCap != null && x.MaNhaCungCap.StartsWith("NCC")).Select(x => x.MaNhaCungCap!).ToListAsync();

    public Task<bool> TonTaiMaNhaCungCapAsync(int nextNum) =>
        Db.Set<NhaCungCap>().AnyAsync(x => x.MaNhaCungCap == $"NCC{nextNum:D3}");

    public Task<List<string>> LayMaNguyenLieuAsync() =>
        Db.Set<NguyenLieu>().Where(x => x.MaNguyenLieu != null && x.MaNguyenLieu.StartsWith("NL")).Select(x => x.MaNguyenLieu!).ToListAsync();

    public Task<bool> TonTaiMaNguyenLieuAsync(int nextNum) =>
        Db.Set<NguyenLieu>().AnyAsync(x => x.MaNguyenLieu == $"NL{nextNum:D2}");

    public Task<List<string>> LayMaDinhLuongAsync() =>
        Db.Set<DinhLuong>().Where(x => x.MaDinhLuong != null && x.MaDinhLuong.StartsWith("DL")).Select(x => x.MaDinhLuong!).ToListAsync();

    public Task<bool> TonTaiMaDinhLuongAsync(int nextNum) =>
        Db.Set<DinhLuong>().AnyAsync(x => x.MaDinhLuong == $"DL{nextNum:D2}");

    public Task<List<string>> LayMaPhieuNhapAsync(string prefix) =>
        Db.Set<PhieuNhapHang>().Where(x => x.MaPhieuNhap != null && x.MaPhieuNhap.StartsWith(prefix)).Select(x => x.MaPhieuNhap!).ToListAsync();

    public Task<bool> TonTaiMaPhieuNhapAsync(string prefix, int nextNum) =>
        Db.Set<PhieuNhapHang>().AnyAsync(x => x.MaPhieuNhap == $"{prefix}{nextNum:D3}");

    public Task<List<string>> LayMaKhachHangAsync()
    {
        const string prefix = "KH";
        return Db.Set<KhachHang>().Where(x => x.MaKhachHang.StartsWith(prefix)).Select(x => x.MaKhachHang).ToListAsync();
    }

    public Task<bool> TonTaiMaKhachHangAsync(int nextNum)
    {
        const string prefix = "KH";
        return Db.Set<KhachHang>().AnyAsync(x => x.MaKhachHang == $"{prefix}{nextNum:D3}");
    }

    public Task<List<string>> LayMaHoaDonAsync(string prefix) =>
        Db.Set<HoaDon>().Where(x => x.MaHoaDon != null && x.MaHoaDon.StartsWith(prefix)).Select(x => x.MaHoaDon!).ToListAsync();

    public Task<bool> TonTaiMaHoaDonAsync(string prefix, int nextNum) =>
        Db.Set<HoaDon>().AnyAsync(x => x.MaHoaDon == $"{prefix}{nextNum:D3}");
}
