using System.Collections.Generic;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    public class DinhLuongItemRequest
    {
        public string MaNguyenLieu { get; set; } = null!;
        public decimal SoLuongCan { get; set; }
    }

    public class TaoMonAnRequest
    {
        public string TenMon { get; set; } = null!;
        public string MaLoaiMon { get; set; } = null!;
        public double DonGia { get; set; }
        public string? MoTa { get; set; }
        public string? DuongDanAnh { get; set; }
        public string? TrangThai { get; set; } = "InStock";

        // Bắt buộc phải có ít nhất 1 định lượng
        public List<DinhLuongItemRequest> DinhLuong { get; set; } = new();
    }

    public class CapNhatMonAnRequest
    {
        public string TenMon { get; set; } = null!;
        public string MaLoaiMon { get; set; } = null!;
        public double DonGia { get; set; }
        public string? MoTa { get; set; }
        public string? DuongDanAnh { get; set; }
        public string? TrangThai { get; set; } = "InStock";

        // Danh sách định lượng cập nhật
        public List<DinhLuongItemRequest> DinhLuong { get; set; } = new();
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
