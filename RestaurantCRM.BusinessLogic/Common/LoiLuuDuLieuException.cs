using System.Diagnostics.CodeAnalysis;
using System.Runtime.ExceptionServices;

namespace RestaurantCRM.BusinessLogic.Common;

/// <summary>Lỗi khi lưu dữ liệu xuống CSDL (lớp gốc). <see cref="Exception.InnerException"/> là lỗi gốc của tầng dữ liệu.</summary>
public class LoiLuuDuLieuException : Exception
{
    public LoiLuuDuLieuException(string message, Exception innerException) : base(message, innerException) { }

    /// <summary>
    /// Ném lại đúng lỗi gốc (giữ kiểu và stack trace) – dùng ở các nhánh trước đây viết <c>throw;</c>
    /// để lỗi không xử lý lan ra ngoài y như trước khi tách tầng dữ liệu.
    /// </summary>
    [DoesNotReturn]
    public void NemLaiLoiGoc()
    {
        ExceptionDispatchInfo.Capture(InnerException!).Throw();
        throw this;
    }
}

/// <summary>Vi phạm khóa chính / ràng buộc UNIQUE (SQL Server 2627, 2601).</summary>
public class TrungKhoaException : LoiLuuDuLieuException
{
    public TrungKhoaException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>Dòng cần cập nhật/xóa không còn hoặc đã bị thay đổi bởi request khác.</summary>
public class XungDotCapNhatException : LoiLuuDuLieuException
{
    public XungDotCapNhatException(string message, Exception innerException) : base(message, innerException) { }
}
