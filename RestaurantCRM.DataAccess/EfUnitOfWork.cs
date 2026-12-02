using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.DataAccess.Data;
using RestaurantCRM.DataAccess.Helpers;

namespace RestaurantCRM.DataAccess;

/// <summary>Lưu thay đổi / mở giao dịch trên DbContext Scoped mà mọi repository trong request dùng chung.</summary>
public sealed class EfUnitOfWork(RestaurantCrmContext context) : IUnitOfWork
{
    public async Task<int> LuuAsync(CancellationToken ct = default)
    {
        try
        {
            return await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new XungDotCapNhatException(ex.Message, ex);
        }
        catch (DbUpdateException ex) when (DbErrorHelper.IsUniqueViolation(ex))
        {
            throw new TrungKhoaException(ex.Message, ex);
        }
    }

    public async Task<IAppTransaction> BatDauGiaoDichAsync(CancellationToken ct = default) =>
        new EfAppTransaction(await context.Database.BeginTransactionAsync(ct));

    public bool LaLoiLuuDuLieu(Exception ex) => ex is DbUpdateException or LoiLuuDuLieuException;

    private sealed class EfAppTransaction(IDbContextTransaction transaction) : IAppTransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken = default) => transaction.CommitAsync(cancellationToken);
        public Task RollbackAsync(CancellationToken cancellationToken = default) => transaction.RollbackAsync(cancellationToken);
        public void Dispose() => transaction.Dispose();
        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
