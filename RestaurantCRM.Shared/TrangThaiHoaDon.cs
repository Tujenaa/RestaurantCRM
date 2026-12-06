namespace RestaurantCRM.Shared
{
    /// <summary>
    /// Trạng thái hóa đơn (cột HOA_DON.trangThai, khớp CHECK constraint CK_HOA_DON_trangThai) và các nhóm trạng thái
    /// dùng chung cho nghiệp vụ (API/BusinessLogic) và lọc/hiển thị (App/Web).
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

        /// <summary>
        /// Đưa trạng thái đơn (mã tiếng Anh hoặc bí danh tiếng Việt cũ) về mã chuẩn.
        /// So khớp nguyên cụm, không phân biệt hoa thường/dấu; trả null nếu không nhận ra.
        /// </summary>
        public static string MaChuan(string trangThai)
        {
            switch (TimKiemTiengViet.BoDau(trangThai))
            {
                case "pending": case "cho xu ly": return Pending;
                case "confirmed": case "da xac nhan": return Confirmed;
                case "preparing": case "processing": case "dang chuan bi": return Preparing;
                case "delivering": case "shipping": case "dang giao": return Delivering;
                case "completed": case "hoan thanh": return Completed;
                case "cancelled": case "canceled": case "da huy": return Cancelled;
                default: return null;
            }
        }

        public static bool LaTrangThai(string trangThai, string maChuan) => MaChuan(trangThai) == maChuan;
    }
}
