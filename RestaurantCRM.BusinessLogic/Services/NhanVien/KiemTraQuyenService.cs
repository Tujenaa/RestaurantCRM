using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services;

/// <summary>Trạng thái hoạt động và tập mã quyền hiện tại của nhân viên đọc trực tiếp từ CSDL.</summary>
public sealed record TrangThaiQuyenNhanVien(bool HopLe, HashSet<string> Quyen)
{
    public static readonly TrangThaiQuyenNhanVien KhongHopLe = new(false, new HashSet<string>(StringComparer.OrdinalIgnoreCase));

    public bool CoQuyen(params string[] maQuyens) =>
        HopLe && (maQuyens.Length == 0 || maQuyens.Any(q => Quyen.Contains(q)));
}

/// <summary>Kiểm tra trạng thái Active và danh sách quyền VAI_TRO_QUYEN cho lớp API (đúng chuẩn 3 lớp).</summary>
public interface IKiemTraQuyenService
{
    Task<TrangThaiQuyenNhanVien> LayTrangThaiVaQuyenAsync(string? maNhanVien);
}

public class KiemTraQuyenService : IKiemTraQuyenService
{
    private readonly INhanVienRepository _nhanVien;

    public KiemTraQuyenService(INhanVienRepository nhanVien)
    {
        _nhanVien = nhanVien;
    }

    public async Task<TrangThaiQuyenNhanVien> LayTrangThaiVaQuyenAsync(string? maNhanVien)
    {
        if (string.IsNullOrWhiteSpace(maNhanVien))
            return TrangThaiQuyenNhanVien.KhongHopLe;

        var (tonTai, dangHoatDong, quyen) = await _nhanVien.LayQuyenHoatDongAsync(maNhanVien.Trim());
        if (!tonTai || !dangHoatDong)
            return TrangThaiQuyenNhanVien.KhongHopLe;

        return new TrangThaiQuyenNhanVien(true, new HashSet<string>(quyen, StringComparer.OrdinalIgnoreCase));
    }
}
