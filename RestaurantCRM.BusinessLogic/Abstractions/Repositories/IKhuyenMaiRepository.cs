using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>
/// Truy cập dữ liệu chương trình khuyến mãi và voucher (toàn đơn, theo loại, theo món),
/// gồm cả khóa dòng quỹ suất / voucher khi lập đơn.
/// </summary>
public interface IKhuyenMaiRepository
{
    // ── Voucher công khai (Web) ──
    Task<List<VoucherCongKhaiDto>> VoucherDonCongKhaiAsync(DateOnly today);
    Task<List<VoucherCongKhaiDto>> VoucherLoaiCongKhaiAsync(DateOnly today);
    Task<List<VoucherCongKhaiDto>> VoucherMonCongKhaiAsync(DateOnly today);
    /// <summary>Voucher toàn đơn theo mã voucher hoặc mã KM (kèm chương trình).</summary>
    Task<KmTheoDonHang?> LayVoucherDonTheoMaAsync(string searchCode);
    Task<int> DemDonDungVoucherAsync(string maKmDon);
    /// <summary>Kiểm tra khách hàng đã dùng voucher toàn đơn này trên ít nhất 1 đơn chưa hủy chưa.</summary>
    Task<bool> KhachDaDungVoucherDonAsync(string maKmDon, string maKhachHang);
    Task<KmTheoLoai?> LayVoucherLoaiTheoMaAsync(string searchCode);
    Task<int> DemSuatDungKmLoaiAsync(string maKmLoai);
    Task<KmTheoSp?> LayVoucherMonTheoMaAsync(string searchCode);
    Task<int> DemSuatDungKmSpAsync(string maKmSp);

    // ── Khi lập đơn / tính tiền giỏ hàng ──
    /// <summary>Mã KM theo món (còn hiệu lực mã) của các món, mã tăng dần.</summary>
    Task<List<string>> LayMaKmSpCanKhoaAsync(List<string?> dsMaMon);
    /// <summary>Khóa ghi lần lượt từng dòng KM theo món (đúng thứ tự danh sách).</summary>
    Task KhoaQuyKmSpAsync(List<string> spIdsToLock);
    Task<List<string>> LayMaKmLoaiCanKhoaAsync(List<string> dsMaLoai);
    Task KhoaQuyKmLoaiAsync(List<string> loaiIdsToLock);
    /// <summary>KM theo món còn hiệu lực ngày <paramref name="today"/> (kèm chương trình, chi tiết hóa đơn, không theo dõi).</summary>
    Task<List<KmTheoSp>> LayKmSpHieuLucAsync(DateOnly today);
    Task<List<KmTheoLoai>> LayKmLoaiHieuLucAsync(DateOnly today);
    /// <summary>Voucher toàn đơn theo mã (không theo dõi) – kiểm tra nhanh trước giao dịch.</summary>
    Task<KmTheoDonHang?> LayVoucherDonKhongTheoDoiAsync(string code);
    /// <summary>Voucher toàn đơn theo mã (đang theo dõi) – áp dụng vào hóa đơn.</summary>
    Task<KmTheoDonHang?> LayVoucherDonAsync(string code);
    /// <summary>Mã là ưu đãi theo loại / theo món (không phải voucher toàn đơn).</summary>
    Task<bool> LaMaTang1Async(string code);
    /// <summary>Khóa ghi dòng voucher toàn đơn đến hết giao dịch.</summary>
    Task KhoaVoucherDonAsync(string maKm);
    Task<int> DemDonDungVoucherKhiLapDonAsync(string maKm);

    // ── Quản trị chương trình ──
    /// <summary>Danh sách chương trình (mới nhất trước) kèm số mã; trạng thái hiển thị do tầng nghiệp vụ tính.</summary>
    Task<List<ChuongTrinhKhuyenMaiDto>> DanhSachChuongTrinhAsync();
    ValueTask<ChuongTrinhKhuyenMai?> TimChuongTrinhAsync(string id);
    /// <summary>Chương trình kèm các voucher và hóa đơn / chi tiết hóa đơn đã dùng.</summary>
    Task<ChuongTrinhKhuyenMai?> LayChuongTrinhKemVoucherAsync(string id);

