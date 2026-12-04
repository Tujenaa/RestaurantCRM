namespace RestaurantCRM.BusinessLogic.Common;

/// <summary>Trạng thái hiển thị của chương trình / mã khuyến mãi (tính theo ngày, lượt dùng; không lưu trong CSDL).</summary>
public static class TrangThaiKhuyenMai
{
    public const string DangApDung = "Đang áp dụng";
    public const string ChuaDienRa = "Chưa diễn ra";
    public const string DaKetThuc = "Đã kết thúc";

    public static readonly string[] HopLe = { DangApDung, ChuaDienRa, DaKetThuc };

    /// <summary>Trạng thái theo khoảng ngày của chương trình.</summary>
    public static string TheoNgay(DateOnly? ngayBatDau, DateOnly? ngayKetThuc, DateOnly today)
    {
        if (ngayKetThuc != null && today > ngayKetThuc) return DaKetThuc;
        if (ngayBatDau != null && today < ngayBatDau) return ChuaDienRa;
        return DangApDung;
    }
}
