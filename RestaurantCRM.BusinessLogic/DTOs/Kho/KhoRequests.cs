using System.Collections.Generic;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    public class KiemKeRequest
    {
        /// <summary>Mã hoặc tên đăng nhập nhân viên kiểm kê (bắt buộc).</summary>
        public string? MaNhanVien { get; set; }

        /// <summary>Ghi chú chung cho đợt kiểm kê.</summary>
        public string? GhiChu { get; set; }

        public List<KiemKeItem> ChiTiet { get; set; } = new();
    }

    public class KiemKeItem
    {
        public string MaNguyenLieu { get; set; } = null!;

        /// <summary>Số lượng đếm được thực tế.</summary>
        public decimal TonThucTe { get; set; }

        /// <summary>Lý do chênh lệch (bắt buộc nếu thực tế khác sổ và không có ghi chú chung).</summary>
        public string? LyDo { get; set; }
    }

    public class PhieuNhapCreateRequest
    {
        public string? MaNhaCungCap { get; set; }
        public string? MaNhanVien { get; set; }
        public string? GhiChu { get; set; }
        public List<ChiTietPhieuNhapRequest> ChiTiet { get; set; } = new List<ChiTietPhieuNhapRequest>();
    }

    public class ChiTietPhieuNhapRequest
    {
        // Nhập hàng theo nguyên liệu
        public string? MaNguyenLieu { get; set; }

        // Hỗ trợ fallback nếu client cũ gửi MaMon
        public string? MaMon { get; set; }

        public string TargetMaNguyenLieu => !string.IsNullOrWhiteSpace(MaNguyenLieu) ? MaNguyenLieu : (MaMon ?? "");

        public decimal SoLuong { get; set; }
        public double DonGiaNhap { get; set; }
    }
}
