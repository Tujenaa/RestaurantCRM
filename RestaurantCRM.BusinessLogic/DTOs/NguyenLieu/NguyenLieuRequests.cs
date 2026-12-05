namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>
    /// Thêm / sửa nguyên liệu. Trường để trống (null) khi sửa = giữ nguyên giá trị cũ.
    /// Tên trường giữ như entity NguyenLieu để client cũ vẫn gửi được.
    /// </summary>
    public class NguyenLieuRequest
    {
        public string? MaNguyenLieu { get; set; }
        public string? TenNguyenLieu { get; set; }
        public string? DonViTinh { get; set; }

        /// <summary>
        /// Không dùng để nhập kho: khi thêm mới phải bỏ trống hoặc 0 (tồn luôn bắt đầu từ 0), khi sửa bị bỏ qua.
        /// Hàng chỉ vào kho qua phiếu nhập.
        /// </summary>
        public decimal? SoLuongTon { get; set; }

        /// <summary>Giá nhập tham khảo (dùng ước tính giá vốn món khi chưa có phiếu nhập nào).</summary>
        public double? GiaNhapGanNhat { get; set; }

        public decimal? TonToiThieu { get; set; }
        public string? TrangThai { get; set; }
    }
}
