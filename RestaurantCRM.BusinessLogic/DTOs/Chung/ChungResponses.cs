namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>Phản hồi chỉ có thông báo — thay cho anonymous <c>new { Message = ... }</c>.</summary>
    public sealed record ThongBaoKetQua
    {
        public string Message { get; init; } = null!;
    }

    /// <summary>Thay anonymous <c>new { message, data = entity }</c>; kiểu khai báo của Data giữ đúng kiểu entity như cũ.</summary>
    public sealed record DuLieuKetQua<T>
    {
        public string Message { get; init; } = null!;
        public T Data { get; init; } = default!;
    }

    /// <summary>Một trang kết quả của danh sách tìm kiếm / lọc ở server.</summary>
    public sealed record KetQuaTrang<T>
    {
        public List<T> Items { get; init; } = new();
        /// <summary>Tổng số dòng khớp bộ lọc (mọi trang).</summary>
        public int TongSo { get; init; }
        public int Trang { get; init; }
        public int KichThuoc { get; init; }
        public int SoTrang => KichThuoc <= 0 ? 0 : (TongSo + KichThuoc - 1) / KichThuoc;
        /// <summary>Đếm theo trạng thái trên toàn bộ dữ liệu khớp từ khóa (để KPI không phụ thuộc trang đang xem); null nếu không áp dụng.</summary>
        public Dictionary<string, int>? DemTheoTrangThai { get; init; }
    }

    /// <summary>Thay anonymous <c>new { message, softDeleted }</c>.</summary>
    public sealed record XoaMemKetQua
    {
        public string Message { get; init; } = null!;
        public bool SoftDeleted { get; init; }
    }
}
