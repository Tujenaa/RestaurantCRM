using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RestaurantCRM.AdminApp.Models
{
    public class BaoCaoDoanhThuTheoQuyDto
    {
        [JsonPropertyName("nam")]
        public int Nam { get; set; }

        [JsonPropertyName("danhSachNam")]
        public List<int> DanhSachNam { get; set; } = new List<int>();

        [JsonPropertyName("tongThuNam")]
        public double TongThuNam { get; set; }

        [JsonPropertyName("tongChiNam")]
        public double TongChiNam { get; set; }

        [JsonPropertyName("tongHaoHutNam")]
        public double TongHaoHutNam { get; set; }

        [JsonPropertyName("loiNhuanNam")]
        public double LoiNhuanNam { get; set; }

        [JsonPropertyName("tyLeLoiNhuanNam")]
        public double TyLeLoiNhuanNam { get; set; }

        [JsonPropertyName("tongDonNam")]
        public int TongDonNam { get; set; }

        [JsonPropertyName("nhanVienXuatSac")]
        public string NhanVienXuatSac { get; set; }

        [JsonPropertyName("monBanChayNhat")]
        public string MonBanChayNhat { get; set; }

        [JsonPropertyName("bangTaiChinhQuy")]
        public List<DongTaiChinhQuyDto> BangTaiChinhQuy { get; set; } = new List<DongTaiChinhQuyDto>();

        [JsonPropertyName("bangNhanVien")]
        public List<DongNhanVienQuyDto> BangNhanVien { get; set; } = new List<DongNhanVienQuyDto>();

        [JsonPropertyName("bangMonAn")]
        public List<DongMonAnDoanhThuDto> BangMonAn { get; set; } = new List<DongMonAnDoanhThuDto>();
    }

    public class DongTaiChinhQuyDto
    {
        [JsonPropertyName("chiTieu")]
        public string ChiTieu { get; set; }

        [JsonPropertyName("quy1")]
        public double Quy1 { get; set; }

        [JsonPropertyName("quy2")]
        public double Quy2 { get; set; }

        [JsonPropertyName("quy3")]
        public double Quy3 { get; set; }

        [JsonPropertyName("quy4")]
        public double Quy4 { get; set; }
    }

    public class DongNhanVienQuyDto
    {
        [JsonPropertyName("maNhanVien")]
        public string MaNhanVien { get; set; }

        [JsonPropertyName("tenNhanVien")]
        public string TenNhanVien { get; set; }

        [JsonPropertyName("chucVu")]
        public string ChucVu { get; set; }

        [JsonPropertyName("quy1")]
        public double Quy1 { get; set; }

        [JsonPropertyName("quy2")]
        public double Quy2 { get; set; }

        [JsonPropertyName("quy3")]
        public double Quy3 { get; set; }

        [JsonPropertyName("quy4")]
        public double Quy4 { get; set; }

        [JsonPropertyName("tongNam")]
        public double TongNam { get; set; }
    }

    public class DongMonAnDoanhThuDto
    {
        [JsonPropertyName("maMon")]
        public string MaMon { get; set; }

        [JsonPropertyName("tenMon")]
        public string TenMon { get; set; }

        [JsonPropertyName("danhMuc")]
        public string DanhMuc { get; set; }

        [JsonPropertyName("soLuongNam")]
        public int SoLuongNam { get; set; }

        [JsonPropertyName("soLuongQ1")]
        public int SoLuongQ1 { get; set; }

        [JsonPropertyName("soLuongQ2")]
        public int SoLuongQ2 { get; set; }

        [JsonPropertyName("soLuongQ3")]
        public int SoLuongQ3 { get; set; }

        [JsonPropertyName("soLuongQ4")]
        public int SoLuongQ4 { get; set; }

        [JsonPropertyName("quy1")]
        public double Quy1 { get; set; }

        [JsonPropertyName("quy2")]
        public double Quy2 { get; set; }

        [JsonPropertyName("quy3")]
        public double Quy3 { get; set; }

        [JsonPropertyName("quy4")]
        public double Quy4 { get; set; }

        [JsonPropertyName("tongDoanhThu")]
        public double TongDoanhThu { get; set; }
    }

    /// <summary>1 tháng trong api/ThongKe/DoanhThuTheoThang.</summary>
    public class DoanhThuThangDto
    {
        public int Thang { get; set; }
        public double DoanhThu { get; set; }
    }

    /// <summary>1 món trong api/ThongKe/MonBanChay.</summary>
    public class MonBanChayDto
    {
        public string TenMon { get; set; }
        public double TongSoLuongBan { get; set; }
    }
}