    // ── Quản trị voucher ──
    Task<List<VoucherThoDuLieu>> VoucherDonQuanTriAsync();
    Task<List<VoucherThoDuLieu>> VoucherLoaiQuanTriAsync();
    Task<List<VoucherThoDuLieu>> VoucherMonQuanTriAsync();
    Task<bool> CoVoucherDonMaAsync(string maVoucherUpper);
    Task<bool> CoVoucherLoaiMaAsync(string maVoucherUpper);
    Task<bool> CoVoucherSpMaAsync(string maVoucherUpper);
    /// <summary>Món kèm định lượng + nguyên liệu (kiểm tra bán lỗ khi tạo voucher theo món).</summary>
    Task<MonAn?> LayMonKemDinhLuongAsync(VoucherCreateRequest req);
    /// <summary>Món của voucher theo món kèm định lượng + nguyên liệu (kiểm tra bán lỗ khi sửa).</summary>
    Task<MonAn?> LayMonKemDinhLuongAsync(KmTheoSp vSp);
    Task<KmTheoDonHang?> LayKmDonTheoIdAsync(string id);
    Task<KmTheoLoai?> LayKmLoaiTheoIdAsync(string id);
    Task<KmTheoSp?> LayKmSpTheoIdAsync(string id);
    Task<bool> CoVoucherDonMaKhacAsync(string maUpper, KmTheoDonHang vDon);
    Task<bool> CoVoucherDonMaUpperAsync(string maUpper);
    Task<bool> CoVoucherLoaiMaKhacAsync(string maUpper, KmTheoLoai vLoai);
    Task<bool> CoVoucherLoaiMaUpperAsync(string maUpper);
    Task<bool> CoVoucherSpMaKhacAsync(string maUpper, KmTheoSp vSp);
    Task<bool> CoVoucherSpMaUpperAsync(string maUpper);
    Task<KmTheoDonHang?> LayKmDonKemHoaDonAsync(string id);
    Task<KmTheoLoai?> LayKmLoaiKemChiTietAsync(string id);
    Task<KmTheoSp?> LayKmSpKemChiTietAsync(string id);
    /// <summary>Món có trạng thái không thuộc <paramref name="trangThaiLoaiTru"/>, kèm định lượng + nguyên liệu, theo tên.</summary>
    Task<List<MonAn>> DanhSachMonApDungAsync(IReadOnlyCollection<string> trangThaiLoaiTru);
    Task<List<LoaiMonRutGonDto>> DanhSachLoaiMonAsync();

    // ── Lịch sử sử dụng ──
    /// <summary>
    /// Các lượt dùng khuyến mãi (gồm cả đơn đã hủy), mới nhất trước: mỗi hóa đơn dùng voucher toàn đơn là 1 lượt,
    /// mỗi dòng chi tiết hóa đơn dùng KM theo loại / theo món là 1 lượt.
    /// Trả dữ liệu thô (kèm ngày chương trình, lượt đã dùng / tối đa của mã) để service tính trạng thái.
    /// </summary>
    Task<List<LuotDungThoDuLieu>> LichSuSuDungAsync(LichSuKhuyenMaiQuery q);

    // ── Ghi ──
    void ThemChuongTrinh(ChuongTrinhKhuyenMai ct);
    void XoaChuongTrinh(ChuongTrinhKhuyenMai ct);
    void ThemKmDon(KmTheoDonHang v);
    void ThemKmLoai(KmTheoLoai v);
    void ThemKmSp(KmTheoSp v);
    void XoaKmDon(KmTheoDonHang v);
    void XoaKmLoai(KmTheoLoai v);
    void XoaKmSp(KmTheoSp v);
    void XoaKmDon(IEnumerable<KmTheoDonHang> ds);
    void XoaKmLoai(IEnumerable<KmTheoLoai> ds);
    void XoaKmSp(IEnumerable<KmTheoSp> ds);
}

/// <summary>Truy cập dữ liệu hóa đơn, chi tiết, thanh toán, lịch sử trạng thái.</summary>
public interface IHoaDonRepository
{
    /// <summary>Món theo danh sách mã kèm định lượng + nguyên liệu (đang theo dõi) để phân tích đơn.</summary>
    Task<List<MonAn>> LayMonDeLapDonAsync(List<string> maMons);
    /// <summary>Tồn kho hiện tại theo mã nguyên liệu (không phân biệt hoa thường).</summary>
    Task<Dictionary<string, decimal>> LayTonTheoMaAsync(List<string> dsMaNl);
    /// <summary>Đơn của khách kèm thanh toán (đang theo dõi).</summary>
    Task<HoaDon?> LayDonCuaKhachKemThanhToanAsync(string id, string? maKhachHang);
    /// <summary>Đơn của khách (mới nhất trước) kèm chi tiết + món và thanh toán, không theo dõi; lọc theo nhóm trạng thái và ngày đặt nếu có.</summary>
    Task<List<HoaDon>> LichSuChiTietCuaKhachAsync(string maKhachHang, IReadOnlyCollection<string>? trangThai, IReadOnlyCollection<string>? trangThaiLoaiTru, DateTime? tuNgay);
    /// <summary>Đơn kèm chi tiết + món và thanh toán (không theo dõi).</summary>
    Task<HoaDon?> LayChiTietKhongTheoDoiAsync(string id);
    /// <summary>Khóa ghi dòng hóa đơn đến hết giao dịch và trả về trạng thái mới nhất (null nếu không có đơn).</summary>
    Task<string?> KhoaVaDocTrangThaiAsync(string maHoaDon);

    // ── Quản trị ──
    Task<List<HoaDonQuanTriDto>> DanhSachQuanTriAsync();
    Task<HoaDon?> LayChiTietQuanTriAsync(string id);
    Task<List<LichSuTrangThaiDto>> LichSuTrangThaiAsync(string id);
    /// <summary>Đơn kèm thanh toán (đang theo dõi, để cập nhật trạng thái).</summary>
    Task<HoaDon?> LayKemThanhToanAsync(string id);
    /// <summary>Nạp nhân viên phụ trách của đơn đang theo dõi.</summary>
    Task NapNhanVienAsync(HoaDon hoaDon);

    void Them(HoaDon hoaDon);
    void ThemChiTiet(ChiTietHoaDon chiTiet);
    void ThemThanhToan(ThanhToan thanhToan);
    void ThemLichSu(LichSuTrangThai lichSu);
}
