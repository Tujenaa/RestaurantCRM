using Microsoft.Extensions.Logging;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.Helpers;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>
    /// Phiếu nhập (AdminPhieuNhapController): chỉ lập và xem. Lập phiếu là cộng kho; phiếu không sửa / hủy được.
    /// Nhập sai thì điều chỉnh tồn bằng kiểm kê (api/AdminKho/KiemKe).
    /// </summary>
    public interface IPhieuNhapService
    {
        /// <summary>AdminPhieuNhapController.GetAll</summary>
        Task<List<PhieuNhapDto>> DanhSachAsync();

        /// <summary>AdminPhieuNhapController.GetById</summary>
        Task<KetQua<PhieuNhapChiTietDto>> ChiTietAsync(string id);

        /// <summary>AdminPhieuNhapController.Create (thành công trả Created, controller dựng CreatedAtAction)</summary>
        Task<KetQua<LapPhieuNhapKetQua>> LapPhieuAsync(PhieuNhapCreateRequest request);
    }

    public class PhieuNhapService : IPhieuNhapService
    {
        /// <summary>Số lượng tối đa 1 dòng (cột DECIMAL(10, 2) và tồn kho cùng kiểu).</summary>
        private const decimal SoLuongToiDa = 1_000_000m;

        private readonly IPhieuNhapRepository _phieuNhap;
        private readonly IMaChungTuRepository _maChungTu;
        private readonly IUnitOfWork _uow;
        private readonly IKhoService _khoService;
        private readonly ILogger<PhieuNhapService> _logger;

        public PhieuNhapService(IPhieuNhapRepository phieuNhap, IMaChungTuRepository maChungTu, IUnitOfWork uow, IKhoService khoService, ILogger<PhieuNhapService> logger)
        {
            _phieuNhap = phieuNhap;
            _maChungTu = maChungTu;
            _uow = uow;
            _khoService = khoService;
            _logger = logger;
        }

        // GET: api/AdminPhieuNhap - Lấy danh sách phiếu nhập (chỉ đọc)
        public async Task<List<PhieuNhapDto>> DanhSachAsync()
        {
            var phieuNhaps = await _phieuNhap.DanhSachAsync();

            return phieuNhaps;
        }

        // GET: api/AdminPhieuNhap/{id} - Lấy chi tiết phiếu nhập
        public async Task<KetQua<PhieuNhapChiTietDto>> ChiTietAsync(string id)
        {
            var phieuNhap = await _phieuNhap.LayChiTietAsync(id);

            if (phieuNhap == null)
            {
                return KetQua.NotFound("Không tìm thấy phiếu nhập.");
            }

            var result = new PhieuNhapChiTietDto
            {
                MaPhieuNhap = phieuNhap.MaPhieuNhap,
                MaNhaCungCap = phieuNhap.MaNhaCungCap,
                TenNhaCungCap = phieuNhap.MaNhaCungCapNavigation?.TenNhaCungCap,
                MaNhanVien = phieuNhap.MaNhanVien,
                TenNhanVien = phieuNhap.MaNhanVienNavigation?.HoTen ?? phieuNhap.MaNhanVien ?? "Không rõ",
                NgayNhap = phieuNhap.NgayNhap,
                TongTien = phieuNhap.TongTien,
                GhiChu = phieuNhap.GhiChu,
                ChiTiet =phieuNhap.ChiTietPhieuNhap.OrderBy(c => c.MaChiTiet).Select(c => new ChiTietPhieuNhapDongDto
                {
                    MaChiTiet = c.MaChiTiet,
                    MaNguyenLieu = c.MaNguyenLieu,
                    TenNguyenLieu = c.MaNguyenLieuNavigation?.TenNguyenLieu,
                    DonViTinh = c.MaNguyenLieuNavigation?.DonViTinh,
                    SoLuong = c.SoLuong,
                    DonGiaNhap = c.DonGiaNhap,
                    ThanhTien = c.ThanhTien,
                    // Tương thích ngược với client cũ
                    MaMon = c.MaNguyenLieu,
                    TenMon = c.MaNguyenLieuNavigation?.TenNguyenLieu
                })
            };

            return KetQua.Ok(result);
        }

        // POST: api/AdminPhieuNhap - Lập phiếu nhập và cộng tồn kho nguyên liệu (qua sổ kho)
        public async Task<KetQua<LapPhieuNhapKetQua>> LapPhieuAsync(PhieuNhapCreateRequest request)
        {
            if (request == null || request.ChiTiet == null || !request.ChiTiet.Any())
            {
                return KetQua.BadRequest("Phiếu nhập phải có ít nhất một mặt hàng nguyên liệu.");
            }

            // 1. Kiểm tra toàn bộ dữ liệu trước khi mở transaction, gom mọi lỗi để trả về 1 lần
            var loi = new List<string>();

            var maNhanVien = await _khoService.TimMaNhanVienAsync(request.MaNhanVien);
            if (maNhanVien == null)
            {
                loi.Add(string.IsNullOrWhiteSpace(request.MaNhanVien)
                    ? "Thiếu nhân viên lập phiếu."
                    : $"Không tìm thấy nhân viên '{request.MaNhanVien}'.");
            }

            if (string.IsNullOrWhiteSpace(request.MaNhaCungCap))
            {
                loi.Add("Vui lòng chọn nhà cung cấp.");
            }
            else
            {
                var ncc = await _phieuNhap.LayNhaCungCapAsync(request);
                if (!ncc.TonTai)
                    loi.Add($"Không tìm thấy nhà cung cấp '{request.MaNhaCungCap}'.");
                else if (!string.IsNullOrEmpty(ncc.TrangThai) && !string.Equals(ncc.TrangThai, "Active", StringComparison.OrdinalIgnoreCase))
                    loi.Add($"Nhà cung cấp '{ncc.TenNhaCungCap}' đã ngừng hợp tác, không thể lập phiếu nhập.");
            }

            var dsMaNl = request.ChiTiet.Select(c => c.TargetMaNguyenLieu.Trim()).Where(m => m != "").Distinct().ToList();
            var dsNguyenLieu = await _phieuNhap.LayNguyenLieuTheoMaAsync(dsMaNl);

            int dong = 0;
            foreach (var item in request.ChiTiet)
            {
                dong++;
                var maNl = item.TargetMaNguyenLieu.Trim();
                var nl = dsNguyenLieu.FirstOrDefault(x => string.Equals(x.MaNguyenLieu, maNl, StringComparison.OrdinalIgnoreCase));
                var ten = nl?.TenNguyenLieu ?? maNl;

                if (maNl == "")
                    loi.Add($"Dòng {dong}: chưa chọn nguyên liệu.");
                else if (nl == null)
                    loi.Add($"Dòng {dong}: không tìm thấy nguyên liệu '{maNl}'.");
                else if (string.Equals(nl.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase))
                    loi.Add($"Dòng {dong}: nguyên liệu '{ten}' đã ngừng sử dụng, không nhập kho được.");

                if (item.SoLuong <= 0)
                    loi.Add($"Dòng {dong}: số lượng nhập '{ten}' phải lớn hơn 0.");
                else if (item.SoLuong >= SoLuongToiDa)
                    loi.Add($"Dòng {dong}: số lượng nhập '{ten}' quá lớn.");
                else if (decimal.Round(item.SoLuong, 2) != item.SoLuong)
                    loi.Add($"Dòng {dong}: số lượng nhập '{ten}' tối đa 2 chữ số thập phân.");
                else if (nl != null && !DonViTinhHelper.ChoPhepSoLe(nl.DonViTinh) && decimal.Truncate(item.SoLuong) != item.SoLuong)
                    loi.Add($"Dòng {dong}: nguyên liệu '{ten}' (đơn vị '{nl.DonViTinh}') chỉ cho phép nhập số nguyên.");

                if (item.DonGiaNhap < 0 || double.IsNaN(item.DonGiaNhap) || double.IsInfinity(item.DonGiaNhap))
                    loi.Add($"Dòng {dong}: đơn giá nhập '{ten}' không hợp lệ.");
            }

            if (loi.Any())
            {
                return KetQua.BadRequest(string.Join("\n", loi));
            }

            // 2. Lập phiếu + cộng kho trong 1 transaction
            using var transaction = await _uow.BatDauGiaoDichAsync();
            try
            {
                var maPN = await RestaurantCRM.BusinessLogic.Helpers.CodeGenerator.GenerateMaPhieuNhapAsync(_maChungTu);

                var phieuNhap = new PhieuNhapHang
                {
                    MaPhieuNhap = maPN,
                    MaNhaCungCap = request.MaNhaCungCap!.Trim(),
                    MaNhanVien = maNhanVien,
                    NgayNhap = DateTime.Now,
                    GhiChu = string.IsNullOrWhiteSpace(request.GhiChu) ? null : request.GhiChu.Trim(),
                    TongTien = 0
                };
                _phieuNhap.Them(phieuNhap);

                double tongTien = 0;
                int stt = 0;
                var dongNhap = new List<(string MaNl, decimal SoLuong, double DonGia)>();

                foreach (var item in request.ChiTiet)
                {
                    stt++;
                    var maNl = dsNguyenLieu.First(x => string.Equals(x.MaNguyenLieu, item.TargetMaNguyenLieu.Trim(), StringComparison.OrdinalIgnoreCase)).MaNguyenLieu;
                    var thanhTien = (double)Math.Round(item.SoLuong * (decimal)item.DonGiaNhap, 0, MidpointRounding.AwayFromZero);
                    tongTien += thanhTien;

                    _phieuNhap.ThemChiTiet(new ChiTietPhieuNhap
                    {
                        MaChiTiet = $"{maPN}-{stt:D2}",
                        MaPhieuNhap = maPN,
                        MaNguyenLieu = maNl,
                        SoLuong = item.SoLuong,
                        DonGiaNhap = item.DonGiaNhap,
                        ThanhTien = thanhTien
                    });
                    dongNhap.Add((maNl, item.SoLuong, item.DonGiaNhap));
                }

                phieuNhap.TongTien = tongTien;

                // Phiếu + chi tiết phải có trong CSDL trước (sổ kho tham chiếu tới chứng từ này)
                await _uow.LuuAsync();

                // Cộng kho theo thứ tự mã nguyên liệu (tránh deadlock với các giao dịch kho khác)
                foreach (var d in dongNhap.OrderBy(d => d.MaNl, StringComparer.Ordinal))
                {
                    var loiNhap = await _khoService.NhapAsync(d.MaNl, d.SoLuong, d.DonGia, maPN, maNhanVien,
                        $"Nhập kho theo phiếu {maPN}");
                    if (loiNhap != null)
                    {
                        await transaction.RollbackAsync();
                        return KetQua.BadRequest(loiNhap);
                    }
                }

                // Tự động mở bán lại các món đang OutOfStock nếu sau khi nhập kho đã đủ định lượng (>= 1 suất)
                var maNlDaNhap = dongNhap.Select(d => d.MaNl).Distinct().ToList();
                var monHetHang = await _phieuNhap.LayMonHetHangDungNguyenLieuAsync(maNlDaNhap);

                var maMonMoBanLai = monHetHang
                    .Where(m => KhoService.TinhSoSuatKhaDung(m.DinhLuong) > 0)
                    .Select(m => m.MaMon)
                    .ToList();

                if (maMonMoBanLai.Count > 0)
                {
                    await _phieuNhap.MoBanLaiAsync(maMonMoBanLai);
                }

                await _uow.LuuAsync();
                await transaction.CommitAsync();

                return KetQua.Created(new LapPhieuNhapKetQua { Message = "Lập phiếu nhập thành công", MaPhieuNhap = phieuNhap.MaPhieuNhap });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Lỗi hệ thống khi lập phiếu nhập hàng");
                return KetQua.LoiHeThong("Đã xảy ra lỗi hệ thống khi lập phiếu nhập. Vui lòng thử lại sau.");
            }
        }
    }
}
