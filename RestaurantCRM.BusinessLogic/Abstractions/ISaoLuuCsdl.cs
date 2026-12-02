namespace RestaurantCRM.BusinessLogic.Abstractions;

/// <summary>Thông tin 1 file sao lưu (.bak) trong thư mục sao lưu.</summary>
public sealed record TepSaoLuuThongTin(string TenFile, string DuongDan, long KichThuoc, DateTime NgayTao, string GhiChu);

/// <summary>
/// Sao lưu / phục hồi CSDL ở mức hạ tầng (DataAccess cài đặt): xác định thư mục sao lưu, chạy BACKUP / RESTORE,
/// đọc ghi file .bak và ghi chú .txt. Kiểm tra tên file, thông báo và mã kết quả do BackupService xử lý.
/// Lỗi phát sinh được ném nguyên trạng cho tầng nghiệp vụ.
/// </summary>
public interface ISaoLuuCsdl
{
    /// <summary>Tên CSDL đang kết nối (mặc định "RestaurantCRM").</summary>
    string TenCsdl { get; }

    /// <summary>Các file .bak, mới tạo trước, kèm ghi chú (rỗng nếu không có / không đọc được).</summary>
    List<TepSaoLuuThongTin> DanhSach();

    /// <summary>Sao lưu toàn bộ CSDL ra <paramref name="tenFile"/>, ghi ghi chú nếu có. Trả về thông tin file vừa tạo.</summary>
    Task<TepSaoLuuThongTin> TaoAsync(string tenFile, string? ghiChu);

    bool TonTai(string tenFile);

    /// <summary>Phục hồi CSDL từ file (SINGLE_USER → RESTORE → MULTI_USER); lỗi thì cố mở lại MULTI_USER rồi ném lại lỗi.</summary>
    Task PhucHoiAsync(string tenFile);

    byte[] Doc(string tenFile);

    /// <summary>Xóa file .bak và ghi chú .txt đi kèm (nếu có).</summary>
    void Xoa(string tenFile);
}
