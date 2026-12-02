using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>
/// Truy vấn phục vụ thống kê / báo cáo. Đơn "hoàn tất" và ngày ghi nhận (NgayHoanTat ?? NgayDat) lọc ngay trong truy vấn
/// như trước; phần tính toán (quý, giá vốn, hao hụt, phân bổ voucher) ở tầng nghiệp vụ.
/// </summary>
public interface IThongKeRepository
{
    /// <summary>Ngày ghi nhận và tổng thanh toán của đơn hoàn tất trong [startDate, endDate).</summary>
    Task<List<DoanhThuNgayDuLieu>> DoanhThuDonHoanTatAsync(DateTime startDate, DateTime endDate);
    /// <summary>Các dòng món của đơn hoàn tất (mã, tên, số lượng).</summary>
    Task<List<MonDaBanDuLieu>> DongMonDaBanAsync();

    // ── Dashboard ──
    Task<int> DemMonAnAsync();
    Task<int> DemNhaCungCapAsync();
    Task<int> DemPhieuNhapTuAsync(DateTime startOfMonth);
    Task<int> DemNhanVienAsync();
    Task<List<double?>> TongThanhToanDonHoanTatAsync(DateTime startOfDay, DateTime endOfDay);
    Task<int> DemDonChoXuLyAsync();
    Task<int> DemDonDangGiaoAsync();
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
    /// <summary>Đơn hoàn tất kèm chi tiết, món, loại món (không theo dõi).</summary>
    Task<List<HoaDon>> DonHoanTatKemMonAsync();

    // ── Báo cáo quý ──
    Task<List<int>> NamCoHoaDonAsync();
    /// <summary>Đơn hoàn tất trong năm kèm nhân viên + vai trò, chi tiết + món + loại món + định lượng + nguyên liệu (không theo dõi).</summary>
    Task<List<HoaDon>> DonHoanTatTrongNamAsync(DateTime startDate, DateTime endDate);
    Task<List<KiemKeAmDuLieu>> KiemKeAmTrongNamAsync(DateTime startDate, DateTime endDate);
    Task<List<DonHuyDuLieu>> DonHuyTrongNamAsync(DateTime startDate, DateTime endDate);
    /// <summary>Dòng sổ kho XUAT_BAN / HOAN_HUY của các đơn hủy.</summary>
    Task<List<SoKhoDonHuyDuLieu>> SoKhoDonHuyAsync(List<string> dsMaDonHuy);
    Task<List<NhanVien>> NhanVienKemVaiTroAsync();
    Task<List<MonAn>> MonAnKemLoaiAsync();
}
