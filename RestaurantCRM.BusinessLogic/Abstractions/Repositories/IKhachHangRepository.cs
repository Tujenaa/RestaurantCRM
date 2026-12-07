using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>Truy cập dữ liệu khách hàng (phía khách và phía quản trị).</summary>
public interface IKhachHangRepository
{
    // ── Đọc ──
    /// <summary>
    /// Danh sách quản trị: tìm theo mã/tên/SĐT/email, lọc trạng thái, kèm số đơn và tổng chi tiêu
    /// (chỉ cộng đơn có trạng thái trong <paramref name="trangThaiTinhChiTieu"/>).
    /// </summary>
    Task<List<KhachHangQuanTriDto>> DanhSachQuanTriAsync(string? search, string? trangThai, IReadOnlyCollection<string> trangThaiTinhChiTieu);
    /// <summary>Danh sách nhẹ khách hàng đang hoạt động (Active) cho popup tra cứu nhanh ở màn Tạo đơn.</summary>
    Task<List<KhachHangTraCuuItemDto>> TraCuuNhanhAsync(string? search, IReadOnlyCollection<string> trangThaiTinhChiTieu);
    /// <summary>Thông tin + thống kê + lịch sử đánh giá/khảo sát/hóa đơn của khách (truy vấn tách).</summary>
    Task<KhachHangChiTietDuLieu?> LayChiTietQuanTriAsync(string id, IReadOnlyCollection<string> trangThaiTinhChiTieu);
    /// <summary>Các dòng món đã mua trong các đơn có trạng thái trong <paramref name="trangThaiDon"/> của khách.</summary>
    Task<List<MonDaMuaDuLieu>> LayMonDaMuaAsync(string id, IReadOnlyCollection<string> trangThaiDon);
    Task<int> DemDonTheoTrangThaiAsync(string id, IReadOnlyCollection<string> trangThaiDon);
    /// <summary>Mã các món khách đã ♥ trong hồ sơ sở thích.</summary>
    Task<List<string>> LayMaMonYeuThichAsync(string id);
    /// <summary>Phiếu hồ sơ sở thích của khách kèm câu trả lời, câu hỏi, đáp án, món.</summary>
    Task<PhieuTraLoi?> LayPhieuSoThichAsync(string id);
    Task<bool> TonTaiAsync(string id);
    /// <summary>Tìm theo khóa (đang theo dõi).</summary>
    ValueTask<KhachHang?> TimAsync(string id);
    Task<KhachHang?> LayKhongTheoDoiAsync(string id);
    /// <summary>Khách kèm hóa đơn, đánh giá, phiếu trả lời, đối tượng khảo sát (đang theo dõi).</summary>
    Task<KhachHang?> LayKemDuLieuLienQuanAsync(string id);
    /// <summary>Khách theo email hoặc số điện thoại (đăng nhập).</summary>
    Task<KhachHang?> LayTheoLienHeAsync(LoginRequest request);
    /// <summary>Khách theo đúng số điện thoại (không theo dõi) – tra cứu ở form tạo đơn.</summary>
    Task<KhachHang?> LayTheoSoDienThoaiAsync(string sdt);
    /// <summary>Trạng thái của khách (TonTai = false nếu không có khách).</summary>
    Task<(bool TonTai, string? TrangThai)> LayTrangThaiAsync(string? maKhachHang);

    // ── Kiểm tra trùng ──
    Task<bool> TrungEmailAsync(string email);
    Task<bool> TrungSdtAsync(string sdt);
    /// <summary>Email đã thuộc khách khác (khác <paramref name="id"/>).</summary>
    Task<bool> TrungEmailKhacAsync(string email, string id);
    Task<bool> TrungSdtKhacAsync(string sdt, string id);
    Task<bool> TrungSoDienThoaiKhacAsync(string soDienThoai, string id);
    Task<bool> TrungMaAsync(KhachHang khachHang);

    // ── Ghi ──
    void Them(KhachHang khachHang);
    void Xoa(KhachHang khachHang);
}
