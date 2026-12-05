using System.Collections.Generic;
using System;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>DanhGia — 1 câu trả lời trong HoiThoai (Select của EF).</summary>
    public sealed record HoiThoaiDanhGiaDto
    {
        public string MaTraLoi { get; init; } = null!;
        public string? NoiDung { get; init; }
        public DateTime? NgayGui { get; init; }
        public string? NguoiTraLoi { get; init; }
    }

    /// <summary>DanhGia GET MonAn/{maMon} — 1 lượt chấm món (Select của EF).</summary>
    public sealed record DanhGiaMonDto
    {
        public string MaDanhGia { get; init; } = null!;
        public int? SoSao { get; init; }
        public string? NoiDung { get; init; }
        public DateTime? NgayDanhGia { get; init; }
        public DateTime? NgayCapNhat { get; init; }
        public string? TenKhachHang { get; init; }
        public IEnumerable<HoiThoaiDanhGiaDto> HoiThoai { get; init; } = null!;
    }

    /// <summary>DanhGia GET KhachHang/{maKhachHang} — 1 đánh giá (Select của EF).</summary>
    public sealed record DanhGiaKhachHangDto
    {
        public string MaDanhGia { get; init; } = null!;
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public string? MaHoaDon { get; init; }
        public int? SoSao { get; init; }
        public string? NoiDung { get; init; }
        public DateTime? NgayDanhGia { get; init; }
        public DateTime? NgayCapNhat { get; init; }
        public bool HienThi { get; init; }
        public string? TenKhachHang { get; init; }
        public IEnumerable<HoiThoaiDanhGiaDto> HoiThoai { get; init; } = null!;
    }

    /// <summary>DanhGia GET KiemTraDonHang — thay anonymous <c>new { maHoaDon, daDanhGia }</c>.</summary>
    public sealed record KiemTraDanhGiaDonHangKetQua
    {
        public string MaHoaDon { get; init; } = null!;
        public bool DaDanhGia { get; init; }
    }

    /// <summary>DanhGia POST DonHang — thay anonymous <c>new { message, maDanhGia }</c>.</summary>
    public sealed record GuiDanhGiaKetQua
    {
        public string Message { get; init; } = null!;
        public string MaDanhGia { get; init; } = null!;
    }

    /// <summary>DanhGia PUT DonHang — thay anonymous <c>new { message, coThayDoi }</c>.</summary>
    public sealed record CapNhatDanhGiaKetQua
    {
        public string Message { get; init; } = null!;
        public bool CoThayDoi { get; init; }
    }

    /// <summary>AdminDanhGia GET PhanTichMon — 1 nhận xét.</summary>
    public sealed record NhanXetMonDto
    {
        public string MaDanhGia { get; init; } = null!;
        public int? SoSao { get; init; }
        public int? SoSaoDon { get; init; }
        public bool ChamRieng { get; init; }
        public string? NoiDung { get; init; }
        public DateTime? NgayDanhGia { get; init; }
        public bool HienThi { get; init; }
    }

    /// <summary>AdminDanhGia GET PhanTichMon — 1 món.</summary>
    public sealed record PhanTichMonDto
    {
        public string MaMon { get; init; } = null!;
        public string TenMon { get; init; } = null!;
        public int SoLuotTrongDon { get; init; }
        public int SoLuotChamRieng { get; init; }
        public int SoLuotDanhGia { get; init; }
        public double? DiemTrungBinh { get; init; }
        public int SoSao1 { get; init; }
        public int SoSao2 { get; init; }
        public int SoSao3 { get; init; }
        public int SoSao4 { get; init; }
        public int SoSao5 { get; init; }
        public double? DiemTheoDon { get; init; }
        public bool DuDuLieu { get; init; }
        public List<NhanXetMonDto> NhanXet { get; init; } = null!;
    }

    /// <summary>AdminDanhGia GET — 1 dòng chấm món (Select của EF).</summary>
    public sealed record ChiTietMonDanhGiaDto
    {
        public string MaMon { get; init; } = null!;
        public string? TenMon { get; init; }
        public int? SoSao { get; init; }
        public string? NoiDung { get; init; }
    }

    /// <summary>AdminDanhGia GET — 1 câu trả lời (Select của EF).</summary>
    public sealed record HoiThoaiQuanTriDto
    {
        public string MaTraLoi { get; init; } = null!;
        public string? NoiDung { get; init; }
        public DateTime? NgayGui { get; init; }
        public string MaNhanVien { get; init; } = null!;
        public string? NguoiTraLoi { get; init; }
    }

    /// <summary>AdminDanhGia GET — 1 phản hồi (Select của EF).</summary>
    public sealed record DanhGiaQuanTriDto
    {
        public string MaDanhGia { get; init; } = null!;
        public string? MaKhachHang { get; init; }
        public string? MaHoaDon { get; init; }
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public int? SoSao { get; init; }
        public string? NoiDung { get; init; }
        public DateTime? NgayDanhGia { get; init; }
        public DateTime? NgayCapNhat { get; init; }
        public bool HienThi { get; init; }
        public string? TenKhachHang { get; init; }
        public int TongSoTraLoi { get; init; }
        public bool DaXuLy { get; init; }
        public string TrangThaiXuLy { get; init; } = null!;
        public List<ChiTietMonDanhGiaDto> ChiTietMon { get; init; } = null!;
        public List<HoiThoaiQuanTriDto> HoiThoai { get; init; } = null!;
    }

    /// <summary>AdminDanhGia POST/PUT Reply — thay anonymous <c>new { message, maTraLoi }</c>.</summary>
    public sealed record TraLoiDanhGiaKetQua
    {
        public string Message { get; init; } = null!;
        public string MaTraLoi { get; init; } = null!;
    }

    /// <summary>AdminDanhGia PUT XuLy — thay anonymous <c>new { message, daXuLy }</c>.</summary>
    public sealed record XuLyDanhGiaKetQua
    {
        public string Message { get; init; } = null!;
        public bool DaXuLy { get; init; }
    }

    /// <summary>AdminDanhGia PUT TrangThai — thay anonymous <c>new { message, hienThi }</c>.</summary>
    public sealed record HienThiDanhGiaKetQua
    {
        public string Message { get; init; } = null!;
        public bool HienThi { get; init; }
    }

    public class DishReviewDetailItemDto
    {
        public string MaChiTietDanhGia { get; set; } = null!;
        public string MaMon { get; set; } = null!;
        public string TenMon { get; set; } = null!;
        public string? DuongDanAnh { get; set; }
        /// <summary>NULL = món không được chấm riêng.</summary>
        public int? SoSao { get; set; }
        public string? NoiDung { get; set; }
    }

    public class OrderReviewDetailDto
    {
        public string MaDanhGia { get; set; } = null!;
        public string MaHoaDon { get; set; } = null!;
        public string MaKhachHang { get; set; } = null!;
        public string TenKhachHang { get; set; } = "Khách hàng";
        public int SoSaoChung { get; set; }
        public string? NoiDungChung { get; set; }
        public DateTime? NgayDanhGia { get; set; }
        /// <summary>Lần khách sửa gần nhất; null = chưa từng sửa.</summary>
        public DateTime? NgayCapNhat { get; set; }
        /// <summary>false = đánh giá bị ẩn khỏi trang công khai (chủ đánh giá vẫn xem được).</summary>
        public bool HienThi { get; set; } = true;
        public List<DishReviewDetailItemDto> ChiTietMon { get; set; } = new();
        public List<ReviewReplyDetailDto> HoiThoai { get; set; } = new();
    }

    public class ReviewReplyDetailDto
    {
        public string MaTraLoi { get; set; } = null!;
        public string? NoiDung { get; set; }
        public DateTime? NgayGui { get; set; }
        public string NguoiTraLoi { get; set; } = "Nhân viên Lẩu Phố";
    }
}
