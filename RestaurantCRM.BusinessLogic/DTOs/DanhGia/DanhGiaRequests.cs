using System.Collections.Generic;
using System;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    public class DishReviewItemDto
    {
        public string MaMon { get; set; } = null!;
        /// <summary>NULL = khách không bấm sao riêng cho món (nếu có nhận xét thì lấy sao chung).</summary>
        public int? SoSao { get; set; }
        public string? NoiDung { get; set; }
    }

    public class OrderReviewBatchRequest
    {
        public string MaKhachHang { get; set; } = null!;
        public string MaHoaDon { get; set; } = null!;
        public int SoSaoChung { get; set; }
        public string? NoiDungChung { get; set; }
        public List<DishReviewItemDto>? ChiTietMon { get; set; }
    }

    public class UpdateOrderReviewRequest
    {
        public string MaKhachHang { get; set; } = null!;
        public string MaHoaDon { get; set; } = null!;
        public int SoSaoChung { get; set; }
        public string? NoiDungChung { get; set; }
        public List<DishReviewItemDto>? ChiTietMon { get; set; }
    }

    public class ReplyRequest
    {
        public string NguoiGuiId { get; set; } = null!; // MaKhachHang hoặc MaNhanVien
        public string NoiDung { get; set; } = null!;
    }

    /// <summary>Ẩn / hiện một phản hồi (đánh giá) của khách hàng.</summary>
    public class PhanHoiTrangThaiRequest
    {
        public bool HienThi { get; set; }
    }
}
