namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>AdminNhaCungCap DELETE — thay cho anonymous <c>new { message, isHidden }</c>.</summary>
    public sealed record XoaNhaCungCapKetQua
    {
        public string Message { get; init; } = null!;
        public bool IsHidden { get; init; }
    }

    /// <summary>AdminNhaCungCap PUT toggle-status — thay cho anonymous <c>new { message, isHidden, trangThai }</c>.</summary>
    public sealed record DoiTrangThaiNhaCungCapKetQua
    {
        public string Message { get; init; } = null!;
        public bool IsHidden { get; init; }
        public string? TrangThai { get; init; }
    }
}
