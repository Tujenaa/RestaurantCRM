using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestaurantCRM.Shared;

namespace RestaurantCRM.DataAccess.Helpers;

/// <summary>
/// Dịch quy tắc tìm kiếm chung (Shared/TimKiemTiengViet) sang SQL Server để lọc ngay trong CSDL:
///  • Mỗi từ khóa phải khớp ít nhất một trường (AND giữa các từ, OR giữa các trường).
///  • Từ gõ không dấu → so với cột đã đổi đ→d, collation Latin1_General_CI_AI (không phân biệt dấu, hoa thường).
///    Từ gõ có dấu → collation Latin1_General_CI_AS (đúng dấu, không phân biệt hoa thường).
///  • Từ chỉ có chữ → khớp ở đầu một chữ (đầu chuỗi hoặc sau khoảng trắng / ký hiệu). Từ có chữ số → khớp ở bất kỳ vị trí.
/// Khác biệt nhỏ so với bản chạy trên RAM: chuỗi số không so với "chỉ phần chữ số" của trường ("0901234" không ra "0901 234").
/// </summary>
public static class TimKiemQueryable
{
    // Latin1_General (không phải Vietnamese_*): collation Vietnamese coi â ă ê ô ơ ư là chữ cái riêng nên "au" không ra "Âu";
    // Latin1_General_CI_AI coi chúng là dấu – khớp đúng hàm BoDau của quy tắc chung. Chữ đ vẫn phải đổi tay (REPLACE).
    public const string CollationKhongDau = "Latin1_General_CI_AI";
    public const string CollationCoDau = "Latin1_General_CI_AS";

    // Ký tự được coi là ranh giới chữ trong SQL (khoảng trắng và ký hiệu thường gặp trong tên, email, địa chỉ, mã).
    private const string RanhGioi = "[ @.,;:/()_+&#\"'-]";

    public static IQueryable<T> ApDungTimKiem<T>(this IQueryable<T> query, string? tuKhoa, params Expression<Func<T, string?>>[] truong)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa) || truong.Length == 0) return query;

        var tokens = TimKiemTiengViet.TachTuKhoa(tuKhoa);
        if (tokens.Count == 0) return query;

        var p = Expression.Parameter(typeof(T), "x");
        Expression? tatCa = null;
        foreach (var t in tokens)
        {
            Expression? motTu = null;
            foreach (var f in truong)
            {
                var cot = new DoiThamSo(f.Parameters[0], p).Visit(f.Body)!;
                var khop = KhopMotTruong(cot, t);
                motTu = motTu == null ? khop : Expression.OrElse(motTu, khop);
            }
            tatCa = tatCa == null ? motTu : Expression.AndAlso(tatCa, motTu!);
        }
        return query.Where(Expression.Lambda<Func<T, bool>>(tatCa!, p));
    }

    private static readonly System.Reflection.MethodInfo Collate = typeof(RelationalDbFunctionsExtensions)
        .GetMethod(nameof(RelationalDbFunctionsExtensions.Collate))!.MakeGenericMethod(typeof(string));

    private static readonly System.Reflection.MethodInfo Like = typeof(DbFunctionsExtensions)
        .GetMethod(nameof(DbFunctionsExtensions.Like), new[] { typeof(DbFunctions), typeof(string), typeof(string), typeof(string) })!;

    private static readonly System.Reflection.MethodInfo Replace = typeof(string)
        .GetMethod(nameof(string.Replace), new[] { typeof(string), typeof(string) })!;

    private static Expression KhopMotTruong(Expression cot, TuKhoaTim t)
    {
        var efFunctions = Expression.Constant(EF.Functions);
        Expression giaTri = cot;
        if (!t.CoDau)
        {
            // đ/Đ là chữ cái riêng (không phải d + dấu) → đổi trước khi so
            giaTri = Expression.Call(giaTri, Replace, Expression.Constant("đ"), Expression.Constant("d"));
            giaTri = Expression.Call(giaTri, Replace, Expression.Constant("Đ"), Expression.Constant("D"));
        }
        giaTri = Expression.Call(Collate, efFunctions, giaTri, Expression.Constant(t.CoDau ? CollationCoDau : CollationKhongDau));

        string key = EscapeLike(t.Key);
        Expression LikeExpr(string pattern) =>
            Expression.Call(Like, efFunctions, giaTri, ThamSo(pattern), Expression.Constant("\\"));

        Expression khop = t.MoiViTri
            ? LikeExpr("%" + key + "%")
            : Expression.OrElse(LikeExpr(key + "%"), LikeExpr("%" + RanhGioi + key + "%"));

        // NULL không khớp
        return Expression.AndAlso(Expression.NotEqual(cot, Expression.Constant(null, typeof(string))), khop);
    }

    /// <summary>Đưa mẫu LIKE thành tham số SQL (không nhúng hằng chuỗi vào câu lệnh, tránh tràn plan cache).</summary>
    private static Expression ThamSo(string value)
    {
        var holder = new HopGiaTri { V = value };
        return Expression.Property(Expression.Constant(holder), nameof(HopGiaTri.V));
    }

    private sealed class HopGiaTri { public string V { get; set; } = ""; }

    private static string EscapeLike(string s) =>
        s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");

    private sealed class DoiThamSo(ParameterExpression cu, ParameterExpression moi) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == cu ? moi : base.VisitParameter(node);
    }
}
