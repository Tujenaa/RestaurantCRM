using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>Truy cập dữ liệu loại món.</summary>
public interface ILoaiMonRepository
{
    /// <summary>Toàn bộ loại món (không theo dõi).</summary>
    Task<List<LoaiMon>> DanhSachAsync();
    /// <summary>Toàn bộ loại món, mã giảm dần.</summary>
    Task<List<LoaiMon>> DanhSachMaGiamDanAsync();
    /// <summary>Đã có loại món trùng mã với <paramref name="loaiMon"/>.</summary>
    Task<bool> TrungMaAsync(LoaiMon loaiMon);
    /// <summary>Loại món kèm danh sách món thuộc loại (đang theo dõi).</summary>
    Task<LoaiMon?> LayKemMonAnAsync(string id);
    bool TonTai(string id);
    void Them(LoaiMon loaiMon);
    /// <summary>Gắn và đánh dấu sửa toàn bộ cột (Update).</summary>
    void GhiDe(LoaiMon loaiMon);
    void Xoa(LoaiMon loaiMon);
}

/// <summary>Truy cập dữ liệu nhà cung cấp.</summary>
public interface INhaCungCapRepository
{
    /// <summary>Danh sách theo trạng thái ("Active" gồm cả rỗng/null), mã giảm dần.</summary>
    Task<List<NhaCungCap>> DanhSachAsync(string? trangThai);
    /// <summary>Tìm theo khóa (đang theo dõi).</summary>
    ValueTask<NhaCungCap?> TimAsync(string id);
    Task<bool> CoPhieuNhapAsync(string id);
    bool TonTai(string id);
    void Them(NhaCungCap nhaCungCap);
    void GhiDe(NhaCungCap nhaCungCap);
    void Xoa(NhaCungCap nhaCungCap);
}

/// <summary>Truy cập dữ liệu danh mục nguyên vật liệu.</summary>
public interface INguyenLieuRepository
{
    /// <summary>Danh sách (lọc trạng thái nếu có), sắp theo tên, không theo dõi.</summary>
    Task<List<NguyenLieu>> DanhSachAsync(string? trangThai);
    Task<NguyenLieu?> LayKhongTheoDoiAsync(string id);
    Task<bool> TonTaiMaAsync(string maNl);
    ValueTask<NguyenLieu?> TimAsync(string id);
    /// <summary>Nguyên liệu kèm định lượng và chi tiết phiếu nhập (đang theo dõi).</summary>
    Task<NguyenLieu?> LayKemLichSuAsync(string id);
    Task<bool> CoSoKhoAsync(string id);
    void Them(NguyenLieu nguyenLieu);
    void Xoa(NguyenLieu nguyenLieu);
}
