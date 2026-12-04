using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>
/// Truy vấn phục vụ thống kê / báo cáo. Trạng thái đơn được tính do tầng nghiệp vụ truyền vào (TrangThaiHoaDon);
/// ngày ghi nhận (NgayHoanTat ?? NgayDat) lọc trong truy vấn; phần tính toán (quý, giá vốn, hao hụt, phân bổ voucher) ở tầng nghiệp vụ.
/// </summary>
public interface IThongKeRepository
{
    /// <summary>Ngày ghi nhận và tổng thanh toán của các đơn có trạng thái trong <paramref name="trangThai"/>, ghi nhận trong [startDate, endDate).</summary>
    Task<List<DoanhThuNgayDuLieu>> DoanhThuTheoTrangThaiAsync(DateTime startDate, DateTime endDate, IReadOnlyCollection<string> trangThai);
    /// <summary>Các dòng món (mã, tên, số lượng) của đơn có trạng thái trong <paramref name="trangThai"/>.</summary>
    Task<List<MonDaBanDuLieu>> DongMonDaBanAsync(IReadOnlyCollection<string> trangThai);

    // ── Dashboard ──
    Task<int> DemMonAnAsync();
    Task<int> DemNhaCungCapAsync();
    Task<int> DemPhieuNhapTuAsync(DateTime startOfMonth);
    Task<int> DemNhanVienAsync();
    Task<List<double?>> TongThanhToanTheoTrangThaiAsync(DateTime startOfDay, DateTime endOfDay, IReadOnlyCollection<string> trangThai);
    Task<int> DemDonTheoTrangThaiAsync(IReadOnlyCollection<string> trangThai);
    Task<int> DemKhachHangAsync();
    Task<bool> CoDanhGiaAsync();
    Task<double?> DiemDanhGiaTrungBinhAsync();
    Task<int> DemDanhGiaAsync();
    /// <summary>Số đánh giá khách sửa sau lần trả lời gần nhất của nhà hàng.</summary>
    Task<int> DemDanhGiaSuaSauPhanHoiAsync();
    /// <summary>Số khảo sát thường (không tính hồ sơ sở thích) đang mở.</summary>
    Task<int> DemKhaoSatDangMoAsync();

    // ── Phân tích khách hàng ──
    Task<List<KhachHangNhanKhauDuLieu>> KhachHangNhanKhauAsync();
    /// <summary>Đơn có trạng thái trong <paramref name="trangThai"/> kèm chi tiết, món, loại món (không theo dõi).</summary>
    Task<List<HoaDon>> DonKemMonTheoTrangThaiAsync(IReadOnlyCollection<string> trangThai);

    // ── Báo cáo quý ──
    Task<List<int>> NamCoHoaDonAsync();
    /// <summary>Đơn có trạng thái trong <paramref name="trangThai"/> ghi nhận trong khoảng ngày, kèm nhân viên + vai trò, chi tiết + món + loại món + định lượng + nguyên liệu (không theo dõi).</summary>
    Task<List<HoaDon>> DonTheoTrangThaiTrongKhoangAsync(DateTime startDate, DateTime endDate, IReadOnlyCollection<string> trangThai);
    Task<List<KiemKeAmDuLieu>> KiemKeAmTrongNamAsync(DateTime startDate, DateTime endDate);
    /// <summary>Mã và ngày đặt của các đơn có trạng thái trong <paramref name="trangThai"/>, đặt trong khoảng ngày.</summary>
    Task<List<DonHuyDuLieu>> DonTheoTrangThaiDatTrongKhoangAsync(DateTime startDate, DateTime endDate, IReadOnlyCollection<string> trangThai);
    /// <summary>Dòng sổ kho XUAT_BAN / HOAN_HUY của các đơn hủy.</summary>
    Task<List<SoKhoDonHuyDuLieu>> SoKhoDonHuyAsync(List<string> dsMaDonHuy);
    Task<List<NhanVien>> NhanVienKemVaiTroAsync();
    Task<List<MonAn>> MonAnKemLoaiAsync();
}
