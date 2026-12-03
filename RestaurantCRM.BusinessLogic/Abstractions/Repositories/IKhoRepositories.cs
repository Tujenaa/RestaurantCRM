using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>
/// Truy cập dữ liệu sổ kho / tồn kho. Khóa dòng (UPDATE giữ nguyên giá trị để lấy X lock đến hết giao dịch)
/// và ghi tồn bằng câu UPDATE trực tiếp nằm ở đây; quy tắc (thứ tự khóa, đủ tồn, tồn không âm, giá vốn) ở tầng nghiệp vụ.
/// </summary>
public interface IKhoRepository
{
    /// <summary>Mã nhân viên đang hoạt động theo mã hoặc tên đăng nhập <paramref name="key"/> (null nếu không có).</summary>
    Task<string?> TimMaNhanVienHoatDongAsync(string key);
    /// <summary>Khóa ghi dòng nguyên liệu rồi đọc số liệu mới nhất (null nếu không có nguyên liệu).</summary>
    Task<TonKhoHienTai?> KhoaVaDocTonAsync(string maNl);
    /// <summary>
    /// Ghi tồn mới cho nguyên liệu đã khóa bằng câu UPDATE: kèm giá vốn bình quân nếu có <paramref name="giaVonMoi"/>,
    /// kèm giá nhập gần nhất nếu có cả <paramref name="giaNhapMoi"/>.
    /// </summary>
    Task CapNhatTonAsync(TonKhoHienTai nl, decimal tonSau, double? giaVonMoi, double? giaNhapMoi);
    /// <summary>Các dòng sổ kho XUAT_BAN / HOAN_HUY của chứng từ (mã nguyên liệu, loại, số lượng, đơn giá).</summary>
    Task<List<(string MaNguyenLieu, string Loai, decimal SoLuong, double? DonGia)>> LaySoKhoXuatHoanAsync(string maHoaDon);
    void ThemLichSu(LichSuKho lichSu);

    // ── Màn hình kho ──
    Task<List<TonKhoDto>> DanhSachTonKhoAsync();
    /// <summary>Thông tin nguyên liệu cho thẻ kho (null nếu không có).</summary>
    Task<(string MaNguyenLieu, string TenNguyenLieu, string DonViTinh, decimal SoLuongTon)?> LayNguyenLieuTheKhoAsync(string maNguyenLieu);
    /// <summary>Các dòng sổ kho của nguyên liệu trong khoảng ngày (nếu có), theo thời gian.</summary>
    Task<List<TheKhoDongDto>> LayTheKhoAsync(string maNguyenLieu, DateTime? tuNgay, DateTime? denNgay);
    /// <summary>Nguyên liệu có tồn kho khác tổng sổ kho.</summary>
    Task<List<DoiSoatDongDto>> LayNguyenLieuLechSoAsync();
}

/// <summary>Truy cập dữ liệu phiếu nhập hàng.</summary>
public interface IPhieuNhapRepository
{
    Task<List<PhieuNhapDto>> DanhSachAsync();
    /// <summary>Phiếu nhập kèm nhà cung cấp, nhân viên, chi tiết + nguyên liệu (không theo dõi).</summary>
    Task<PhieuNhapHang?> LayChiTietAsync(string id);
    /// <summary>Tên và trạng thái nhà cung cấp của phiếu (TonTai = false nếu không có).</summary>
    Task<(bool TonTai, string? TenNhaCungCap, string? TrangThai)> LayNhaCungCapAsync(PhieuNhapCreateRequest request);
    Task<List<NguyenLieuRutGonDuLieu>> LayNguyenLieuTheoMaAsync(List<string> dsMaNl);
    /// <summary>Món đang OutOfStock có dùng một trong các nguyên liệu vừa nhập (kèm định lượng + nguyên liệu).</summary>
    Task<List<MonAn>> LayMonHetHangDungNguyenLieuAsync(List<string> maNlDaNhap);
    /// <summary>Chuyển các món sang InStock bằng câu UPDATE.</summary>
    Task MoBanLaiAsync(List<string?> maMonMoBanLai);
    void Them(PhieuNhapHang phieuNhap);
    void ThemChiTiet(ChiTietPhieuNhap chiTiet);
}
