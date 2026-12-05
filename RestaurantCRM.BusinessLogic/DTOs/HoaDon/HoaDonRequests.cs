namespace RestaurantCRM.BusinessLogic.DTOs
{
    public class OrderRequest
    {
        public string? MaKhachHang { get; set; }
        public string? TenKhachHang { get; set; }
        public string? SoDienThoai { get; set; }
        public string? DiaChiGiao { get; set; }
        public string? MaKmvoucher { get; set; }
        public string? PhuongThucThanhToan { get; set; }
        public string? MaNhanVien { get; set; }

        /// <summary>
        /// Tổng thanh toán mà khách đã được báo (lấy từ api/HoaDon/TinhTienGioHang). Có gửi thì server so với số tự tính:
        /// lệch (giá / suất ưu đãi / giá vốn vừa đổi) → từ chối với 409 để nhân viên xác nhận lại. Bỏ trống = không so.
        /// </summary>
        public double? TongThanhToanDuKien { get; set; }

        public List<OrderItemRequest> Items { get; set; } = new List<OrderItemRequest>();
    }

    public class OrderItemRequest
    {
        public string MaMon { get; set; } = null!;
        public int SoLuong { get; set; }
        public string? MaVoucherMon { get; set; }
    }

    public class CartCheckRequest
    {
        public List<OrderItemRequest> Items { get; set; } = new List<OrderItemRequest>();
    }

    public class CartPreviewRequest
    {
        public string? MaKmvoucher { get; set; }
        public List<OrderItemRequest> Items { get; set; } = new List<OrderItemRequest>();
    }

    public class UpdateOrderStatusRequest
    {
        public string TrangThaiMoi { get; set; } = null!;
        public string? GhiChu { get; set; }
        public string? MaNhanVien { get; set; }

        /// <summary>
        /// Chỉ dùng khi hủy đơn đang Preparing / Delivering: true = nguyên liệu chưa dùng, hoàn lại kho.
        /// Bỏ trống / false = nguyên liệu đã chế biến, không hoàn (hao hụt). Đơn Pending / Confirmed luôn được hoàn.
        /// </summary>
        public bool? HoanKho { get; set; }
    }
}
