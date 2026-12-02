namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>AdminBackup POST — thay anonymous <c>new { message, fileName, fileSize, createdAt }</c>.</summary>
    public sealed record TaoSaoLuuKetQua
    {
        public string Message { get; init; } = null!;
        public string FileName { get; init; } = null!;
        public string FileSize { get; init; } = null!;
        public DateTime CreatedAt { get; init; }
    }

    /// <summary>AdminBackup GET download — nội dung file để controller trả về File(...).</summary>
    public sealed record TepSaoLuu
    {
        public byte[] Bytes { get; init; } = null!;
        public string FileName { get; init; } = null!;
    }
}
