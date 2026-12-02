using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace RestaurantCRM.DataAccess;

public static class SchemaPatches
{
    /// <summary>
    /// Bổ sung cột DANH_GIA.daXuLy cho CSDL cũ (chạy 1 lần, an toàn khi cột đã có).
    /// Phản hồi đã có câu trả lời được coi là đã xử lý.
    /// (Chuyển nguyên văn từ Program.cs; gọi tại cùng vị trí, ngay sau app.Build().)
    /// </summary>
    public static void EnsureSchemaPatches(this IServiceProvider services, ILogger logger)
    {
        try
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RestaurantCRM.DataAccess.Data.RestaurantCrmContext>();
            Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.ExecuteSqlRaw(db.Database, @"
IF COL_LENGTH('DANH_GIA', 'daXuLy') IS NULL
BEGIN
    ALTER TABLE DANH_GIA ADD daXuLy BIT NOT NULL CONSTRAINT DF_DANH_GIA_daXuLy DEFAULT 0;
    EXEC('UPDATE DANH_GIA SET daXuLy = 1 WHERE EXISTS (SELECT 1 FROM TRA_LOI_DANH_GIA t WHERE t.maDanhGia = DANH_GIA.maDanhGia)');
END

IF COL_LENGTH('KM_THEO_DON_HANG', 'soLuongToiThieu') IS NOT NULL AND COL_LENGTH('KM_THEO_DON_HANG', 'soLuongToiDa') IS NULL
    EXEC sp_rename 'KM_THEO_DON_HANG.soLuongToiThieu', 'soLuongToiDa', 'COLUMN';

IF COL_LENGTH('KM_THEO_LOAI', 'soLuongToiThieu') IS NOT NULL AND COL_LENGTH('KM_THEO_LOAI', 'soLuongToiDa') IS NULL
    EXEC sp_rename 'KM_THEO_LOAI.soLuongToiThieu', 'soLuongToiDa', 'COLUMN';

IF COL_LENGTH('KM_THEO_SP', 'soLuongToiThieu') IS NOT NULL AND COL_LENGTH('KM_THEO_SP', 'soLuongToiDa') IS NULL
    EXEC sp_rename 'KM_THEO_SP.soLuongToiThieu', 'soLuongToiDa', 'COLUMN';");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Không thể áp dụng bản vá lược đồ CSDL (SchemaPatches)");
        }
    }
}
