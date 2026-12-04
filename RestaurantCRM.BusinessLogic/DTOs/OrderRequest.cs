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

    public class CartCheckResult
    {
        public bool HopLe { get; set; }
        public string? ThongBao { get; set; }
        public List<CartItemErrorDetail> ChiTietLoi { get; set; } = new List<CartItemErrorDetail>();
    }

    public class CartItemErrorDetail
    {
        public string MaMon { get; set; } = null!;
        public string? TenMon { get; set; }
        public int SoLuongYeuCau { get; set; }
        public int SoLuongKhaDung { get; set; }
        public string? LyDo { get; set; }
    }

    public class CartPreviewRequest
    {
        public string? MaKmvoucher { get; set; }
        public List<OrderItemRequest> Items { get; set; } = new List<OrderItemRequest>();
    }

    public class CartPreviewResult
    {
        public double TongTienHang { get; set; }
        public double TienGiamVoucher { get; set; }
        public double TongThanhToan { get; set; }
        public bool VoucherHopLe { get; set; } = true;
        public string? ThongBaoVoucher { get; set; }
        public List<CartPreviewItemResult> ChiTiet { get; set; } = new List<CartPreviewItemResult>();
    }

    public class CartPreviewItemResult
    {
        public string MaMon { get; set; } = null!;
        public int SoLuong { get; set; }
        public int SoLuongDuocGiam { get; set; }
        public double DonGiaGoc { get; set; }
        public double DonGiaSauGiam { get; set; }
        public double TienGiamMon { get; set; }
        public double ThanhTien { get; set; }

        /// <summary>
        /// Các phân đoạn giá của dòng món, đúng như server phân bổ quỹ suất (hết suất KM này thì chuyển KM khác, rồi nguyên giá).
        /// Client hiển thị theo danh sách này, không tự tính lại.
        /// </summary>
        public List<CartPreviewSegmentResult> PhanDoan { get; set; } = new List<CartPreviewSegmentResult>();
    }

    public class CartPreviewSegmentResult
    {
        public int SoLuong { get; set; }
        public double DonGiaSauGiam { get; set; }
        public double TienGiamDonVi { get; set; }

        /// <summary>Mã ưu đãi (MaVoucher) áp cho phân đoạn này; null = nguyên giá.</summary>
        public string? MaKhuyenMai { get; set; }
    }
}
