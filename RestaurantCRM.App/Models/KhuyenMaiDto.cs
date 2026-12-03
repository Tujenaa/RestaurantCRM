using System.Text.Json.Serialization;

namespace RestaurantCRM.AdminApp.Models {
    public class ChuongTrinhDto {
        [JsonPropertyName("maChuongTrinh")]
        public string MaChuongTrinh { get; set; }

        [JsonPropertyName("tenChuongTrinh")]
        public string TenChuongTrinh { get; set; }

        [JsonPropertyName("ngayBatDau")]
        public string NgayBatDau { get; set; }

        [JsonPropertyName("ngayKetThuc")]
        public string NgayKetThuc { get; set; }

        [JsonPropertyName("trangThai")]
        public string TrangThai { get; set; }

        [JsonPropertyName("soLuongVoucher")]
        public int SoLuongVoucher { get; set; }
    }

    public class VoucherDto {
        [JsonPropertyName("maKmvoucher")]
        public string MaKmvoucher { get; set; }

        [JsonPropertyName("maVoucher")]
        public string MaVoucher { get; set; }

        [JsonPropertyName("maChuongTrinh")]
        public string MaChuongTrinh { get; set; }

        [JsonPropertyName("tenChuongTrinh")]
        public string TenChuongTrinh { get; set; }

        [JsonPropertyName("ngayBatDau")]
        public string NgayBatDau { get; set; }

        [JsonPropertyName("ngayKetThuc")]
        public string NgayKetThuc { get; set; }

        [JsonPropertyName("trangThai")]
        public string TrangThai { get; set; }

        [JsonPropertyName("phanTramGiam")]
        public double? PhanTramGiam { get; set; }

        [JsonPropertyName("tienGiam")]
        public double? TienGiam { get; set; }

        [JsonPropertyName("giaTriDonToiThieu")]
        public double? GiaTriDonToiThieu { get; set; }

        [JsonPropertyName("giamToiDa")]
        public double? GiamToiDa { get; set; }

        [JsonPropertyName("phamViApDung")]
        public string PhamViApDung { get; set; } = "TOAN_DON";

        [JsonPropertyName("maLoaiMon")]
        public string MaLoaiMon { get; set; }

        [JsonPropertyName("tenLoaiMon")]
        public string TenLoaiMon { get; set; }

        [JsonPropertyName("maMon")]
        public string MaMon { get; set; }

        [JsonPropertyName("tenMon")]
        public string TenMon { get; set; }

        [JsonPropertyName("soLuongDaDung")]
        public int? SoLuongDaDung { get; set; } = 0;

        [JsonPropertyName("soLuongToiDa")]
        public int? SoLuongToiDa { get; set; } = 1;

        [JsonPropertyName("hinhThuc")]
        public string HinhThuc { get; set; }
    }

    public class LoaiMonSelectDto {
        [JsonPropertyName("maLoaiMon")]
        public string MaLoaiMon { get; set; }

        [JsonPropertyName("tenLoaiMon")]
        public string TenLoaiMon { get; set; }

        public string DisplayText => $"[{MaLoaiMon}] {TenLoaiMon}";
    }

    public class MonAnSelectDto {
        [JsonPropertyName("maMon")]
        public string MaMon { get; set; }

        [JsonPropertyName("tenMon")]
        public string TenMon { get; set; }

        [JsonPropertyName("donGia")]
        public double? DonGia { get; set; }

        [JsonPropertyName("giaVonUocTinh")]
        public double? GiaVonUocTinh { get; set; }

        public string DisplayText => $"[{MaMon}] {TenMon} - ({DonGia:N0} đ)";
    }

    /// <summary>1 lượt dùng khuyến mãi (GET api/AdminKhuyenMai/LichSu).</summary>
    public class LuotDungKhuyenMaiDto {
        [JsonPropertyName("maHoaDon")]
        public string MaHoaDon { get; set; }

        [JsonPropertyName("thoiGian")]
        public System.DateTime? ThoiGian { get; set; }

        [JsonPropertyName("maKhachHang")]
        public string MaKhachHang { get; set; }

        [JsonPropertyName("tenKhachHang")]
        public string TenKhachHang { get; set; }

        [JsonPropertyName("tenNhanVien")]
        public string TenNhanVien { get; set; }

        [JsonPropertyName("trangThaiDon")]
        public string TrangThaiDon { get; set; }

        [JsonPropertyName("maChuongTrinh")]
        public string MaChuongTrinh { get; set; }

        [JsonPropertyName("tenChuongTrinh")]
        public string TenChuongTrinh { get; set; }

        [JsonPropertyName("maKmvoucher")]
        public string MaKmvoucher { get; set; }

        [JsonPropertyName("maVoucher")]
        public string MaVoucher { get; set; }

        [JsonPropertyName("phamViApDung")]
        public string PhamViApDung { get; set; }

        [JsonPropertyName("tenMon")]
        public string TenMon { get; set; }

        [JsonPropertyName("soLuong")]
        public int? SoLuong { get; set; }

        [JsonPropertyName("tienGiam")]
        public double TienGiam { get; set; }

        [JsonPropertyName("tongThanhToan")]
        public double? TongThanhToan { get; set; }

        /// <summary>Server quyết định lượt dùng có được tính vào thống kê hay không (đơn đã hủy = false).</summary>
        [JsonPropertyName("tinhVaoTong")]
        public bool TinhVaoTong { get; set; }

        /// <summary>Trạng thái hiện tại của chương trình (server tính).</summary>
        [JsonPropertyName("trangThaiChuongTrinh")]
        public string TrangThaiChuongTrinh { get; set; }

        /// <summary>Trạng thái hiện tại của mã khuyến mãi (server tính).</summary>
        [JsonPropertyName("trangThaiMa")]
        public string TrangThaiMa { get; set; }
    }

    /// <summary>Lịch sử sử dụng khuyến mãi: tóm tắt (không tính đơn hủy) + danh sách lượt dùng.</summary>
    public class LichSuKhuyenMaiDto {
        [JsonPropertyName("soLuotDung")]
        public int SoLuotDung { get; set; }

        [JsonPropertyName("soHoaDon")]
        public int SoHoaDon { get; set; }

        [JsonPropertyName("soKhach")]
        public int SoKhach { get; set; }

        [JsonPropertyName("tongTienGiam")]
        public double TongTienGiam { get; set; }

        [JsonPropertyName("danhSach")]
        public System.Collections.Generic.List<LuotDungKhuyenMaiDto> DanhSach { get; set; } = new System.Collections.Generic.List<LuotDungKhuyenMaiDto>();
    }
}
