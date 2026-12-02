namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories;

/// <summary>
/// Truy vấn phục vụ sinh mã chứng từ (CodeGenerator): lấy các mã hiện có theo tiền tố và kiểm tra một mã đã tồn tại chưa.
/// Tham số <c>nextNum</c> là số thứ tự cần kiểm tra; mã được ghép đúng định dạng của từng loại (vd. LM001, NL01).
/// </summary>
public interface IMaChungTuRepository
{
    Task<List<string>> LayMaLoaiMonAsync();
    Task<bool> TonTaiMaLoaiMonAsync(int nextNum);

    Task<List<string>> LayMaMonAnAsync();
    Task<bool> TonTaiMaMonAnAsync(int nextNum);

    Task<List<string>> LayMaNhaCungCapAsync();
    Task<bool> TonTaiMaNhaCungCapAsync(int nextNum);

    Task<List<string>> LayMaNguyenLieuAsync();
    Task<bool> TonTaiMaNguyenLieuAsync(int nextNum);

    Task<List<string>> LayMaDinhLuongAsync();
    Task<bool> TonTaiMaDinhLuongAsync(int nextNum);

    /// <summary>Mã phiếu nhập bắt đầu bằng <paramref name="prefix"/> (PNyyMMdd-).</summary>
    Task<List<string>> LayMaPhieuNhapAsync(string prefix);
    Task<bool> TonTaiMaPhieuNhapAsync(string prefix, int nextNum);

    Task<List<string>> LayMaKhachHangAsync();
    Task<bool> TonTaiMaKhachHangAsync(int nextNum);

    /// <summary>Mã hóa đơn bắt đầu bằng <paramref name="prefix"/> (HDyyMMdd-).</summary>
    Task<List<string>> LayMaHoaDonAsync(string prefix);
    Task<bool> TonTaiMaHoaDonAsync(string prefix, int nextNum);
}
