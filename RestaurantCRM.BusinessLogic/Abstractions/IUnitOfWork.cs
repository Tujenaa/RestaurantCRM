namespace RestaurantCRM.BusinessLogic.Abstractions;

/// <summary>Giao dịch CSDL đang mở (DataAccess cài đặt).</summary>
public interface IAppTransaction : IDisposable, IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Lưu thay đổi và mở giao dịch cho mọi repository trong cùng một request
/// (các repository dùng chung một DbContext Scoped nên chung giao dịch).
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Ghi mọi thay đổi đang theo dõi xuống CSDL.
    /// Vi phạm khóa chính/UNIQUE → <see cref="Common.TrungKhoaException"/>;
    /// xung đột cập nhật đồng thời → <see cref="Common.XungDotCapNhatException"/>;
    /// lỗi CSDL khác giữ nguyên exception gốc.
    /// </summary>
    Task<int> LuuAsync(CancellationToken ct = default);

    /// <summary>Mở giao dịch CSDL.</summary>
    Task<IAppTransaction> BatDauGiaoDichAsync(CancellationToken ct = default);

    /// <summary>
    /// true nếu <paramref name="ex"/> là lỗi CSDL phát sinh khi lưu (kể cả lỗi đã dịch sang
    /// <see cref="Common.LoiLuuDuLieuException"/>) – để tầng nghiệp vụ bắt mà không phụ thuộc EF Core.
    /// </summary>
    bool LaLoiLuuDuLieu(Exception ex);
}
