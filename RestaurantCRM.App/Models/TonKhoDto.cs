using System.Text.Json.Serialization;

namespace RestaurantCRM.AdminApp.Models {
    public class TonKhoDto {
        [JsonPropertyName("maNguyenLieu")]
        public string MaNguyenLieu { get; set; }

        // Tương thích ngược với client cũ
        [JsonPropertyName("maMon")]
        public string MaMon {
            get => MaNguyenLieu;
            set => MaNguyenLieu = value;
        }

        [JsonPropertyName("tenNguyenLieu")]
        public string TenNguyenLieu { get; set; }

        [JsonPropertyName("tenMon")]
        public string TenMon {
            get => TenNguyenLieu;
            set => TenNguyenLieu = value;
        }

        [JsonPropertyName("donViTinh")]
        public string DonViTinh { get; set; }

        [JsonPropertyName("maLoaiMon")]
        public string MaLoaiMon { get; set; }

        [JsonPropertyName("tenLoaiMon")]
        public string TenLoaiMon { get; set; }

        [JsonPropertyName("donGia")]
        public decimal DonGia { get; set; }

        [JsonPropertyName("giaNhapGanNhat")]
        public decimal GiaNhapGanNhat { get; set; }

        [JsonPropertyName("soLuongTon")]
        public decimal SoLuongTon { get; set; }

        [JsonPropertyName("giaVonBinhQuan")]
        public decimal GiaVonBinhQuan { get; set; }

        /// <summary>Tồn tối thiểu: còn hàng mà tồn &lt;= mức này thì API trả CanhBao = "SapHet".</summary>
        [JsonPropertyName("tonToiThieu")]
        public decimal TonToiThieu { get; set; }

        [JsonPropertyName("trangThai")]
        public string TrangThai { get; set; }

        [JsonPropertyName("canhBao")]
        public string CanhBao { get; set; } // "HetHang", "SapHet", "DuHang"

        [JsonIgnore]
        public string TrangThaiHienThi =>
            CanhBao == "HetHang" ? "Hết hàng" :
            CanhBao == "SapHet" ? "Sắp hết hàng" : "Còn hàng";
    }
}
