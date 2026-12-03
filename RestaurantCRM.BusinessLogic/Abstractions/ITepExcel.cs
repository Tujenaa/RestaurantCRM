using RestaurantCRM.BusinessLogic.DTOs;

namespace RestaurantCRM.BusinessLogic.Abstractions;

/// <summary>
/// Đọc / ghi file Excel (.xlsx) ở mức hạ tầng (DataAccess cài đặt bằng thư viện Excel).
/// Tầng nghiệp vụ chỉ làm việc với <see cref="BangDuLieu"/> và mảng chuỗi, không phụ thuộc thư viện.
/// </summary>
public interface ITepExcel
{
    /// <summary>Ghi bảng ra file .xlsx (dòng tiêu đề, dòng phụ đề, header, dữ liệu, ghi chú cuối).</summary>
    byte[] Ghi(BangDuLieu bang);

    /// <summary>
    /// Đọc sheet đầu tiên thành các dòng chuỗi (đủ số cột của vùng dữ liệu, ô trống = "").
    /// Ô số trả về dạng invariant, ô ngày trả về ISO-8601. Phần tử thứ nhất của bộ là số dòng thực trong file.
    /// File không đúng định dạng → ném <see cref="InvalidDataException"/>.
    /// </summary>
    List<(int SoDong, string[] GiaTri)> Doc(Stream tep, int toiDaDong);
}
