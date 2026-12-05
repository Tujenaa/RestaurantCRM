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

    /// <summary>Thay anonymous <c>new { message, softDeleted }</c>.</summary>
    public sealed record XoaMemKetQua
    {
        public string Message { get; init; } = null!;
        public bool SoftDeleted { get; init; }
    }
}
