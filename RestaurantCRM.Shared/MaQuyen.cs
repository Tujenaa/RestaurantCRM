namespace RestaurantCRM.Shared
{
    /// <summary>
    /// Hằng số mã quyền chuẩn khớp với bảng QUYEN trong CSDL.
    /// Dùng thống nhất giữa BusinessLogic, attribute [YeuCauQuyen] ở API và phân quyền màn hình ở App.
    /// </summary>
    public static class MaQuyen
    {
        public const string AdminAccount = "ADMIN_ACCOUNT";
        public const string AdminRole = "ADMIN_ROLE";
        public const string AdminBackup = "ADMIN_BACKUP";

        public const string MenuView = "MENU_VIEW";
        public const string OrderCreate = "ORDER_CREATE";
        public const string OrderView = "ORDER_VIEW";
        public const string PromoView = "PROMO_VIEW";
        public const string ReportView = "REPORT_VIEW";

        public const string IngredientView = "INGREDIENT_VIEW";
        public const string InventoryView = "INVENTORY_VIEW";
        public const string ImportView = "IMPORT_VIEW";

        public const string CrmCustomer = "CRM_CUSTOMER";
        public const string CrmReview = "CRM_REVIEW";
        public const string CrmSurvey = "CRM_SURVEY";
        public const string CrmAnalytics = "CRM_ANALYTICS";
    }
}
