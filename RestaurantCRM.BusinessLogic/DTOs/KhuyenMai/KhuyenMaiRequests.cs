using System;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    // ================= DTOs CHO CHƯƠNG TRÌNH KHUYẾN MÃI =================
    public class ChuongTrinhCreateRequest
    {
        public string TenChuongTrinh { get; set; } = null!;
        public DateOnly? NgayBatDau { get; set; }
        public DateOnly? NgayKetThuc { get; set; }
    }

    public class ChuongTrinhUpdateRequest
    {
        public string TenChuongTrinh { get; set; } = null!;
        public DateOnly? NgayBatDau { get; set; }
        public DateOnly? NgayKetThuc { get; set; }
    }

    // ================= DTOs CHO VOUCHER HÓA ĐƠN =================
    public class VoucherCreateRequest
    {
        public string MaChuongTrinh { get; set; } = null!;
        public string MaVoucher { get; set; } = null!; // Mã chữ hoa như GIAM20K, CHAOHANHPHUC
        public string LoaiGiam { get; set; } = "%"; // "%" hoặc "VND"
        public double GiaTriGiam { get; set; }
        public double? GiaTriDonToiThieu { get; set; }
        public double? GiamToiDa { get; set; } // Giới hạn trần khi giảm %
        public string? PhamViApDung { get; set; } = "TOAN_DON"; // "TOAN_DON", "THEO_LOAI", "THEO_MON"
        public string? MaLoaiMon { get; set; } // Nếu phạm vi là THEO_LOAI
        public string? MaMon { get; set; } // Nếu phạm vi là THEO_MON
        public int? SoLuongToiDa { get; set; } = 1; // Số lượt sử dụng tối đa
    }

    // ================= LỌC LỊCH SỬ SỬ DỤNG KHUYẾN MÃI =================
    public class LichSuKhuyenMaiQuery
    {
        public string? MaChuongTrinh { get; set; }
        public string? PhamVi { get; set; } // "TOAN_DON", "THEO_LOAI", "THEO_MON" hoặc null = tất cả
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; } // tính hết ngày này
        public string? TrangThaiChuongTrinh { get; set; } // "Đang áp dụng", "Chưa diễn ra", "Đã kết thúc" hoặc null = tất cả
        public string? TrangThaiMa { get; set; }          // như trên
    }
}
