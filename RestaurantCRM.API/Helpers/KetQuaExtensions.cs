using Microsoft.AspNetCore.Mvc;
using RestaurantCRM.BusinessLogic.Common;

namespace RestaurantCRM.API.Helpers;

/// <summary>
/// Ánh xạ kết quả nghiệp vụ sang IActionResult, đúng loại kết quả mà controller cũ trả về
/// (Ok(x), StatusCode(201, x), NoContent(), BadRequest("..."), NotFound(), Forbid(), StatusCode(500, "...")...).
/// </summary>
public static class KetQuaExtensions
{
    public static ActionResult ToActionResult<T>(this ControllerBase c, KetQua<T> kq) => kq.Loai switch
    {
        KetQuaLoai.Ok => c.Ok(kq.DuLieu),
        KetQuaLoai.Created => c.StatusCode(201, kq.DuLieu),
        KetQuaLoai.NoContent => c.NoContent(),
        KetQuaLoai.BadRequest => kq.KhongCoBody ? c.BadRequest() : c.BadRequest(NoiDung(kq)),
        KetQuaLoai.NotFound => kq.KhongCoBody ? c.NotFound() : c.NotFound(NoiDung(kq)),
        KetQuaLoai.Conflict => c.Conflict(NoiDung(kq)),
        KetQuaLoai.Unauthorized => c.Unauthorized(NoiDung(kq)),
        KetQuaLoai.Forbidden => c.Forbid(),
        KetQuaLoai.LoiHeThong => c.StatusCode(500, NoiDung(kq)),
        _ => throw new ArgumentOutOfRangeException(nameof(kq), kq.Loai, null)
    };


    /// <summary>Kết quả tạo file: thành công trả file tải về, lỗi ánh xạ như <see cref="ToActionResult{T}"/>.</summary>
    public static ActionResult ToFileResult(this ControllerBase c, KetQua<RestaurantCRM.BusinessLogic.DTOs.TepKetQua> kq) =>
        kq.ThanhCong && kq.DuLieu != null
            ? c.File(kq.DuLieu.NoiDung, kq.DuLieu.LoaiNoiDung, kq.DuLieu.TenFile)
            : c.ToActionResult(kq);

    /// <summary>Thân phản hồi lỗi: đối tượng nếu có, ngược lại là chuỗi thông báo.</summary>
    private static object? NoiDung<T>(KetQua<T> kq) => kq.NoiDungLoi ?? kq.ThongBao;
}
