using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RestaurantCRM.App.Models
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

    /// <summary>Một dòng trong bảng ma trận đa kỳ (Tháng / Quý / 3 năm).</summary>
    public class DongBaoCaoKyDto
    {
        [JsonPropertyName("ma")]
        public string Ma { get; set; } = "";

        [JsonPropertyName("ten")]
        public string Ten { get; set; } = "";

        [JsonPropertyName("phuDe")]
        public string PhuDe { get; set; } = "";

        [JsonPropertyName("soLuong")]
        public int SoLuong { get; set; }

        [JsonPropertyName("giaTriTheoKy")]
        public List<double> GiaTriTheoKy { get; set; } = new List<double>();

        [JsonPropertyName("tongCong")]
        public double TongCong { get; set; }
    }

    /// <summary>Báo cáo tổng hợp đa kỳ (api/ThongKe/BaoCaoTongHop).</summary>
    public class BaoCaoTongHopDto
    {
        [JsonPropertyName("nam")]
        public int Nam { get; set; }

        [JsonPropertyName("ky")]
        public string Ky { get; set; } = "Quy";

        [JsonPropertyName("danhSachNam")]
        public List<int> DanhSachNam { get; set; } = new List<int>();

        [JsonPropertyName("nhanKy")]
        public List<string> NhanKy { get; set; } = new List<string>();

        [JsonPropertyName("tongThu")]
        public double TongThu { get; set; }

        [JsonPropertyName("tongChi")]
        public double TongChi { get; set; }

        [JsonPropertyName("tongHaoHut")]
        public double TongHaoHut { get; set; }

        [JsonPropertyName("loiNhuan")]
        public double LoiNhuan { get; set; }

        [JsonPropertyName("tyLeLoiNhuan")]
        public double TyLeLoiNhuan { get; set; }

        [JsonPropertyName("tongDon")]
        public int TongDon { get; set; }

        [JsonPropertyName("nhanVienXuatSac")]
        public string NhanVienXuatSac { get; set; } = "Chưa có";

        [JsonPropertyName("monBanChayNhat")]
        public string MonBanChayNhat { get; set; } = "Chưa có";

        [JsonPropertyName("bangTaiChinh")]
        public List<DongBaoCaoKyDto> BangTaiChinh { get; set; } = new List<DongBaoCaoKyDto>();

        [JsonPropertyName("bangMonAn")]
        public List<DongBaoCaoKyDto> BangMonAn { get; set; } = new List<DongBaoCaoKyDto>();

        [JsonPropertyName("bangNhanVien")]
        public List<DongBaoCaoKyDto> BangNhanVien { get; set; } = new List<DongBaoCaoKyDto>();

        [JsonPropertyName("bangKhachHang")]
        public List<DongBaoCaoKyDto> BangKhachHang { get; set; } = new List<DongBaoCaoKyDto>();
    }
}
