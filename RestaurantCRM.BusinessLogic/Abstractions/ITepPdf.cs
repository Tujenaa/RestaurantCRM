using RestaurantCRM.BusinessLogic.DTOs;

namespace RestaurantCRM.BusinessLogic.Abstractions;

/// <summary>Tạo file PDF ở mức hạ tầng (DataAccess cài đặt bằng thư viện PDF).</summary>
public interface ITepPdf
{
    /// <summary>Bảng dữ liệu khổ A4 (tự xoay ngang khi nhiều cột), header bảng lặp mỗi trang, có số trang.</summary>
    byte[] GhiBang(BangDuLieu bang);

    /// <summary>Hóa đơn bán hàng khổ A4.</summary>
    byte[] GhiHoaDon(HoaDonQuanTriChiTietDto hoaDon, string tenNhaHang);
}
