using RestaurantCRM.Shared;

namespace RestaurantCRM.AdminApp.Helpers {
    public static class PermissionHelper {
        public static bool CanOpen(string role, string module) {
            switch (module) {
                case "Tài khoản": return UserSession.HasPermission(MaQuyen.AdminAccount);
                case "Vai trò & phân quyền": return UserSession.HasPermission(MaQuyen.AdminRole);
                case "Sao lưu dữ liệu": return UserSession.HasPermission(MaQuyen.AdminBackup);
                case "Tạo đơn hàng": return UserSession.HasPermission(MaQuyen.OrderCreate);
                case "Đơn hàng": case "Hóa đơn": return UserSession.HasPermission(MaQuyen.OrderView);
                case "Thực đơn": case "Món ăn": case "Loại món": return UserSession.HasPermission(MaQuyen.MenuView);
                case "Khuyến mãi": return UserSession.HasPermission(MaQuyen.PromoView);
                case "Kho hàng": case "Tồn kho": return UserSession.HasPermission(MaQuyen.InventoryView);
                case "Phiếu nhập hàng": case "Phiếu nhập": return UserSession.HasPermission(MaQuyen.ImportView);
                case "Nguyên vật liệu": case "Nguyên liệu": case "Nhà cung cấp": return UserSession.HasPermission(MaQuyen.IngredientView);
                case "Báo cáo bán hàng": return UserSession.HasPermission(MaQuyen.ReportView);
                case "Khách hàng": return UserSession.HasPermission(MaQuyen.CrmCustomer);
                case "Đánh giá": return UserSession.HasPermission(MaQuyen.CrmReview);
                case "Khảo sát": return UserSession.HasPermission(MaQuyen.CrmSurvey);
                case "Phân tích khách hàng": return UserSession.HasPermission(MaQuyen.CrmAnalytics);
                default: return true;
            }
        }
    }
}
