using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>Truy cập dữ liệu đánh giá (phía khách và phía quản trị).</summary>
public interface IDanhGiaRepository
{
    // ── Phía khách ──
    /// <summary>Lượt chấm/nhận xét riêng của một món thuộc đánh giá đang hiển thị, mới nhất trước.</summary>
    Task<List<DanhGiaMonDto>> TheoMonAsync(string maMon);
    /// <summary>Lịch sử đánh giá của khách (kể cả đã ẩn), mới nhất trước.</summary>
    Task<List<DanhGiaKhachHangDto>> TheoKhachHangAsync(string maKhachHang);
    Task<List<string>> DonHangDaDanhGiaAsync(string maKhachHang);
    Task<bool> DaDanhGiaDonAsync(string maHoaDon);
    /// <summary>Mã khách hàng chủ sở hữu của đơn (TonTai = false nếu không có đơn).</summary>
    Task<(bool TonTai, string? MaKhachHang)> LayChuSoHuuDonAsync(string maHoaDon);
    /// <summary>Đánh giá của đơn kèm khách, chi tiết món + món, trả lời + nhân viên.</summary>
    Task<DanhGia?> LayDanhGiaDonDayDuAsync(string maHoaDon);
    /// <summary>Khách và trạng thái của đơn cần đánh giá (TonTai = false nếu không có đơn).</summary>
    Task<(bool TonTai, string? MaKhachHang, string? TrangThai)> LayHoaDonDeDanhGiaAsync(OrderReviewBatchRequest request);
    Task<bool> DaDanhGiaAsync(OrderReviewBatchRequest request);
    /// <summary>Mã món (không trùng) có trong đơn.</summary>
    Task<List<string>> LayMonTrongDonAsync(string maHoaDon);
    /// <summary>Đánh giá của đơn kèm chi tiết món (đang theo dõi, để sửa).</summary>
    Task<DanhGia?> LayDanhGiaDeSuaAsync(UpdateOrderReviewRequest request);

    // ── Quản trị ──
    Task<List<ChiTietDanhGiaPhanTichDuLieu>> LayChiTietPhanTichAsync();
    /// <summary>Danh sách quản trị theo trạng thái lọc hợp lệ, số sao (1–5) và từ khóa.</summary>
    Task<List<DanhGiaQuanTriDto>> DanhSachQuanTriAsync(string? search, string? trangThai, int? soSao);
    ValueTask<DanhGia?> TimAsync(string id);
    Task<bool> DaCoTraLoiAsync(string id);
    Task<TraLoiDanhGia?> LayTraLoiAsync(string maTraLoi, string id);
    /// <summary>Trạng thái và vai trò của nhân viên trả lời (TonTai = false nếu không có).</summary>
    Task<(bool TonTai, string? TrangThai, string? MaVaiTro)> LayNhanVienTraLoiAsync(string maNhanVien);

    void Them(DanhGia danhGia);
    void ThemChiTiet(ChiTietDanhGia chiTiet);
    void ThemTraLoi(TraLoiDanhGia traLoi);
    void XoaTraLoi(TraLoiDanhGia traLoi);
}
