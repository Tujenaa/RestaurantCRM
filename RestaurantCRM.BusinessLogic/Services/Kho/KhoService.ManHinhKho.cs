using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Nghiệp vụ màn hình kho, chuyển nguyên văn từ AdminKhoController.</summary>
    public partial class KhoService
    {
        private const decimal SoLuongToiDa = 1_000_000m;

        // GET: api/AdminKho - Danh sách tồn kho nguyên vật liệu
        //   CanhBao: HetHang (tồn <= 0) / SapHet (tồn <= tồn tối thiểu) / DuHang.
        public async Task<List<TonKhoDto>> DanhSachTonKhoAsync()
        {
            var ds = await _service.Query<NguyenLieu>()
                .AsNoTracking()
                .OrderBy(nl => nl.SoLuongTon)
                .Select(nl => new TonKhoDto
                {
                    MaNguyenLieu = nl.MaNguyenLieu,
                    TenNguyenLieu = nl.TenNguyenLieu,
                    DonViTinh = nl.DonViTinh,
                    SoLuongTon = nl.SoLuongTon ?? 0,
                    GiaNhapGanNhat = nl.GiaNhapGanNhat ?? 0,
                    GiaVonBinhQuan = nl.GiaVonBinhQuan > 0 ? nl.GiaVonBinhQuan : (nl.GiaNhapGanNhat ?? 0),
                    TonToiThieu = nl.TonToiThieu,
                    TrangThai = nl.TrangThai ?? "Active",
                    CanhBao = (nl.SoLuongTon ?? 0) <= 0 ? "HetHang" : (nl.SoLuongTon ?? 0) <= nl.TonToiThieu ? "SapHet" : "DuHang",
                    // Tương thích ngược với client cũ
                    MaMon = nl.MaNguyenLieu,
                    TenMon = nl.TenNguyenLieu
                })
                .ToListAsync();

            return ds;
        }

        // POST: api/AdminKho/KiemKe - Kiểm kê: đưa tồn theo sổ về đúng tồn thực tế
        public async Task<KetQua<KiemKeKetQua>> LapPhieuKiemKeAsync(KiemKeRequest request)
        {
            if (request?.ChiTiet == null || !request.ChiTiet.Any())
                return KetQua.BadRequest("Phiếu kiểm kê phải có ít nhất một nguyên liệu.");

            var maNhanVien = await TimMaNhanVienAsync(request.MaNhanVien);
            if (maNhanVien == null)
                return KetQua.BadRequest("Thiếu hoặc sai nhân viên kiểm kê.");

            var loi = new List<string>();
            int dong = 0;
            foreach (var item in request.ChiTiet)
            {
                dong++;
                if (string.IsNullOrWhiteSpace(item.MaNguyenLieu))
                    loi.Add($"Dòng {dong}: chưa chọn nguyên liệu.");
                if (item.TonThucTe < 0 || item.TonThucTe >= SoLuongToiDa || decimal.Round(item.TonThucTe, 2) != item.TonThucTe)
                    loi.Add($"Dòng {dong}: tồn thực tế phải >= 0 và tối đa 2 chữ số thập phân.");
            }
            if (request.ChiTiet.GroupBy(c => c.MaNguyenLieu?.Trim() ?? "", StringComparer.OrdinalIgnoreCase).Any(g => g.Key != "" && g.Count() > 1))
                loi.Add("Mỗi nguyên liệu chỉ được kiểm kê 1 dòng trong 1 phiếu.");
            if (loi.Any())
                return KetQua.BadRequest(string.Join("\n", loi));

            var maChungTu = KhoService.TaoMaChungTu("KK");
            var ketQua = new List<object>();
            using var transaction = await _service.BeginTransactionAsync();
            try
            {
                foreach (var item in request.ChiTiet.OrderBy(c => c.MaNguyenLieu.Trim(), StringComparer.Ordinal))
                {
                    var lyDo = !string.IsNullOrWhiteSpace(item.LyDo) ? item.LyDo.Trim()
                             : !string.IsNullOrWhiteSpace(request.GhiChu) ? request.GhiChu.Trim()
                             : null;

                    var kk = await KiemKeAsync(item.MaNguyenLieu.Trim(), item.TonThucTe, maChungTu, maNhanVien,
                        lyDo == null ? null : $"Kiểm kê: {lyDo}");
                    if (kk.Loi != null)
                    {
                        await transaction.RollbackAsync();
                        return KetQua.BadRequest(kk.Loi);
                    }
                    // Có chênh lệch thì bắt buộc giải trình (chênh lệch chỉ biết sau khi khóa và đọc tồn theo sổ)
                    if (kk.ChenhLech != 0 && lyDo == null)
                    {
                        await transaction.RollbackAsync();
                        return KetQua.BadRequest($"Nguyên liệu '{item.MaNguyenLieu}' chênh lệch {kk.ChenhLech:+#,##0.##;-#,##0.##} so với sổ (sổ: {kk.TonTheoSo:N2}), vui lòng nhập lý do.");
                    }

                    ketQua.Add(new KiemKeDongKetQua
                    {
                        MaNguyenLieu = item.MaNguyenLieu.Trim(),
                        TonTheoSo = kk.TonTheoSo,
                        TonThucTe = item.TonThucTe,
                        ChenhLech = kk.ChenhLech
                    });
                }

                await _service.SaveChangesAsync();
                await transaction.CommitAsync();
                return KetQua.Ok(new KiemKeKetQua { Message = "Đã ghi nhận kiểm kê.", MaChungTu = maChungTu, ChiTiet = ketQua });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return KetQua.LoiHeThong("Lỗi khi kiểm kê: " + ex.Message);
            }
        }

        // GET: api/AdminKho/TheKho/{maNguyenLieu}?tuNgay=2026-01-01&denNgay=2026-12-31 - Lịch sử biến động 1 nguyên liệu
        public async Task<KetQua<TheKhoDto>> TheKhoAsync(string maNguyenLieu, DateTime? tuNgay, DateTime? denNgay)
        {
            var nl = await _service.Query<NguyenLieu>().AsNoTracking()
                .Where(n => n.MaNguyenLieu == maNguyenLieu)
                .Select(n => new { n.MaNguyenLieu, n.TenNguyenLieu, n.DonViTinh, SoLuongTon = n.SoLuongTon ?? 0 })
                .FirstOrDefaultAsync();
            if (nl == null) return KetQua.NotFound("Không tìm thấy nguyên vật liệu.");

            var q = _service.Query<LichSuKho>().AsNoTracking().Where(l => l.MaNguyenLieu == maNguyenLieu);
            if (tuNgay.HasValue) q = q.Where(l => l.ThoiGian >= tuNgay.Value.Date);
            if (denNgay.HasValue) q = q.Where(l => l.ThoiGian < denNgay.Value.Date.AddDays(1));

            var dong = await q
                .OrderBy(l => l.ThoiGian).ThenBy(l => l.MaLichSu)
                .Select(l => new TheKhoDongDto
                {
                    MaLichSu = l.MaLichSu,
                    ThoiGian = l.ThoiGian,
                    Loai = l.Loai,
                    SoLuong = l.SoLuong,
                    TonSau = l.TonSau,
                    DonGia = l.DonGia,
                    MaChungTu = l.MaChungTu,
                    MaNhanVien = l.MaNhanVien,
                    TenNhanVien = l.MaNhanVienNavigation != null ? l.MaNhanVienNavigation.HoTen : null,
                    GhiChu = l.GhiChu
                })
                .ToListAsync();

            return KetQua.Ok(new TheKhoDto
            {
                MaNguyenLieu = nl.MaNguyenLieu,
                TenNguyenLieu = nl.TenNguyenLieu,
                DonViTinh = nl.DonViTinh,
                TonHienTai = nl.SoLuongTon,
                TongNhap = dong.Where(d => d.SoLuong > 0).Sum(d => d.SoLuong),
                TongXuat = -dong.Where(d => d.SoLuong < 0).Sum(d => d.SoLuong),
                ChiTiet = dong
            });
        }

        // GET: api/AdminKho/DoiSoat - Nguyên liệu có tồn kho khác tổng sổ kho (bình thường phải rỗng)
        public async Task<DoiSoatDto> DoiSoatAsync()
        {
            var tongSo = _service.Query<LichSuKho>()
                .GroupBy(l => l.MaNguyenLieu)
                .Select(g => new { MaNguyenLieu = g.Key, Tong = g.Sum(x => x.SoLuong) });

            // Giữ nguyên truy vấn với anonymous type (có Where sau Select), chỉ đổi sang record sau khi đọc xong
            var lech = await _service.Query<NguyenLieu>().AsNoTracking()
                .Select(n => new
                {
                    n.MaNguyenLieu,
                    n.TenNguyenLieu,
                    TonKho = n.SoLuongTon ?? 0,
                    TongSoKho = tongSo.Where(t => t.MaNguyenLieu == n.MaNguyenLieu).Select(t => (decimal?)t.Tong).FirstOrDefault() ?? 0
                })
                .Where(x => x.TonKho != x.TongSoKho)
                .ToListAsync();

            return new DoiSoatDto
            {
                HopLe = !lech.Any(),
                ThongBao = lech.Any()
                    ? $"Có {lech.Count} nguyên liệu tồn kho không khớp sổ kho."
                    : "Tồn kho khớp hoàn toàn với sổ kho.",
                ChiTiet = lech.Select(x => new DoiSoatDongDto
                {
                    MaNguyenLieu = x.MaNguyenLieu,
                    TenNguyenLieu = x.TenNguyenLieu,
                    TonKho = x.TonKho,
                    TongSoKho = x.TongSoKho
                }).ToList()
            };
        }
    }
}
