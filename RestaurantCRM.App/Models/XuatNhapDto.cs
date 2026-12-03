using System.Collections.Generic;

namespace RestaurantCRM.AdminApp.Models
{
    /// <summary>Kiểu cột khi xuất file (khớp enum KieuCot ở API: 0 = chữ, 1 = số, 2 = ngày).</summary>
    public enum KieuCot
    {
        Chu = 0,
        So = 1,
        Ngay = 2
    }

    public class CotDuLieuDto
    {
        public string TieuDe { get; set; }
        public KieuCot Kieu { get; set; }
    }

    /// <summary>
    /// Bảng dữ liệu gửi lên API để xuất Excel / PDF, cũng dùng để in.
    /// Ô cột số dạng invariant ("1234.5"), ô cột ngày dạng ISO ("2026-12-03T14:30:00").
    /// </summary>
    public class BangDuLieuDto
    {
        public string TieuDe { get; set; }
        public string PhuDe { get; set; }
        public List<CotDuLieuDto> Cot { get; set; } = new List<CotDuLieuDto>();
        public List<List<string>> Dong { get; set; } = new List<List<string>>();
        public string GhiChuCuoi { get; set; }
    }

    public class DongNhapExcelDto
    {
        public int SoDong { get; set; }
        public List<string> GiaTri { get; set; } = new List<string>();
        public bool HopLe { get; set; }
        public string Loi { get; set; }
    }

    public class NhapExcelXemTruocDto
    {
        public string Loai { get; set; }
        public List<string> Cot { get; set; } = new List<string>();
        public List<DongNhapExcelDto> Dong { get; set; } = new List<DongNhapExcelDto>();
        public int SoHopLe { get; set; }
        public int SoLoi { get; set; }
    }

    public class NhapExcelKetQuaDto
    {
        public string Loai { get; set; }
        public List<string> Cot { get; set; } = new List<string>();
        public List<DongNhapExcelDto> Dong { get; set; } = new List<DongNhapExcelDto>();
        public int ThanhCong { get; set; }
        public int ThatBai { get; set; }
    }

    /// <summary>File tải về từ API.</summary>
    public class TepTaiVe
    {
        public byte[] NoiDung { get; set; }
        public string TenFile { get; set; }
    }
}
