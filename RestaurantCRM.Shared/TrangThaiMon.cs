namespace RestaurantCRM.Shared
{
    /// <summary>
    /// Các giá trị hợp lệ của cột MON_AN.trangThai (khớp CHECK constraint CK_MON_AN_trangThai).
    ///  * InStock / OutOfStock: hệ thống TỰ ĐỘNG đồng bộ theo tồn nguyên liệu (KhoService.DongBoTrangThaiMon...).
    ///  * Discontinued: quản lý cố ý ngừng kinh doanh — hệ thống KHÔNG BAO GIỜ tự đổi, chỉ mở lại thủ công.
    /// </summary>
    public static class TrangThaiMon
    {
        public const string InStock = "InStock";
        public const string OutOfStock = "OutOfStock";
        public const string Discontinued = "Discontinued";
        /// <summary>Giá trị cũ, coi như ngừng kinh doanh.</summary>
        public const string InactiveCu = "Inactive";

        /// <summary>Món hệ thống được tự đổi trạng thái theo tồn kho.</summary>
        public static readonly string[] TuDongTheoKho = { InStock, OutOfStock };

        /// <summary>Món ngừng kinh doanh: không áp khuyến mãi.</summary>
        public static readonly string[] NgungKinhDoanh = { Discontinued, InactiveCu };

        /// <summary>Món không lấy lên danh sách menu bán (Web): ngừng kinh doanh hoặc hết hàng.</summary>
        public static readonly string[] KhongLenMenu = { Discontinued, InactiveCu, OutOfStock };
    }
}
