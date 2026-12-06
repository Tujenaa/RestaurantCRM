using System.Collections.Generic;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>MonAn (Web) GET list / TheoLoai / {id} — thứ tự và kiểu giống anonymous object cũ.</summary>
    public sealed record MonAnBanDto
    {
        public string? MaMon { get; init; }
        public string? MaLoaiMon { get; init; }
        public string? TenMon { get; init; }
        public string? MoTa { get; init; }
        public string? DuongDanAnh { get; init; }
        public double? DonGia { get; init; }
        public int SoLuong { get; init; }
        public bool ConHang { get; init; }
        public string? TrangThai { get; init; }
        public double DonGiaSauGiam { get; init; }
        /// <summary>Điểm sao trung bình (1 chữ số thập phân) – chỉ có ở GET api/MonAn/Trang; null ở endpoint khác.</summary>
        public double? DiemTrungBinh { get; init; }
        /// <summary>Số lượt chấm sao – chỉ có ở GET api/MonAn/Trang.</summary>
        public int? SoDanhGia { get; init; }
    }

    /// <summary>AdminMonAn GET list / {id}.</summary>
    public sealed record MonAnQuanTriDto
    {
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public string? MaLoaiMon { get; init; }
        public string? TenLoaiMon { get; init; }
        public double? DonGia { get; init; }
        public string? MoTa { get; init; }
        public string? DuongDanAnh { get; init; }
        public string? TrangThai { get; init; }
        public double GiaVonUocTinh { get; init; }
        public int SoLuong { get; init; }
        public List<DinhLuongDetailDto> DinhLuong { get; init; } = null!;
    }

    /// <summary>AdminMonAn POST (body của CreatedAtAction).</summary>
    public sealed record ThemMonAnKetQua
    {
        public string Message { get; init; } = null!;
        public string MaMon { get; init; } = null!;
        public string? TenMon { get; init; }
    }

    public class DinhLuongDetailDto
    {
        public string MaDinhLuong { get; set; } = null!;
        public string MaNguyenLieu { get; set; } = null!;
        public string TenNguyenLieu { get; set; } = null!;
        public string DonViTinh { get; set; } = null!;
        public decimal SoLuongCan { get; set; }
        public decimal SoLuongTon { get; set; }
        public string TrangThai { get; set; } = "Active";
        public double GiaNhapGanNhat { get; set; }

        /// <summary>Giá vốn bình quân 1 đơn vị nguyên liệu (chưa nhập lần nào thì = giá nhập gần nhất).</summary>
        public double GiaVonBinhQuan { get; set; }

        public double ThanhTienGiaVon => (double)SoLuongCan * GiaVonBinhQuan;
    }
}
