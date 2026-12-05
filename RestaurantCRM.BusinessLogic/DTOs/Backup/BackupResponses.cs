using System;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    public class BackupItemDto
    {
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public long FileSizeBytes { get; set; }
        public string FileSizeFormatted { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string? Note { get; set; }
        public string BackupType { get; set; } = "Thủ công"; // "Tự động" (_Auto_) hoặc "Thủ công" (_Backup_)
    }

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
