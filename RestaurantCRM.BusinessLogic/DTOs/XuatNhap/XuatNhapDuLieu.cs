namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>Kiểu dữ liệu của một cột khi xuất file (quyết định định dạng ô Excel / canh lề PDF).</summary>
    public enum KieuCot
    {
        Chu = 0,
        So = 1,
        Ngay = 2
    }

    /// <summary>Một cột của bảng xuất file.</summary>
    public class CotDuLieu
    {
        public string TieuDe { get; set; } = "";
        public KieuCot Kieu { get; set; } = KieuCot.Chu;
    }

    /// <summary>
    /// Bảng dữ liệu trung gian dùng chung cho xuất Excel / PDF / in.
    /// Giá trị ô luôn là chuỗi: cột <see cref="KieuCot.So"/> dùng số dạng invariant ("1234.5"),
    /// cột <see cref="KieuCot.Ngay"/> dùng ISO-8601 ("2026-12-03T14:30:00").
    /// </summary>
    public class BangDuLieu
    {
        public string TieuDe { get; set; } = "";
        public string? PhuDe { get; set; }
        public List<CotDuLieu> Cot { get; set; } = new();
        public List<List<string?>> Dong { get; set; } = new();
        public string? GhiChuCuoi { get; set; }
    }

    /// <summary>File do tầng nghiệp vụ tạo ra, API trả nguyên về client.</summary>
    public sealed record TepKetQua(byte[] NoiDung, string TenFile, string LoaiNoiDung);

    /// <summary>Một dòng dữ liệu trong file Excel nhập vào (đã kiểm tra).</summary>
    public sealed record DongNhapExcel
    {
        /// <summary>Số dòng thực trong file Excel (để người dùng dò lại).</summary>
        public int SoDong { get; init; }
        public List<string> GiaTri { get; init; } = new();
        public bool HopLe { get; init; }
        public string? Loi { get; init; }
    }

    /// <summary>Kết quả đọc thử file Excel trước khi nhập.</summary>
    public sealed record NhapExcelXemTruoc
    {
        public string Loai { get; init; } = "";
        public List<string> Cot { get; init; } = new();
        public List<DongNhapExcel> Dong { get; init; } = new();
        public int SoHopLe { get; init; }
        public int SoLoi { get; init; }
    }

    /// <summary>Kết quả nhập file Excel: dòng HopLe = true là đã thêm thành công.</summary>
    public sealed record NhapExcelKetQua
    {
        public string Loai { get; init; } = "";
        public List<string> Cot { get; init; } = new();
        public List<DongNhapExcel> Dong { get; init; } = new();
        public int ThanhCong { get; init; }
        public int ThatBai { get; init; }
    }
}
