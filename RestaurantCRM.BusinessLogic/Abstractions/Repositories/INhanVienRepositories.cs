using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>Truy cập dữ liệu nhân viên (quản trị và đăng nhập).</summary>
public interface INhanVienRepository
{
    /// <summary>Danh sách nhân viên kèm vai trò + quyền, lọc theo từ khóa / vai trò / trạng thái, mã giảm dần.</summary>
    Task<List<NhanVien>> DanhSachAsync(string? search, string? maVaiTro, string? trangThai);
    /// <summary>Đã có tên đăng nhập (so không phân biệt hoa thường) – <paramref name="username"/> đã chuẩn hóa chữ thường.</summary>
    Task<bool> TrungTenDangNhapAsync(string username);
    /// <summary>Các mã nhân viên bắt đầu bằng "NV".</summary>
    Task<List<string>> LayMaNhanVienAsync();
    Task<bool> TonTaiMaAsync(string maNV);
    /// <summary>Nhân viên theo mã (đang theo dõi).</summary>
    Task<NhanVien?> LayAsync(string id);
    /// <summary>Nhân viên theo tên đăng nhập kèm vai trò + quyền (đăng nhập).</summary>
    Task<NhanVien?> LayDeDangNhapAsync(AdminLoginRequest request);
    /// <summary>Kiểm tra nhân viên còn tồn tại, đang Active và lấy danh sách mã quyền từ VAI_TRO_QUYEN.</summary>
    Task<(bool TonTai, bool DangHoatDong, List<string> Quyen)> LayQuyenHoatDongAsync(string maNhanVien);
    void Them(NhanVien nhanVien);
    void GhiDe(NhanVien nhanVien);
}

/// <summary>Truy cập dữ liệu vai trò và phân quyền.</summary>
public interface IVaiTroRepository
{
    /// <summary>Danh mục quyền, sắp theo nhóm rồi mã.</summary>
    Task<List<Quyen>> DanhMucQuyenAsync();
    /// <summary>Vai trò kèm nhân viên và quyền, sắp theo mã.</summary>
    Task<List<VaiTro>> DanhSachAsync();
    Task<bool> TonTaiMaAsync(string ma);
    /// <summary>Vai trò kèm quyền (đang theo dõi).</summary>
    Task<VaiTro?> LayKemQuyenAsync(string id);
    /// <summary>Vai trò kèm nhân viên và quyền (đang theo dõi).</summary>
    Task<VaiTro?> LayKemNhanVienVaQuyenAsync(string id);
    void Them(VaiTro vaiTro);
    void GhiDe(VaiTro vaiTro);
    void Xoa(VaiTro vaiTro);
    void ThemQuyen(VaiTroQuyen quyen);
    void XoaQuyen(VaiTroQuyen quyen);
}
