using System.Collections.Generic;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>ThongKe GET DoanhThuTheoThang — 1 tháng.</summary>
    public sealed record DoanhThuThangDto
    {
        public int Thang { get; init; }
        public double DoanhThu { get; init; }
    }

    /// <summary>ThongKe GET MonBanChay — 1 món.</summary>
    public sealed record MonBanChayDto
    {
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public int TongSoLuongBan { get; init; }
    }

    /// <summary>ThongKe GET DashboardMetrics.</summary>
    public sealed record DashboardMetricsDto
    {
        // Hệ thống
        public int SoMonAn { get; init; }
        public int SoNhaCungCap { get; init; }
        public int SoPhieuNhapThangNay { get; init; }
        public int SoTaiKhoan { get; init; }

        // Vận Hành
        public double DoanhThuHomNay { get; init; }
        public int DonChoXuLy { get; init; }
        public int DonDangGiao { get; init; }
        public int DonHoanThanhHomNay { get; init; }

        // Khách hàng
        public int TongKhachHang { get; init; }
        public double DiemDanhGiaTb { get; init; }
        public int TongDanhGia { get; init; }
        public int SoDanhGiaSuaSauPhanHoi { get; init; }
        public int KhaoSatDangMo { get; init; }
    }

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

    /// <summary>Một dòng trong bảng ma trận đa kỳ (Tháng T1..T12 | Quý Q1..Q4 | 3 năm gần đây).</summary>
    public class DongBaoCaoKyDto
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string PhuDe { get; set; } = "";
        /// <summary>Tổng số lượng (suất bán với Món ăn, số đơn với Nhân viên / Khách hàng).</summary>
        public int SoLuong { get; set; }
        public List<double> GiaTriTheoKy { get; set; } = new List<double>();
        public double TongCong { get; set; }
    }

    /// <summary>ThongKe GET BaoCaoTongHop — báo cáo đa kỳ (Tháng / Quý / 3 năm) cho Thu-Chi, Món ăn, Nhân viên, Khách hàng.</summary>
    public class BaoCaoTongHopDto
    {
        public int Nam { get; set; }
        public string Ky { get; set; } = "Quy";
        public List<int> DanhSachNam { get; set; } = new List<int>();
        public List<string> NhanKy { get; set; } = new List<string>();

        public double TongThu { get; set; }
        public double TongChi { get; set; }
        public double TongHaoHut { get; set; }
        public double LoiNhuan { get; set; }
        public double TyLeLoiNhuan { get; set; }
        public int TongDon { get; set; }
        public string NhanVienXuatSac { get; set; } = "Chưa có";
        public string MonBanChayNhat { get; set; } = "Chưa có";

        public List<DongBaoCaoKyDto> BangTaiChinh { get; set; } = new List<DongBaoCaoKyDto>();
        public List<DongBaoCaoKyDto> BangMonAn { get; set; } = new List<DongBaoCaoKyDto>();
        public List<DongBaoCaoKyDto> BangNhanVien { get; set; } = new List<DongBaoCaoKyDto>();
        public List<DongBaoCaoKyDto> BangKhachHang { get; set; } = new List<DongBaoCaoKyDto>();
    }

    public class NhomDoTuoiDto
    {
        public string TenNhom { get; set; } = string.Empty;
        public string MoTa { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public double TyLe { get; set; } // Phần trăm (%)
    }

    public class GioiTinhStatDto
    {
        public string TenGioiTinh { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public double TyLe { get; set; } // Phần trăm (%)
    }

    public class MonUaThichDto
    {
        public string MaMon { get; set; } = string.Empty;
        public string TenMon { get; set; } = string.Empty;
        public string TenLoaiMon { get; set; } = string.Empty;
        public int SoLuongGoi { get; set; }
        public double DoanhThu { get; set; }
        public double TyLeUaThich { get; set; } // % trên tổng số món đã gọi
    }

    public class PhanTichKhachHangResponse
    {
        public int TongKhachHang { get; set; }
        public int KhachHangCoNgaySinh { get; set; }
        public double DoTuoiTrungBinh { get; set; }
        public List<NhomDoTuoiDto> DoTuoi { get; set; } = new();
        public List<GioiTinhStatDto> GioiTinh { get; set; } = new();
        public List<MonUaThichDto> TopMonUaThich { get; set; } = new();
    }
}
