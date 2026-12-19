using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RestaurantCRM.App.Models {
    public class HoaDonDto {
        [JsonPropertyName("maHoaDon")]
        public string MaHoaDon { get; set; }

        [JsonPropertyName("ngayDat")]
        public DateTime? NgayDat { get; set; }

        [JsonPropertyName("maKhachHang")]
        public string MaKhachHang { get; set; }

        [JsonPropertyName("tenKhachHang")]
        public string TenKhachHang { get; set; }

        [JsonPropertyName("soDienThoai")]
        public string SoDienThoai { get; set; }

        [JsonPropertyName("diaChiGiao")]
        public string DiaChiGiao { get; set; }

        [JsonPropertyName("trangThai")]
        public string TrangThai { get; set; }

        [JsonPropertyName("tongTienHang")]
        public double? TongTienHang { get; set; }

        [JsonPropertyName("tongThanhToan")]
        public double? TongThanhToan { get; set; }

        [JsonPropertyName("maNhanVien")]
        public string MaNhanVien { get; set; }

        [JsonPropertyName("tenNhanVien")]
        public string TenNhanVien { get; set; }

        [JsonPropertyName("phuongThucThanhToan")]
        public string PhuongThucThanhToan { get; set; } = "Tiền mặt (Tại quầy)";

        // Helper cho hiển thị DataGridView
        public string NgayDatHienThi => NgayDat?.ToString("dd/MM/yyyy HH:mm") ?? "-";
        public string TongTienHienThi => (TongThanhToan ?? 0).ToString("N0") + " đ";
    }

    public class ChiTietHoaDonDto {
        [JsonPropertyName("maMon")]
        public string MaMon { get; set; }

        [JsonPropertyName("tenMon")]
        public string TenMon { get; set; }

        [JsonPropertyName("soLuong")]
        public int SoLuong { get; set; }

        [JsonPropertyName("donGiaGoc")]
        public double? DonGiaGoc { get; set; }

        [JsonPropertyName("donGiaSauGiam")]
        public double? DonGiaSauGiam { get; set; }

        [JsonPropertyName("tienGiamMon")]
        public double? TienGiamMon { get; set; }

        [JsonPropertyName("thanhTien")]
        public double? ThanhTien { get; set; }

        [JsonPropertyName("loaiChietKhau")]
        public string LoaiChietKhau { get; set; }

        [JsonPropertyName("maKhuyenMai")]
        public string MaKhuyenMai { get; set; }

        [JsonPropertyName("tenChuongTrinh")]
        public string TenChuongTrinh { get; set; }

        [JsonPropertyName("tenLoaiMonKm")]
        public string TenLoaiMonKm { get; set; }

        // Đơn giá hiển thị trên hóa đơn: Luôn là ĐƠN GIÁ GỐC theo quy chuẩn hóa đơn
        public string DonGiaHienThi => ((DonGiaGoc.HasValue && DonGiaGoc.Value > 0) ? DonGiaGoc.Value : (DonGiaSauGiam ?? 0)).ToString("N0") + " đ";

        // Chiết khấu được trừ trên món ăn này
        public double ChietKhauTinhToan => (TienGiamMon.HasValue && TienGiamMon.Value > 0)
            ? TienGiamMon.Value
            : Math.Max(0, ((DonGiaGoc ?? DonGiaSauGiam ?? 0) - (DonGiaSauGiam ?? 0)) * SoLuong);

        /// <summary>Nhãn ngắn nguồn chiết khấu: "KM món", "KM loại", hoặc null.</summary>
        public string NhanLoaiChietKhau {
            get {
                if (string.Equals(LoaiChietKhau, "MON", StringComparison.OrdinalIgnoreCase)) return "KM món";
                if (string.Equals(LoaiChietKhau, "LOAI", StringComparison.OrdinalIgnoreCase)) return "KM loại";
                return null;
            }
        }

        public string ChietKhauHienThi {
            get {
                if (ChietKhauTinhToan <= 0) return "—";
                string tien = "-" + ChietKhauTinhToan.ToString("N0") + " đ";
                string nhan = NhanLoaiChietKhau;
                return nhan != null ? $"{tien} ({nhan})" : tien;
            }
        }

        /// <summary>Chi tiết đầy đủ khi rê chuột vào ô Chiết khấu.</summary>
        public string ChietKhauTooltip {
            get {
                if (ChietKhauTinhToan <= 0) return null;
                var parts = new List<string>();
                if (string.Equals(LoaiChietKhau, "MON", StringComparison.OrdinalIgnoreCase))
                    parts.Add("Khuyến mãi theo món");
                else if (string.Equals(LoaiChietKhau, "LOAI", StringComparison.OrdinalIgnoreCase))
                    parts.Add(!string.IsNullOrWhiteSpace(TenLoaiMonKm)
                        ? $"Khuyến mãi theo loại ({TenLoaiMonKm})"
                        : "Khuyến mãi theo loại món");
                else
                    parts.Add("Chiết khấu món");

                if (!string.IsNullOrWhiteSpace(MaKhuyenMai)) parts.Add("Mã: " + MaKhuyenMai);
                if (!string.IsNullOrWhiteSpace(TenChuongTrinh)) parts.Add("CT: " + TenChuongTrinh);
                return string.Join(" · ", parts);
            }
        }

        public string ThanhTienHienThi => (ThanhTien ?? 0).ToString("N0") + " đ";
    }

    public static class HoaDonDiscountLabel {
        /// <summary>Nhãn tổng chiết khấu tầng 1 sát thực tế đơn hàng (theo món / theo loại / cả hai).</summary>
        public static string TongNhan(IEnumerable<ChiTietHoaDonDto> items) {
            if (items == null) return "Chiết khấu món";
            bool coMon = false, coLoai = false;
            foreach (var c in items) {
                if (c.ChietKhauTinhToan <= 0) continue;
                if (string.Equals(c.LoaiChietKhau, "MON", StringComparison.OrdinalIgnoreCase)) coMon = true;
                else if (string.Equals(c.LoaiChietKhau, "LOAI", StringComparison.OrdinalIgnoreCase)) coLoai = true;
            }
            if (coMon && coLoai) return "Chiết khấu món/loại";
            if (coLoai) return "Chiết khấu loại";
            return "Chiết khấu món";
        }
    }

    public class KhachHangOrderDto {
        [JsonPropertyName("hoTen")]
        public string HoTen { get; set; }

        [JsonPropertyName("soDienThoai")]
        public string SoDienThoai { get; set; }
    }

    public class ThanhToanOrderDto {
        [JsonPropertyName("phuongThuc")]
        public string PhuongThuc { get; set; }

        [JsonPropertyName("ngayThanhToan")]
        public DateTime? NgayThanhToan { get; set; }

        [JsonPropertyName("soTien")]
        public double? SoTien { get; set; }

        [JsonPropertyName("trangThai")]
        public string TrangThai { get; set; }
    }

    public class HoaDonDetailDto {
        [JsonPropertyName("maHoaDon")]
        public string MaHoaDon { get; set; }

        [JsonPropertyName("ngayDat")]
        public DateTime? NgayDat { get; set; }

        [JsonPropertyName("trangThai")]
        public string TrangThai { get; set; }

        [JsonPropertyName("diaChiGiao")]
        public string DiaChiGiao { get; set; }

        [JsonPropertyName("tongTienHang")]
        public double? TongTienHang { get; set; }

        [JsonPropertyName("tienGiamVoucher")]
        public double? TienGiamVoucher { get; set; }

        [JsonPropertyName("tongThanhToan")]
        public double? TongThanhToan { get; set; }

        [JsonPropertyName("khachHang")]
        public KhachHangOrderDto KhachHang { get; set; }

        [JsonPropertyName("nhanVienPhuTrach")]
        public string NhanVienPhuTrach { get; set; }

        [JsonPropertyName("khuyenMai")]
        public string KhuyenMai { get; set; }

        [JsonPropertyName("thanhToan")]
        public List<ThanhToanOrderDto> ThanhToan { get; set; } = new List<ThanhToanOrderDto>();

        [JsonPropertyName("chiTiet")]
        public List<ChiTietHoaDonDto> ChiTiet { get; set; } = new List<ChiTietHoaDonDto>();
    }

    public class LichSuTrangThaiDto {
        [JsonPropertyName("maLichSu")]
        public string MaLichSu { get; set; }

        [JsonPropertyName("trangThai")]
        public string TrangThai { get; set; }

        [JsonPropertyName("thoiGian")]
        public DateTime? ThoiGian { get; set; }

        [JsonPropertyName("ghiChu")]
        public string GhiChu { get; set; }

        public string ThoiGianHienThi => ThoiGian?.ToString("dd/MM/yyyy HH:mm:ss") ?? "-";
    }

    public class UpdateOrderStatusRequestDto {
        [JsonPropertyName("trangThaiMoi")]
        public string TrangThaiMoi { get; set; }

        [JsonPropertyName("ghiChu")]
        public string GhiChu { get; set; }

        [JsonPropertyName("maNhanVien")]
        public string MaNhanVien { get; set; }

        /// <summary>Chỉ khi hủy đơn Preparing / Delivering: true = hoàn nguyên liệu về kho, false = không (đã chế biến).</summary>
        [JsonPropertyName("hoanKho")]
        public bool? HoanKho { get; set; }
    }

    public class CreateOrderRequestDto {
        [JsonPropertyName("maKhachHang")]
        public string MaKhachHang { get; set; }

        [JsonPropertyName("tenKhachHang")]
        public string TenKhachHang { get; set; }

        [JsonPropertyName("soDienThoai")]
        public string SoDienThoai { get; set; }

        [JsonPropertyName("diaChiGiao")]
        public string DiaChiGiao { get; set; }

        [JsonPropertyName("maKmvoucher")]
        public string MaKmvoucher { get; set; }

        [JsonPropertyName("phuongThucThanhToan")]
        public string PhuongThucThanhToan { get; set; }

        [JsonPropertyName("maNhanVien")]
        public string MaNhanVien { get; set; }

        /// <summary>Tổng thanh toán đã báo khách (theo server). Server từ chối (409) nếu tính ra số khác.</summary>
        [JsonPropertyName("tongThanhToanDuKien")]
        public double? TongThanhToanDuKien { get; set; }

        [JsonPropertyName("items")]
        public List<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
    }

    /// <summary>Kết quả api/HoaDon/TinhTienGioHang: số tiền do server tính (nguồn sự thật khi báo giá cho khách).</summary>
    public class CartPreviewResponseDto {
        [JsonPropertyName("tongTienHang")]
        public double TongTienHang { get; set; }

        [JsonPropertyName("tienGiamVoucher")]
        public double TienGiamVoucher { get; set; }

        [JsonPropertyName("tongThanhToan")]
        public double TongThanhToan { get; set; }

        [JsonPropertyName("voucherHopLe")]
        public bool VoucherHopLe { get; set; } = true;

        [JsonPropertyName("thongBaoVoucher")]
        public string ThongBaoVoucher { get; set; }

        [JsonPropertyName("chiTiet")]
        public List<CartPreviewItemDto> ChiTiet { get; set; } = new List<CartPreviewItemDto>();
    }

    public class CartPreviewItemDto {
        [JsonPropertyName("maMon")]
        public string MaMon { get; set; }

        [JsonPropertyName("soLuong")]
        public int SoLuong { get; set; }

        [JsonPropertyName("soLuongDuocGiam")]
        public int SoLuongDuocGiam { get; set; }

        [JsonPropertyName("donGiaGoc")]
        public double DonGiaGoc { get; set; }

        [JsonPropertyName("donGiaSauGiam")]
        public double DonGiaSauGiam { get; set; }

        [JsonPropertyName("tienGiamMon")]
        public double TienGiamMon { get; set; }

        [JsonPropertyName("thanhTien")]
        public double ThanhTien { get; set; }

        /// <summary>Các phân đoạn giá do server phân bổ quỹ suất (nguồn giá duy nhất hiển thị trên POS).</summary>
        [JsonPropertyName("phanDoan")]
        public List<CartPreviewSegmentDto> PhanDoan { get; set; } = new List<CartPreviewSegmentDto>();
    }

    public class CartPreviewSegmentDto {
        [JsonPropertyName("soLuong")]
        public int SoLuong { get; set; }

        [JsonPropertyName("donGiaSauGiam")]
        public double DonGiaSauGiam { get; set; }

        [JsonPropertyName("tienGiamDonVi")]
        public double TienGiamDonVi { get; set; }

        [JsonPropertyName("maKhuyenMai")]
        public string MaKhuyenMai { get; set; }
    }

    public class CreateOrderItemDto {
        [JsonPropertyName("maMon")]
        public string MaMon { get; set; }

        [JsonPropertyName("soLuong")]
        public int SoLuong { get; set; }

        [JsonPropertyName("maVoucherMon")]
        public string MaVoucherMon { get; set; }
    }

    public class CreateOrderResponseDto {
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("maHoaDon")]
        public string MaHoaDon { get; set; }

        [JsonPropertyName("tongTienHang")]
        public double? TongTienHang { get; set; }

        [JsonPropertyName("tienGiamVoucher")]
        public double? TienGiamVoucher { get; set; }

        [JsonPropertyName("tongThanhToan")]
        public double? TongThanhToan { get; set; }
    }

    public class CartCheckResponseDto {
        [JsonPropertyName("hopLe")]
        public bool HopLe { get; set; }

        [JsonPropertyName("thongBao")]
        public string ThongBao { get; set; }
    }
}
