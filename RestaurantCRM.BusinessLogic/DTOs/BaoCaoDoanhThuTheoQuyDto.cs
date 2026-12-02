using System.Collections.Generic;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    public class BaoCaoDoanhThuTheoQuyDto
    {
        public int Nam { get; set; }
        public List<int> DanhSachNam { get; set; } = new List<int>();

        // KPI tổng quan năm
        public double TongThuNam { get; set; }
        public double TongChiNam { get; set; }         // Tổng giá vốn + hao hụt (dùng tính lợi nhuận gộp)
        public double TongHaoHutNam { get; set; }      // Hao hụt kiểm kê + hủy đơn đã chế biến
        public double LoiNhuanNam { get; set; }        // Lợi nhuận gộp = TongThuNam - TongChiNam
        public double TyLeLoiNhuanNam { get; set; }    // Biên lợi nhuận gộp (%)
        public int TongDonNam { get; set; }
        public string NhanVienXuatSac { get; set; } = "Chưa có";
        public string MonBanChayNhat { get; set; } = "Chưa có";

        // Bảng 1: Bảng tổng thu, giá vốn & hao hụt theo Quý
        public List<DongTaiChinhQuyDto> BangTaiChinhQuy { get; set; } = new List<DongTaiChinhQuyDto>();

        // Bảng 2: Bảng doanh thu theo Nhân viên
        public List<DongNhanVienQuyDto> BangNhanVien { get; set; } = new List<DongNhanVienQuyDto>();

        // Bảng 3: Bảng doanh thu theo Món ăn trong năm chọn
        public List<DongMonAnDoanhThuDto> BangMonAn { get; set; } = new List<DongMonAnDoanhThuDto>();
    }

    public class DongTaiChinhQuyDto
    {
        public string ChiTieu { get; set; } = "";
        public double Quy1 { get; set; }
        public double Quy2 { get; set; }
        public double Quy3 { get; set; }
        public double Quy4 { get; set; }
    }

    public class DongNhanVienQuyDto
    {
        public string MaNhanVien { get; set; } = "";
        public string TenNhanVien { get; set; } = "";
        public string ChucVu { get; set; } = "";
        public double Quy1 { get; set; }
        public double Quy2 { get; set; }
        public double Quy3 { get; set; }
        public double Quy4 { get; set; }
        public double TongNam { get; set; }
    }

    public class DongMonAnDoanhThuDto
    {
        public string MaMon { get; set; } = "";
        public string TenMon { get; set; } = "";
        public string DanhMuc { get; set; } = "";
        public int SoLuongNam { get; set; }
        public int SoLuongQ1 { get; set; }
        public int SoLuongQ2 { get; set; }
        public int SoLuongQ3 { get; set; }
        public int SoLuongQ4 { get; set; }
        public double Quy1 { get; set; }
        public double Quy2 { get; set; }
        public double Quy3 { get; set; }
        public double Quy4 { get; set; }
        public double TongDoanhThu { get; set; }
    }
}
