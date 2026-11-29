using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RestaurantCRM.AdminApp.Models {

    // ── Kiểm kê ─────────────────────────────────────────────────────────
    public class KiemKeRequestDto {
        [JsonPropertyName("maNhanVien")]
        public string MaNhanVien { get; set; }

        [JsonPropertyName("ghiChu")]
        public string GhiChu { get; set; }

        [JsonPropertyName("chiTiet")]
        public List<KiemKeItemDto> ChiTiet { get; set; } = new List<KiemKeItemDto>();
    }

    public class KiemKeItemDto {
        [JsonPropertyName("maNguyenLieu")]
        public string MaNguyenLieu { get; set; }

        [JsonPropertyName("tonThucTe")]
        public decimal TonThucTe { get; set; }

        [JsonPropertyName("lyDo")]
        public string LyDo { get; set; }
    }

    // ── Thẻ kho (lịch sử biến động 1 nguyên liệu) ──────────────────────
    public class TheKhoDto {
        [JsonPropertyName("maNguyenLieu")]
        public string MaNguyenLieu { get; set; }

        [JsonPropertyName("tenNguyenLieu")]
        public string TenNguyenLieu { get; set; }

        [JsonPropertyName("donViTinh")]
        public string DonViTinh { get; set; }

        [JsonPropertyName("tonHienTai")]
        public decimal TonHienTai { get; set; }

        [JsonPropertyName("tongNhap")]
        public decimal TongNhap { get; set; }

        [JsonPropertyName("tongXuat")]
        public decimal TongXuat { get; set; }

        [JsonPropertyName("chiTiet")]
        public List<TheKhoDongDto> ChiTiet { get; set; } = new List<TheKhoDongDto>();
    }

    public class TheKhoDongDto {
        [JsonPropertyName("maLichSu")]
        public string MaLichSu { get; set; }

        [JsonPropertyName("thoiGian")]
        public DateTime ThoiGian { get; set; }

        [JsonPropertyName("loai")]
        public string Loai { get; set; }

        [JsonPropertyName("soLuong")]
        public decimal SoLuong { get; set; }

        [JsonPropertyName("tonSau")]
        public decimal TonSau { get; set; }

        [JsonPropertyName("donGia")]
        public decimal? DonGia { get; set; }

        [JsonPropertyName("maChungTu")]
        public string MaChungTu { get; set; }

        [JsonPropertyName("maNhanVien")]
        public string MaNhanVien { get; set; }

        [JsonPropertyName("tenNhanVien")]
        public string TenNhanVien { get; set; }

        [JsonPropertyName("ghiChu")]
        public string GhiChu { get; set; }

        [JsonIgnore]
        public string LoaiHienThi => TenLoai(Loai);

        [JsonIgnore]
        public decimal? Nhap => SoLuong > 0 ? SoLuong : (decimal?)null;

        [JsonIgnore]
        public decimal? Xuat => SoLuong < 0 ? -SoLuong : (decimal?)null;

        [JsonIgnore]
        public string NhanVienHienThi => !string.IsNullOrWhiteSpace(TenNhanVien) ? TenNhanVien : (MaNhanVien ?? "—");

        public static string TenLoai(string loai) {
            switch (loai) {
                case "NHAP": return "Nhập kho";
                case "XUAT_BAN": return "Xuất bán";
                case "HOAN_HUY": return "Hoàn do hủy đơn";
                case "KIEM_KE": return "Kiểm kê";
                default: return loai ?? "";
            }
        }
    }

    // ── Đối soát tồn kho với sổ kho ────────────────────────────────────
    public class DoiSoatDto {
        [JsonPropertyName("hopLe")]
        public bool HopLe { get; set; }

        [JsonPropertyName("thongBao")]
        public string ThongBao { get; set; }

        [JsonPropertyName("chiTiet")]
        public List<DoiSoatDongDto> ChiTiet { get; set; } = new List<DoiSoatDongDto>();
    }

    public class DoiSoatDongDto {
        [JsonPropertyName("maNguyenLieu")]
        public string MaNguyenLieu { get; set; }

        [JsonPropertyName("tenNguyenLieu")]
        public string TenNguyenLieu { get; set; }

        [JsonPropertyName("tonKho")]
        public decimal TonKho { get; set; }

        [JsonPropertyName("tongSoKho")]
        public decimal TongSoKho { get; set; }
    }
}
