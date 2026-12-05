namespace RestaurantCRM.BusinessLogic.DTOs
{
    // ───────────── KhaoSatController (khách) ─────────────

    /// <summary>KhaoSat GET DanhSach — 1 khảo sát.</summary>
    public sealed record KhaoSatKhachDto
    {
        public string MaKhaoSat { get; init; } = null!;
        public string? TieuDe { get; init; }
        public int SoCauHoi { get; init; }
        public bool DaTraLoi { get; init; }
    }

    /// <summary>KhaoSat GET LichSu — 1 phiếu đã gửi.</summary>
    public sealed record LichSuKhaoSatDto
    {
        public string? MaKhaoSat { get; init; }
        public string TieuDe { get; init; } = null!;
        public DateTime? NgayGui { get; init; }
    }

    /// <summary>KhaoSat GET {id} — 1 tùy chọn.</summary>
    public sealed record TuyChonKhaoSatKhachDto
    {
        public string MaTuyChon { get; init; } = null!;
        public string? NoiDungTuyChon { get; init; }
    }

    /// <summary>KhaoSat GET {id} — 1 câu hỏi.</summary>
    public sealed record CauHoiKhaoSatKhachDto
    {
        public string MaCauHoi { get; init; } = null!;
        public string? NoiDungCauHoi { get; init; }
        public string? LoaiCauHoi { get; init; }
        public bool ChonNhieu { get; init; }
        public IEnumerable<TuyChonKhaoSatKhachDto> TuyChon { get; init; } = null!;
    }

    /// <summary>KhaoSat GET {id}.</summary>
    public sealed record KhaoSatKhachChiTietDto
    {
        public string MaKhaoSat { get; init; } = null!;
        public string? TieuDe { get; init; }
        public IEnumerable<CauHoiKhaoSatKhachDto> CauHoi { get; init; } = null!;
    }

    // ───────────── Hồ sơ sở thích (KhaoSatController/SoThich) ─────────────

    /// <summary>KhaoSat GET SoThich khi chưa có bộ hồ sơ — thay anonymous <c>new { coHoSo = false }</c>.</summary>
    public sealed record SoThichChuaCoHoSoDto
    {
        public bool CoHoSo { get; init; }
    }

    /// <summary>KhaoSat GET SoThich — 1 đáp án.</summary>
    public sealed record SoThichTuyChonDto
    {
        public string MaTuyChon { get; init; } = null!;
        public string? NoiDungTuyChon { get; init; }
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public string? DuongDanAnh { get; init; }
        public bool NgungBan { get; init; }
        public bool DaChon { get; init; }
    }

    /// <summary>KhaoSat GET SoThich — 1 câu hỏi.</summary>
    public sealed record SoThichCauHoiDto
    {
        public string MaCauHoi { get; init; } = null!;
        public string? NoiDungCauHoi { get; init; }
        public string? LoaiCauHoi { get; init; }
        public bool ChonNhieu { get; init; }
        public bool LaMonYeuThich { get; init; }
        public bool LaDiUng { get; init; }
        public IEnumerable<SoThichTuyChonDto> TuyChon { get; init; } = null!;
        public string? NoiDung { get; init; }
    }

    /// <summary>KhaoSat GET SoThich — hồ sơ sở thích của khách.</summary>
    public sealed record SoThichHoSoDto
    {
        public bool CoHoSo { get; init; }
        public string MaKhaoSat { get; init; } = null!;
        public string? TieuDe { get; init; }
        public bool CoMonYeuThich { get; init; }
        public string? MaCauMonYeuThich { get; init; }
        public bool DaKhaiBao { get; init; }
        public DateTime? NgayCapNhat { get; init; }
        public IEnumerable<SoThichCauHoiDto> CauHoi { get; init; } = null!;
    }

    /// <summary>KhaoSat GET SoThich/MonYeuThich — thay anonymous <c>new { coMonYeuThich, maMons }</c>.</summary>
    public sealed record MonYeuThichDto
    {
        public bool CoMonYeuThich { get; init; }
        public List<string> MaMons { get; init; } = null!;
    }

    /// <summary>KhaoSat PUT SoThich — thay anonymous <c>new { message, daKhaiBao, ngayCapNhat }</c>.</summary>
    public sealed record LuuSoThichKetQua
    {
        public string Message { get; init; } = null!;
        public bool DaKhaiBao { get; init; }
        public DateTime? NgayCapNhat { get; init; }
    }

    /// <summary>KhaoSat PUT SoThich/MonYeuThich/{maMon} — thay anonymous <c>new { yeuThich, message }</c>.</summary>
    public sealed record MonYeuThichKetQua
    {
        public bool YeuThich { get; init; }
        public string Message { get; init; } = null!;
    }

    // ───────────── AdminKhaoSatController ─────────────

    /// <summary>AdminKhaoSat GET list — 1 khảo sát (Select của EF).</summary>
    public sealed record KhaoSatQuanTriDto
    {
        public string MaKhaoSat { get; init; } = null!;
        public string? TieuDe { get; init; }
        public string? TrangThai { get; init; }
        public DateTime? NgayTao { get; init; }
        public string? MaNhanVien { get; init; }
        public string? NguoiTao { get; init; }
        public int SoCauHoi { get; init; }
        public int SoNguoiTraLoi { get; init; }
        public int SoDoiTuong { get; init; }
    }

    /// <summary>AdminKhaoSat GET {id} — 1 tùy chọn.</summary>
    public sealed record TuyChonQuanTriDto
    {
        public string MaTuyChon { get; init; } = null!;
        public string? NoiDungTuyChon { get; init; }
        public string? MaMon { get; init; }
        public string? TenMon { get; init; }
        public bool NgungBan { get; init; }
        public bool DaCoNguoiChon { get; init; }
    }

    /// <summary>AdminKhaoSat GET {id} — 1 câu hỏi.</summary>
    public sealed record CauHoiQuanTriDto
    {
        public string MaCauHoi { get; init; } = null!;
        public string? NoiDungCauHoi { get; init; }
        public string? LoaiCauHoi { get; init; }
        public bool ChonNhieu { get; init; }
        public bool LaCauMonYeuThich { get; init; }
        public bool DaCoTraLoi { get; init; }
        public IEnumerable<TuyChonQuanTriDto> TuyChon { get; init; } = null!;
    }

    /// <summary>AdminKhaoSat GET {id}.</summary>
    public sealed record KhaoSatQuanTriChiTietDto
    {
        public string MaKhaoSat { get; init; } = null!;
        public string? TieuDe { get; init; }
        public string? TrangThai { get; init; }
        public DateTime? NgayTao { get; init; }
        public string? MaNhanVien { get; init; }
        public bool LaSoThich { get; init; }
        public int SoNguoiTraLoi { get; init; }
        public bool DaCoPhieu { get; init; }
        public int SoDoiTuong { get; init; }
        public IEnumerable<CauHoiQuanTriDto> CauHoi { get; init; } = null!;
    }

    /// <summary>AdminKhaoSat POST / POST SoThich — thay anonymous <c>new { message, MaKhaoSat }</c>.</summary>
    public sealed record KhaoSatKetQua
    {
        public string Message { get; init; } = null!;
        public string MaKhaoSat { get; init; } = null!;
    }

    /// <summary>AdminKhaoSat GET SoThich — thay anonymous <c>new { MaKhaoSat }</c>.</summary>
    public sealed record BoSoThichDto
    {
        public string MaKhaoSat { get; init; } = null!;
    }

    /// <summary>AdminKhaoSat PUT status / DELETE (tự đóng) — thay anonymous <c>new { message, trangThai }</c>.</summary>
    public sealed record TrangThaiKhaoSatKetQua
    {
        public string Message { get; init; } = null!;
        public string TrangThai { get; init; } = null!;
    }

    /// <summary>AdminKhaoSat POST {id}/CauHoi — thay anonymous <c>new { message, MaCauHoi }</c>.</summary>
    public sealed record ThemCauHoiKetQua
    {
        public string Message { get; init; } = null!;
        public string MaCauHoi { get; init; } = null!;
    }

    /// <summary>AdminKhaoSat GET SoThich/KhachHang — 1 khách.</summary>
    public sealed record SoThichTongHopKhachDto
    {
        public string MaKhachHang { get; init; } = null!;
        public List<string> MaTuyChons { get; init; } = null!;
        public List<string?> MaCauHois { get; init; } = null!;
    }

    /// <summary>AdminKhaoSat GET {id}/DoiTuong — 1 khách được mời.</summary>
    public sealed record DoiTuongKhaoSatDto
    {
        public string MaKhachHang { get; init; } = null!;
        public string? HoTen { get; init; }
        public string? SoDienThoai { get; init; }
        public bool DaHoanThanh { get; init; }
    }

    /// <summary>AdminKhaoSat PUT {id}/DoiTuong — thay anonymous <c>new { message, soDoiTuong }</c>.</summary>
    public sealed record LuuDoiTuongKetQua
    {
        public string Message { get; init; } = null!;
        public int SoDoiTuong { get; init; }
    }

    /// <summary>AdminKhaoSat GET {id}/results — thống kê 1 tùy chọn.</summary>
    public sealed record ThongKeTuyChonDto
    {
        public string MaTuyChon { get; init; } = null!;
        public string? NoiDungTuyChon { get; init; }
        public int SoNguoiChon { get; init; }
        public double TyLe { get; init; }
    }

    /// <summary>AdminKhaoSat GET {id}/results — 1 câu trả lời tự luận.</summary>
    public sealed record TraLoiTuLuanDto
    {
        public string? NoiDung { get; init; }
        public string? TenKhachHang { get; init; }
        public DateTime? NgayTraLoi { get; init; }
    }

    /// <summary>
    /// AdminKhaoSat GET {id}/results — kết quả 1 câu hỏi (thay 2 anonymous của AggregateQuestionResults).
    /// Câu trắc nghiệm: KetQuaTN có giá trị, 2 trường tự luận null; câu tự luận thì ngược lại.
    /// </summary>
    public sealed record KetQuaCauHoiKhaoSatDto
    {
        public string MaCauHoi { get; init; } = null!;
        public string? NoiDungCauHoi { get; init; }
        public string LoaiCauHoi { get; init; } = null!;
        public bool ChonNhieu { get; init; }
        public string? GhiChu { get; init; }
        public int SoLuotTraLoi { get; init; }
        public List<ThongKeTuyChonDto>? KetQuaTN { get; init; }
        public List<string?>? KetQuaTuLuan { get; init; }
        public List<TraLoiTuLuanDto>? TraLoiTuLuan { get; init; }
    }

    /// <summary>AdminKhaoSat GET {id}/results.</summary>
    public sealed record KetQuaKhaoSatDto
    {
        public string MaKhaoSat { get; init; } = null!;
        public string? TieuDe { get; init; }
        public string? TrangThai { get; init; }
        public int TongSoNguoiTraLoi { get; init; }
        public int SoDoiTuong { get; init; }
        public List<object> ChiTiet { get; init; } = null!;
    }
}
