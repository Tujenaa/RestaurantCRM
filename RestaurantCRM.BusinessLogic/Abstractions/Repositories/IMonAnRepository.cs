using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>Truy cập dữ liệu món ăn và định lượng (BOM).</summary>
public interface IMonAnRepository
{
    // ── Phía bán (Web) ──
    /// <summary>Món có trạng thái không thuộc <paramref name="trangThaiLoaiTru"/>, kèm KM theo món, định lượng + nguyên liệu, loại món; lọc theo loại nếu có (không theo dõi).</summary>
    Task<List<MonAn>> DanhSachBanAsync(string? maLoai, IReadOnlyCollection<string> trangThaiLoaiTru);
    /// <summary>Như trên, của một loại (mã hoặc tên loại) (không theo dõi).</summary>
    Task<List<MonAn>> DanhSachTheoLoaiAsync(string maLoai, IReadOnlyCollection<string> trangThaiLoaiTru);
    /// <summary>Một món kèm KM theo món, định lượng + nguyên liệu, loại món.</summary>
    Task<MonAn?> LayChiTietBanAsync(string id);
    /// <summary>KM theo loại món còn hiệu lực ngày <paramref name="today"/> (kèm chương trình, chi tiết hóa đơn).</summary>
    Task<List<KmTheoLoai>> LayKmLoaiDangChayAsync(DateOnly today);
    /// <summary>Điểm sao trung bình + số lượt chấm của các món (đánh giá đang hiển thị, 1–5 sao) – một truy vấn cho cả trang.</summary>
    Task<Dictionary<string, (double DiemTrungBinh, int SoDanhGia)>> TomTatDiemAsync(IReadOnlyCollection<string> maMons);

    // ── Quản trị ──
    /// <summary>Mọi món (mã giảm dần) kèm loại, định lượng + nguyên liệu (không theo dõi).</summary>
    Task<List<MonAn>> DanhSachQuanTriAsync();
    Task<MonAn?> LayKemLoaiVaDinhLuongAsync(string id);
    /// <summary>Món kèm định lượng (đang theo dõi, để sửa).</summary>
    Task<MonAn?> LayKemDinhLuongAsync(string id);
    /// <summary>Món kèm chi tiết hóa đơn, đánh giá, KM theo món, định lượng, đáp án khảo sát + câu trả lời (để xóa).</summary>
    Task<MonAn?> LayKemLichSuAsync(string id);
    /// <summary>Đã có món trùng tên (bỏ khoảng trắng, không phân biệt hoa thường).</summary>
    Task<bool> TrungTenAsync(string tenMonNorm);
    /// <summary>Đã có món khác <paramref name="id"/> trùng tên.</summary>
    Task<bool> TrungTenKhacAsync(string id, string tenMonNormPut);
    /// <summary>Mã, tên, trạng thái của các nguyên liệu trong danh sách mã.</summary>
    Task<List<NguyenLieuRutGonDuLieu>> LayNguyenLieuTheoMaAsync(List<string> dsMaNl);
    /// <summary>Các món khác (trừ <paramref name="boQuaMaMon"/>) kèm định lượng (không theo dõi).</summary>
    Task<List<MonAn>> LayMonKhacKemDinhLuongAsync(string? boQuaMaMon);

    void Them(MonAn monAn);
    void GhiDe(MonAn monAn);
    void Xoa(MonAn monAn);
    void ThemDinhLuong(DinhLuong dinhLuong);
    void XoaDinhLuong(IEnumerable<DinhLuong> dinhLuongs);
}
