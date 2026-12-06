using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Giỏ hàng &amp; đơn hàng phía khách / nhân viên bán hàng (HoaDonController).</summary>
    public interface IHoaDonService
    {
        /// <summary>HoaDonController.KiemTraGioHang</summary>
        Task<CartCheckResult> KiemTraGioHangAsync(CartCheckRequest request);

        /// <summary>HoaDonController.TinhTienGioHang</summary>
        Task<CartPreviewResult> TinhTienGioHangAsync(CartPreviewRequest request, string? maKhachHang = null);

        /// <summary>HoaDonController.CreateOrder. <paramref name="maTuToken"/> = User.MaNguoiDung(), <paramref name="laNhanVien"/> = User.IsInRole(NhanVien).</summary>
        Task<KetQua<TaoDonKetQua>> TaoDonAsync(OrderRequest request, string? maTuToken, bool laNhanVien);

        /// <summary>HoaDonController.CancelOrder. <paramref name="maKhachHang"/> = User.MaNguoiDung().</summary>
        Task<KetQua<string>> HuyDonAsync(string id, string? maKhachHang);

        /// <summary>HoaDonController.GetLichSuTrang – lịch sử đơn kèm chi tiết, đã lọc + phân trang.</summary>
        Task<KetQua<KetQuaTrang<DonHangChiTietDto>>> LichSuTrangAsync(string maKhachHang, bool laNhanVien, string? maNguoiDung, TruyVanLichSuDon tv);

        /// <summary>HoaDonController.GetChiTietHoaDon</summary>
        Task<KetQua<DonHangChiTietDto>> ChiTietAsync(string id, bool laNhanVien, string? maNguoiDung);
    }
}
