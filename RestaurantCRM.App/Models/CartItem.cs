using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantCRM.AdminApp.Models
{
    /// <summary>
    /// Một phân đoạn giá của dòng món, đúng như server (api/HoaDon/TinhTienGioHang) phân bổ quỹ suất ưu đãi.
    /// </summary>
    public class CartPriceSegment
    {
        public int Quantity;
        public decimal UnitPrice;        // Đơn giá sau giảm của phân đoạn
        public decimal UnitDiscount;     // Mức giảm mỗi phần (0 = nguyên giá)
        public string PromoCode;         // Mã ưu đãi áp cho phân đoạn (null = nguyên giá)

        public decimal Total => UnitPrice * Quantity;
    }

    public enum CartPricingStatus { Ready, Pending, Error }

    /// <summary>Tổng tiền giỏ hàng theo server (api/HoaDon/TinhTienGioHang) để hiển thị trên POS.</summary>
    public class CartPricing
    {
        public CartPricingStatus Status = CartPricingStatus.Ready;
        public string Error;
        public decimal SubTotal;          // Tiền hàng sau ưu đãi món (server TongTienHang)
        public decimal VoucherDiscount;   // Giảm voucher toàn đơn (server TienGiamVoucher)
        public decimal FinalTotal;        // Tổng thanh toán (server TongThanhToan)
        public string VoucherError;       // Server báo voucher không hợp lệ

        public static readonly CartPricing Empty = new CartPricing();
    }

    /// <summary>
    /// Đại diện cho một món ăn đã được thêm vào giỏ hàng của đơn bán mang đi tại quầy.
    /// Giá bán từng phần do server tính (Segments); App không tự phân bổ khuyến mãi.
    /// </summary>
    public class CartItem
    {
        public string MaMon;
        public string Name;
        public decimal BasePrice;       // Đơn giá gốc
        public int Quantity;
        public int MaxStock;
        public string MaLoaiMon;        // Mã loại món
        public decimal GiaVon;          // Giá vốn nguyên liệu định lượng (BOM) – dùng ước tính voucher toàn đơn

        /// <summary>Phân đoạn giá theo server. Rỗng hoặc lệch số lượng = chưa có giá server cho số lượng hiện tại.</summary>
        public List<CartPriceSegment> Segments = new List<CartPriceSegment>();

        /// <summary>Giá dòng này chưa khớp kết quả server (vừa đổi số lượng / đang chờ tính lại).</summary>
        public bool PricePending => Segments == null || Segments.Count == 0 || Segments.Sum(s => s.Quantity) != Quantity;

        public bool HasDiscount => !PricePending && Segments.Any(s => s.UnitDiscount > 0);

        /// <summary>Tạm tính theo giá gốc khi chưa có giá server.</summary>
        public decimal LineTotal => PricePending ? BasePrice * Quantity : Segments.Sum(s => s.Total);

        public decimal LineDiscount => PricePending ? 0m : Segments.Sum(s => s.UnitDiscount * s.Quantity);
    }
}
