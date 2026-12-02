namespace RestaurantCRM.BusinessLogic.Common;

/// <summary>Loại kết quả nghiệp vụ, trung lập với HTTP (controller tự ánh xạ sang IActionResult).</summary>
public enum KetQuaLoai
{
    Ok,
    Created,
    NoContent,
    BadRequest,
    NotFound,
    Conflict,
    Forbidden,
    Unauthorized,
    LoiHeThong
}

/// <summary>
/// Kết quả trả về của service nghiệp vụ.
/// <para><see cref="DuLieu"/>: dữ liệu khi thành công.</para>
/// <para><see cref="ThongBao"/>: thông báo lỗi dạng chuỗi (giữ nguyên văn chuỗi cũ).</para>
/// <para><see cref="NoiDungLoi"/>: thân phản hồi lỗi dạng đối tượng (khi code cũ trả BadRequest(new {...})...).</para>
/// <para><see cref="KhongCoBody"/>: nhánh lỗi không có thân phản hồi (code cũ gọi NotFound() / BadRequest() không tham số).</para>
/// </summary>
public sealed record KetQua<T>(KetQuaLoai Loai, T? DuLieu, string? ThongBao)
{
    public object? NoiDungLoi { get; init; }
    public bool KhongCoBody { get; init; }

    public bool ThanhCong => Loai is KetQuaLoai.Ok or KetQuaLoai.Created or KetQuaLoai.NoContent;

    public static implicit operator KetQua<T>(KetQuaLoi loi) =>
        new(loi.Loai, default, loi.ThongBao) { NoiDungLoi = loi.NoiDung, KhongCoBody = loi.KhongCoBody };
}

/// <summary>Kết quả lỗi chưa gắn kiểu dữ liệu, tự chuyển sang <see cref="KetQua{T}"/> bất kỳ.</summary>
public readonly record struct KetQuaLoi(KetQuaLoai Loai, string? ThongBao, object? NoiDung, bool KhongCoBody);

/// <summary>Hàm tạo nhanh, tương ứng 1-1 với các lời gọi Ok/BadRequest/NotFound... của controller cũ.</summary>
public static class KetQua
{
    public static KetQua<T> Ok<T>(T duLieu) => new(KetQuaLoai.Ok, duLieu, null);
    public static KetQua<T> Created<T>(T duLieu) => new(KetQuaLoai.Created, duLieu, null);
    public static KetQuaLoi NoContent() => new(KetQuaLoai.NoContent, null, null, true);

    public static KetQuaLoi BadRequest(string? thongBao) => new(KetQuaLoai.BadRequest, thongBao, null, false);
    public static KetQuaLoi BadRequest(object noiDung) => new(KetQuaLoai.BadRequest, null, noiDung, false);
    public static KetQuaLoi BadRequest() => new(KetQuaLoai.BadRequest, null, null, true);

    public static KetQuaLoi NotFound(string? thongBao) => new(KetQuaLoai.NotFound, thongBao, null, false);
    public static KetQuaLoi NotFound(object noiDung) => new(KetQuaLoai.NotFound, null, noiDung, false);
    public static KetQuaLoi NotFound() => new(KetQuaLoai.NotFound, null, null, true);

    public static KetQuaLoi Conflict(string? thongBao) => new(KetQuaLoai.Conflict, thongBao, null, false);
    public static KetQuaLoi Conflict(object noiDung) => new(KetQuaLoai.Conflict, null, noiDung, false);

    public static KetQuaLoi Unauthorized(string? thongBao) => new(KetQuaLoai.Unauthorized, thongBao, null, false);
    public static KetQuaLoi Forbidden() => new(KetQuaLoai.Forbidden, null, null, true);

    public static KetQuaLoi LoiHeThong(string? thongBao) => new(KetQuaLoai.LoiHeThong, thongBao, null, false);
    public static KetQuaLoi LoiHeThong(object noiDung) => new(KetQuaLoai.LoiHeThong, null, noiDung, false);
}
