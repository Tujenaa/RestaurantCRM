using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>
    /// Sổ kho (nơi duy nhất thay đổi NGUYEN_LIEU.soLuongTon) + nghiệp vụ màn hình kho (AdminKhoController).
    /// Hàm tính toán thuần (GiaVonNguyenLieu, GiaVonMon, TinhSoSuatKhaDung, TaoMaChungTu) vẫn là static trên <see cref="KhoService"/>.
    /// </summary>
    public interface IKhoService
    {
        // ---- Sổ kho (dùng bởi HoaDon, AdminHoaDon, PhieuNhap, KiemKe)
        Task<string?> TimMaNhanVienAsync(string? maHoacTenDangNhap);
        Task<string?> KhoaHoaDonAsync(string maHoaDon);
        Task<KhoService.KetQuaXuat> XuatChoHoaDonAsync(string maHoaDon, IReadOnlyDictionary<string, decimal> canDung, string? maNhanVien);
        Task<int> HoanTheoHoaDonAsync(string maHoaDon, string? maNhanVien, string? ghiChu = null);
        Task<string?> NhapAsync(string maNl, decimal soLuong, double donGia, string maPhieuNhap, string? maNhanVien, string? ghiChu);
        Task<KhoService.KetQuaKiemKe> KiemKeAsync(string maNl, decimal tonThucTe, string maChungTu, string? maNhanVien, string? lyDo);

        // ---- Trạng thái món tự động theo tồn kho (InStock ↔ OutOfStock; Discontinued không bao giờ tự đổi)
        // Thay đổi tồn qua sổ kho tự được ghi nhận; caller gọi DongBoSauGiaoDichAsync() SAU CommitAsync() (tránh deadlock).
        void DanhDauNguyenLieuCanDongBo(string maNl);
        void DanhDauMonCanDongBo(string maMon);
        Task DongBoSauGiaoDichAsync();

        // ---- AdminKhoController
        /// <summary>AdminKhoController.GetTonKho</summary>
        Task<List<TonKhoDto>> DanhSachTonKhoAsync();

        /// <summary>AdminKhoController.KiemKe</summary>
        Task<KetQua<KiemKeKetQua>> LapPhieuKiemKeAsync(KiemKeRequest request);

        /// <summary>AdminKhoController.TheKho</summary>
        Task<KetQua<TheKhoDto>> TheKhoAsync(string maNguyenLieu, DateTime? tuNgay, DateTime? denNgay);

        /// <summary>AdminKhoController.DoiSoat</summary>
        Task<DoiSoatDto> DoiSoatAsync();
    }
}
