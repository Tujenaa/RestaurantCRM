namespace RestaurantCRM.BusinessLogic.DTOs
{
    /// <summary>AdminKho GET — 1 dòng tồn kho (thay anonymous trong Select của EF, cùng thứ tự/kiểu).</summary>
    public sealed record TonKhoDto
    {
        public string MaNguyenLieu { get; init; } = null!;
        public string TenNguyenLieu { get; init; } = null!;
        public string DonViTinh { get; init; } = null!;
        public decimal SoLuongTon { get; init; }
        public double GiaNhapGanNhat { get; init; }
        public double GiaVonBinhQuan { get; init; }
        public decimal TonToiThieu { get; init; }
        public string TrangThai { get; init; } = null!;
        public string CanhBao { get; init; } = null!;
        public string MaMon { get; init; } = null!;
        public string TenMon { get; init; } = null!;
    }

    /// <summary>AdminKho POST KiemKe — 1 dòng kết quả (phần tử của List&lt;object&gt; ChiTiet).</summary>
    public sealed record KiemKeDongKetQua
    {
        public string MaNguyenLieu { get; init; } = null!;
        public decimal TonTheoSo { get; init; }
        public decimal TonThucTe { get; init; }
        public decimal ChenhLech { get; init; }
    }

    /// <summary>AdminKho POST KiemKe — thay anonymous <c>new { message, MaChungTu, ChiTiet }</c>.</summary>
    public sealed record KiemKeKetQua
    {
        public string Message { get; init; } = null!;
        public string MaChungTu { get; init; } = null!;
        public List<object> ChiTiet { get; init; } = null!;
    }

    /// <summary>AdminKho GET TheKho — 1 dòng sổ kho.</summary>
    public sealed record TheKhoDongDto
    {
        public string MaLichSu { get; init; } = null!;
        public DateTime ThoiGian { get; init; }
        public string Loai { get; init; } = null!;
        public decimal SoLuong { get; init; }
        public decimal TonSau { get; init; }
        public double? DonGia { get; init; }
        public string? MaChungTu { get; init; }
        public string? MaNhanVien { get; init; }
        public string? TenNhanVien { get; init; }
        public string? GhiChu { get; init; }
    }

    /// <summary>AdminKho GET TheKho.</summary>
    public sealed record TheKhoDto
    {
        public string MaNguyenLieu { get; init; } = null!;
        public string TenNguyenLieu { get; init; } = null!;
        public string DonViTinh { get; init; } = null!;
        public decimal TonHienTai { get; init; }
        public decimal TongNhap { get; init; }
        public decimal TongXuat { get; init; }
        public List<TheKhoDongDto> ChiTiet { get; init; } = null!;
    }

    /// <summary>AdminKho GET DoiSoat — 1 nguyên liệu lệch sổ.</summary>
    public sealed record DoiSoatDongDto
    {
        public string MaNguyenLieu { get; init; } = null!;
        public string TenNguyenLieu { get; init; } = null!;
        public decimal TonKho { get; init; }
        public decimal TongSoKho { get; init; }
    }

    /// <summary>AdminKho GET DoiSoat.</summary>
    public sealed record DoiSoatDto
    {
        public bool HopLe { get; init; }
        public string ThongBao { get; init; } = null!;
        public List<DoiSoatDongDto> ChiTiet { get; init; } = null!;
    }

    /// <summary>AdminPhieuNhap GET list — 1 phiếu.</summary>
    public sealed record PhieuNhapDto
    {
        public string MaPhieuNhap { get; init; } = null!;
        public string? MaNhaCungCap { get; init; }
        public string? TenNhaCungCap { get; init; }
        public string? MaNhanVien { get; init; }
        public string? TenNhanVien { get; init; }
        public DateTime? NgayNhap { get; init; }
        public double? TongTien { get; init; }
        public string? GhiChu { get; init; }
    }

    /// <summary>AdminPhieuNhap GET {id} — 1 dòng chi tiết.</summary>
    public sealed record ChiTietPhieuNhapDongDto
    {
        public string MaChiTiet { get; init; } = null!;
        public string? MaNguyenLieu { get; init; }
        public string? TenNguyenLieu { get; init; }
        public string? DonViTinh { get; init; }
        public decimal? SoLuong { get; init; }
        public double? DonGiaNhap { get; init; }
        public double? ThanhTien { get; init; }
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
    }

    /// <summary>AdminPhieuNhap GET {id}.</summary>
    public sealed record PhieuNhapChiTietDto
    {
        public string MaPhieuNhap { get; init; } = null!;
        public string? MaNhaCungCap { get; init; }
        public string? TenNhaCungCap { get; init; }
        public string? MaNhanVien { get; init; }
        public string TenNhanVien { get; init; } = null!;
        public DateTime? NgayNhap { get; init; }
        public double? TongTien { get; init; }
        public string? GhiChu { get; init; }
        public IEnumerable<ChiTietPhieuNhapDongDto> ChiTiet { get; init; } = null!;
    }

    /// <summary>AdminPhieuNhap POST (body của CreatedAtAction) — thay anonymous <c>new { message, MaPhieuNhap }</c>.</summary>
    public sealed record LapPhieuNhapKetQua
    {
        public string Message { get; init; } = null!;
        public string MaPhieuNhap { get; init; } = null!;
    }
}
