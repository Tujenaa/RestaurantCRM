using Microsoft.Extensions.Logging;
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
            var ds = await _kho.DanhSachTonKhoAsync();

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
            using var transaction = await _uow.BatDauGiaoDichAsync();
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

                await _uow.LuuAsync();
                await transaction.CommitAsync();
                await DongBoSauGiaoDichAsync(); // trạng thái món theo tồn kho (không ném lỗi)
                return KetQua.Ok(new KiemKeKetQua { Message = "Đã ghi nhận kiểm kê.", MaChungTu = maChungTu, ChiTiet = ketQua });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Lỗi hệ thống khi lập phiếu kiểm kê kho");
                return KetQua.LoiHeThong("Đã xảy ra lỗi hệ thống khi kiểm kê. Vui lòng thử lại sau.");
            }
        }

        // GET: api/AdminKho/TheKho/{maNguyenLieu}?tuNgay=2026-01-01&denNgay=2026-12-31 - Lịch sử biến động 1 nguyên liệu
        public async Task<KetQua<TheKhoDto>> TheKhoAsync(string maNguyenLieu, DateTime? tuNgay, DateTime? denNgay)
        {
            var thongTin = await _kho.LayNguyenLieuTheKhoAsync(maNguyenLieu);
            if (thongTin == null) return KetQua.NotFound("Không tìm thấy nguyên vật liệu.");
            var nl = thongTin.Value;

            var dong = await _kho.LayTheKhoAsync(maNguyenLieu, tuNgay, denNgay);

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
            var lech = await _kho.LayNguyenLieuLechSoAsync();

            return new DoiSoatDto
            {
                HopLe = !lech.Any(),
                ThongBao = lech.Any()
                    ? $"Có {lech.Count} nguyên liệu tồn kho không khớp sổ kho."
                    : "Tồn kho khớp hoàn toàn với sổ kho.",
                ChiTiet = lech
            };
        }
    }
}
