using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>Truy cập dữ liệu khảo sát, câu hỏi, tùy chọn, phiếu trả lời, đối tượng và hồ sơ sở thích.</summary>
public interface IKhaoSatRepository
{
    // ── Hồ sơ sở thích ──
    /// <summary>Bộ hồ sơ sở thích kèm câu hỏi, đáp án và món của đáp án (đang theo dõi), null nếu chưa tạo.</summary>
    Task<KhaoSat?> LayBoSoThichAsync();
    Task<string?> LayMaBoSoThichAsync();
    /// <summary>Phiếu của khách trong bộ <paramref name="bo"/> kèm câu trả lời.</summary>
    Task<PhieuTraLoi?> LayPhieuKemCauTraLoiAsync(KhaoSat bo, string? maKhachHang);
    /// <summary>Mã món khách đang ♥ trong câu <paramref name="cauMon"/>.</summary>
    Task<List<string>> LayMaMonYeuThichAsync(CauHoiKhaoSat cauMon, string? maKhachHang);
    /// <summary>Phiếu sở thích của khách kèm câu trả lời (để xóa khách).</summary>
    Task<List<PhieuTraLoi>> LayPhieuSoThichCuaKhachAsync(string maKhachHang);
    Task<MonAn?> LayMonAsync(string maMon);

    // ── Khảo sát phía khách ──
    /// <summary>Khảo sát đang mở theo mã trong yêu cầu, kèm đối tượng và câu hỏi + tùy chọn.</summary>
    Task<KhaoSat?> LayKhaoSatMoDeTraLoiAsync(SurveyAnswerRequest request);
    Task<bool> DaGuiPhieuAsync(SurveyAnswerRequest request);
    /// <summary>Khảo sát thường đang mở kèm câu hỏi và đối tượng, mới nhất trước.</summary>
    Task<List<KhaoSat>> DanhSachKhaoSatMoAsync();
    Task<List<string?>> LayMaKhaoSatDaTraLoiAsync(string? maKhachHang);
    /// <summary>Phiếu khảo sát thường của khách, mới nhất trước.</summary>
    Task<List<PhieuTraLoi>> LichSuPhieuAsync(string maKhachHang);
    Task<Dictionary<string, string?>> LayTieuDeTheoMaAsync(List<string?> maKs);
    /// <summary>Khảo sát thường đang mở kèm câu hỏi + tùy chọn và đối tượng.</summary>
    Task<KhaoSat?> LayKhaoSatMoChiTietAsync(string id);

    // ── Quản trị khảo sát ──
    /// <summary>Danh sách khảo sát thường (tìm theo mã/tiêu đề, lọc trạng thái đã chuẩn hóa <paramref name="tt"/>).</summary>
    Task<List<KhaoSatQuanTriDto>> DanhSachQuanTriAsync(string? search, string? tt);
    Task<KhaoSat?> LayKemCauHoiTuyChonMonAsync(string id);
    Task<KhaoSat?> LayKemCauHoiTuyChonAsync(string id);
    ValueTask<KhaoSat?> TimAsync(string id);
    Task<bool> TonTaiAsync(string id);
    Task<int> DemPhieuAsync(string id);
    Task<int> DemDoiTuongAsync(string id);
    Task<bool> CoPhieuAsync(string id);
    /// <summary>Trạng thái và cờ hồ sơ sở thích của khảo sát (null nếu không có).</summary>
    Task<(string? TrangThai, bool LaSoThich)?> LayTrangThaiAsync(string maKhaoSat);
    Task<bool> CoPhieuTheoMaAsync(string maKhaoSat);
    Task<List<string?>> LayMaCauHoiDaCoTraLoiAsync(string id);
    Task<List<string>> LayMaTuyChonDaChonAsync(string id);
    Task<bool> TonTaiNhanVienAsync(string maNhanVien);
    Task<bool> TonTaiNhanVienMaNVAsync(string maNV);
    Task<List<string>> LayMaKhaoSatAsync();
    Task<List<string>> LayMaCauHoiAsync();
    Task<List<string>> LayMaTuyChonAsync();
    Task<List<string>> LayMaDoiTuongAsync();
    Task<List<CauHoiKhaoSat>> LayCauHoiKemTuyChonCuaKhaoSatAsync(string id);
    Task<List<DoiTuongKhaoSat>> LayDoiTuongCuaKhaoSatAsync(string id);
    Task<CauHoiKhaoSat?> LayCauHoiKemTuyChonAsync(string cauHoiId, string id);
    Task<bool> CauHoiTonTaiAsync(string cauHoiId, string id);
    Task<bool> CauHoiDaCoTraLoiAsync(string cauHoiId);
    /// <summary>Có phiếu đang chọn hơn 1 đáp án ở câu hỏi.</summary>
    Task<bool> CoPhieuNhieuDapAnAsync(string cauHoiId);
    /// <summary>Mã tùy chọn đầu tiên trong <paramref name="maXoa"/> đã có người chọn (null nếu không có).</summary>
    Task<string?> LayTuyChonDaChonAsync(List<string> maXoa);
    Task<TuyChonCauHoi?> LayTuyChonKemMonAsync(string tuyChonId, string cauHoiId);
    /// <summary>Bộ khảo sát đã có câu "Món yêu thích" khác câu hiện tại.</summary>
    Task<bool> CoCauMonYeuThichKhacAsync(KhaoSat khaoSat, string? maCauHoiHienTai);
    Task<List<MonAn>> LayMonTheoMaAsync(List<string> maMons);
    Task<List<DapAnSoThichDuLieu>> LayDapAnSoThichAsync();
    Task<List<KhachCoPhieuSoThichDuLieu>> LayKhachCoPhieuSoThichAsync();
    Task<List<string>> LayKhachDaTraLoiAsync(string id);
    Task<List<string>> LayKhachDaTraLoiKhacNhauAsync(string id);
    Task<List<DoiTuongKhaoSatDuLieu>> LayDoiTuongKemKhachAsync(string id);
    Task<List<string>> LayMaKhachHopLeAsync(List<string> yeuCau);
    Task<List<string>> LayTenKhachAsync(List<string> viDu);
    Task<List<KhaoSatAnswerItem>> LayCauTraLoiThongKeAsync(string id);

    // ── Ghi ──
    void ThemKhaoSat(KhaoSat khaoSat);
    void GhiDeKhaoSat(KhaoSat khaoSat);
    void XoaKhaoSat(KhaoSat khaoSat);
    void ThemCauHoi(CauHoiKhaoSat cauHoi);
    void XoaCauHoi(CauHoiKhaoSat cauHoi);
    void XoaCauHoi(IEnumerable<CauHoiKhaoSat> cauHois);
    void ThemTuyChon(TuyChonCauHoi tuyChon);
    void GhiDeTuyChon(TuyChonCauHoi tuyChon);
    void XoaTuyChon(IEnumerable<TuyChonCauHoi> tuyChons);
    void ThemDoiTuong(DoiTuongKhaoSat doiTuong);
    void XoaDoiTuong(IEnumerable<DoiTuongKhaoSat> doiTuongs);
    void ThemPhieu(PhieuTraLoi phieu);
    void XoaPhieu(PhieuTraLoi phieu);
    void XoaPhieu(IEnumerable<PhieuTraLoi> phieus);
    void ThemCauTraLoi(CauTraLoi cauTraLoi);
    void XoaCauTraLoi(CauTraLoi cauTraLoi);
    void XoaCauTraLoi(IEnumerable<CauTraLoi> cauTraLois);
}
