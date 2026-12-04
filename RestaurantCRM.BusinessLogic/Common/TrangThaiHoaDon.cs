namespace RestaurantCRM.BusinessLogic.Common;

/// <summary>
/// Trạng thái hóa đơn (cột HOA_DON.trangThai, khớp CHECK constraint CK_HOA_DON_trangThai) và các nhóm trạng thái
/// dùng cho quy tắc nghiệp vụ. Repository không tự quyết trạng thái nào được tính: service truyền nhóm xuống.
/// Các giá trị tiếng Việt trong nhóm là bí danh cũ (dữ liệu nhập tay trước khi có CHECK), giữ để không bỏ sót.
/// </summary>
public static class TrangThaiHoaDon
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Preparing = "Preparing";
    public const string Delivering = "Delivering";
    public const string Completed = "Completed";

    /// <summary>Đơn đã hủy: không tính doanh thu và trả lại suất khuyến mãi đã dùng.</summary>
    public const string Cancelled = "Cancelled";

    /// <summary>Đơn được tính doanh thu, chi tiêu của khách, món đã bán.</summary>
    public static readonly string[] TinhDoanhThu = { Completed, "Hoàn thành" };

    /// <summary>Đơn đã hủy (báo cáo hao hụt / hoàn kho).</summary>
    public static readonly string[] DaHuy = { Cancelled, "Đã hủy" };

    /// <summary>Đơn đang chờ nhân viên xử lý.</summary>
    public static readonly string[] ChoXuLy = { Pending, "Chờ xử lý" };

    /// <summary>Đơn đang chuẩn bị hoặc đang giao.</summary>
    public static readonly string[] DangPhucVu = { Delivering, "Đang giao", Preparing, "Đang chuẩn bị" };
}
