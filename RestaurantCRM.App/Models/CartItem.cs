using System;

namespace RestaurantCRM.AdminApp.Models
{
    /// <summary>
    /// Đại diện cho một món ăn đã được thêm vào giỏ hàng của đơn bán mang đi tại quầy.
    /// </summary>
    public class CartItem
    {
        public string MaMon;
        public string Name;
        public decimal BasePrice;       // Đơn giá gốc
        public decimal Price;           // Đơn giá bán (đã trừ KM món nếu có)
        public int Quantity;
        public int MaxStock;
        public string PromoInfo;        // Tên/mức giảm món nếu có
        public string MaLoaiMon;        // Mã loại món để áp dụng voucher danh mục
        public decimal GiaVon;          // Giá vốn nguyên liệu định lượng (BOM)
        public string AppliedVoucherCode; // Mã voucher món/loại món đang áp dụng trực tiếp (VD: "009")
        public int DiscountedQuantity;    // Số suất thực tế được giảm giá theo quỹ suất ưu đãi (Per-unit)

        public int EffectiveDiscountedQty => Price < BasePrice
            ? Math.Max(0, Math.Min(DiscountedQuantity, Quantity))
            : 0;

        public int RegularQty => Math.Max(0, Quantity - EffectiveDiscountedQty);

        public decimal LineDiscount => Math.Max(0m, BasePrice - Price) * EffectiveDiscountedQty;

        public decimal LineTotal => (Price * EffectiveDiscountedQty) + ((BasePrice > 0 ? BasePrice : Price) * RegularQty);
    }
}
