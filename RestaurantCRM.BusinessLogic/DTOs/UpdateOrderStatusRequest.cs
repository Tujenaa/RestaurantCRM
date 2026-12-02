namespace RestaurantCRM.BusinessLogic.DTOs
{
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
