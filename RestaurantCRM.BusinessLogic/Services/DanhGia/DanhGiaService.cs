using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Đánh giá phía khách (DanhGiaController).</summary>
    public interface IDanhGiaService
    {
        /// <summary>DanhGiaController.GetDanhGiaByMonAn</summary>
        Task<List<DanhGiaMonDto>> TheoMonAsync(string maMon);

        /// <summary>DanhGiaController.GetDanhGiaByKhachHang</summary>
        Task<List<DanhGiaKhachHangDto>> TheoKhachHangAsync(string maKhachHang);

        /// <summary>DanhGiaController.GetDonHangDaDanhGia</summary>
        Task<List<string>> DonHangDaDanhGiaAsync(string maKhachHang);

        /// <summary>DanhGiaController.KiemTraDonHang</summary>
        Task<KiemTraDanhGiaDonHangKetQua> KiemTraDonHangAsync(string maHoaDon);

        /// <summary>DanhGiaController.GetOrderReviewDetail</summary>
        Task<KetQua<OrderReviewDetailDto>> ChiTietDonHangAsync(string maHoaDon);

        /// <summary>DanhGiaController.CreateOrderReviewBatch</summary>
        Task<KetQua<GuiDanhGiaKetQua>> GuiDanhGiaAsync(OrderReviewBatchRequest request);

        /// <summary>DanhGiaController.UpdateOrderReviewBatch</summary>
        Task<KetQua<CapNhatDanhGiaKetQua>> CapNhatDanhGiaAsync(UpdateOrderReviewRequest request);
    }

    public class DanhGiaService : IDanhGiaService
    {
        private readonly IRestaurantService _service;

        public DanhGiaService(IRestaurantService service)
        {
            _service = service;
        }

        // GET: api/DanhGia/MonAn/{maMon} - Lấy danh sách đánh giá của một món ăn
        // Chỉ lấy lượt khách chấm riêng món (có số sao) hoặc có nhận xét món, của đánh giá Hiển thị.
        public async Task<List<DanhGiaMonDto>> TheoMonAsync(string maMon)
        {
            var ctReviews = await _service.Query<ChiTietDanhGia>()
                .Where(ct => ct.MaMon == maMon && ct.MaDanhGiaNavigation.TrangThai)
                .Where(ct => ct.SoSao != null || (ct.NoiDung != null && ct.NoiDung.Trim() != ""))
                .OrderByDescending(ct => ct.MaDanhGiaNavigation.NgayDanhGia)
                .Select(ct => new DanhGiaMonDto
                {
                    MaDanhGia = ct.MaChiTietDanhGia,
                    SoSao = ct.SoSao,
                    NoiDung = ct.NoiDung,
                    NgayDanhGia = ct.MaDanhGiaNavigation.NgayDanhGia,
                    NgayCapNhat = ct.MaDanhGiaNavigation.NgayCapNhat,
                    TenKhachHang = ct.MaDanhGiaNavigation.MaKhachHangNavigation != null
                        ? ct.MaDanhGiaNavigation.MaKhachHangNavigation.HoTen
                        : "Khách ẩn danh",
                    HoiThoai = ct.MaDanhGiaNavigation.TraLoiDanhGia.OrderBy(t => t.NgayGui).Select(t => new HoiThoaiDanhGiaDto
                    {
                        MaTraLoi = t.MaTraLoi,
                        NoiDung = t.NoiDung,
                        NgayGui = t.NgayGui,
                        NguoiTraLoi = t.MaNhanVienNavigation.HoTen
                    })
                })
                .ToListAsync();

            return ctReviews;
        }

        // GET: api/DanhGia/KhachHang/{maKhachHang} - Lấy lịch sử đánh giá của riêng một khách hàng.
        // Gồm cả đánh giá bị ẩn (ẩn chỉ để không hiện công khai); HienThi cho Web gắn nhãn "Không hiển thị công khai".
        public async Task<List<DanhGiaKhachHangDto>> TheoKhachHangAsync(string maKhachHang)
        {
            var danhGias = await _service.Query<DanhGia>()
                .Where(d => d.MaKhachHang == maKhachHang)
                .Include(d => d.MaKhachHangNavigation)
                .Include(d => d.MaMonNavigation)
                .Include(d => d.TraLoiDanhGia)
                .OrderByDescending(d => d.NgayDanhGia)
                .Select(d => new DanhGiaKhachHangDto
                {
                    MaDanhGia = d.MaDanhGia,
                    MaMon = d.MaMon,
                    TenMon = d.MaMon != null && d.MaMonNavigation != null 
                        ? d.MaMonNavigation.TenMon 
                        : (d.MaMon != null ? "Món ăn Lẩu Phố" : "Đánh giá chung đơn hàng"),
                    MaHoaDon = d.MaHoaDon,
                    SoSao = d.SoSao,
                    NoiDung = d.NoiDung,
                    NgayDanhGia = d.NgayDanhGia,
                    NgayCapNhat = d.NgayCapNhat,
                    HienThi = d.TrangThai,
                    TenKhachHang = d.MaKhachHangNavigation != null ? d.MaKhachHangNavigation.HoTen : "Khách hàng",
                    HoiThoai = d.TraLoiDanhGia.OrderByDescending(t => t.NgayGui).Select(t => new HoiThoaiDanhGiaDto
                    {
                        MaTraLoi = t.MaTraLoi,
                        NoiDung = t.NoiDung,
                        NgayGui = t.NgayGui,
                        NguoiTraLoi = t.MaNhanVienNavigation.HoTen
                    })
                })
                .ToListAsync();

            return danhGias;
        }

        // GET: api/DanhGia/DaDanhGia/{maKhachHang} - Danh sách mã đơn hàng mà khách đã đánh giá
        public async Task<List<string>> DonHangDaDanhGiaAsync(string maKhachHang)
        {
            var ordersReviewed = await _service.Query<DanhGia>()
                .Where(d => d.MaKhachHang == maKhachHang && !string.IsNullOrEmpty(d.MaHoaDon))
                .Select(d => d.MaHoaDon!)
                .Distinct()
                .ToListAsync();
            return ordersReviewed;
        }

        // GET: api/DanhGia/KiemTraDonHang/{maHoaDon} - Kiểm tra đơn hàng cụ thể đã có đánh giá chưa
        public async Task<KiemTraDanhGiaDonHangKetQua> KiemTraDonHangAsync(string maHoaDon)
        {
            bool daDanhGia = await _service.Query<DanhGia>().AnyAsync(d => d.MaHoaDon == maHoaDon);
            return new KiemTraDanhGiaDonHangKetQua { MaHoaDon = maHoaDon, DaDanhGia = daDanhGia };
        }

        // GET: api/DanhGia/DonHang/{maHoaDon} - Lấy chi tiết toàn bộ đánh giá của 1 đơn hàng (Master & Detail)
        public async Task<KetQua<OrderReviewDetailDto>> ChiTietDonHangAsync(string maHoaDon)
        {
            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                return KetQua.BadRequest("Mã đơn hàng không hợp lệ.");
            }

            var dg = await _service.Query<DanhGia>()
                .Where(d => d.MaHoaDon == maHoaDon)
                .Include(d => d.MaKhachHangNavigation)
                .Include(d => d.ChiTietDanhGia)
                    .ThenInclude(ct => ct.MaMonNavigation)
                .Include(d => d.TraLoiDanhGia)
                    .ThenInclude(t => t.MaNhanVienNavigation)
                .FirstOrDefaultAsync();

            if (dg == null)
            {
                return KetQua.NotFound("Chưa có đánh giá nào cho đơn hàng này.");
            }

            var dto = new OrderReviewDetailDto
            {
                MaDanhGia = dg.MaDanhGia,
                MaHoaDon = dg.MaHoaDon ?? maHoaDon,
                MaKhachHang = dg.MaKhachHang ?? "",
                TenKhachHang = dg.MaKhachHangNavigation?.HoTen ?? "Khách hàng",
                SoSaoChung = dg.SoSao ?? 5,
                NoiDungChung = dg.NoiDung,
                NgayDanhGia = dg.NgayDanhGia,
                NgayCapNhat = dg.NgayCapNhat,
                HienThi = dg.TrangThai,
                ChiTietMon = dg.ChiTietDanhGia.Select(ct => new DishReviewDetailItemDto
                {
                    MaChiTietDanhGia = ct.MaChiTietDanhGia,
                    MaMon = ct.MaMon,
                    TenMon = ct.MaMonNavigation?.TenMon ?? ct.MaMon,
                    DuongDanAnh = ct.MaMonNavigation?.DuongDanAnh,
                    SoSao = ct.SoSao,
                    NoiDung = ct.NoiDung
                }).ToList(),
                HoiThoai = dg.TraLoiDanhGia.OrderBy(t => t.NgayGui).Select(t => new ReviewReplyDetailDto
                {
                    MaTraLoi = t.MaTraLoi,
                    NoiDung = t.NoiDung,
                    NgayGui = t.NgayGui,
                    NguoiTraLoi = t.MaNhanVienNavigation?.HoTen ?? "Nhân viên Lẩu Phố"
                }).ToList()
            };

            return KetQua.Ok(dto);
        }

        // POST: api/DanhGia/DonHang - Gửi đánh giá toàn bộ đơn hàng (chuẩn Master-Detail)
        // Sao chung bắt buộc; chấm từng món là tùy chọn. Mỗi món trong đơn có đúng 1 dòng CHI_TIET_DANH_GIA,
        // món khách không đánh giá  có SoSao = NULL (không lấy sao chung gán cho món).
        public async Task<KetQua<GuiDanhGiaKetQua>> GuiDanhGiaAsync(OrderReviewBatchRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.MaHoaDon))
            {
                return KetQua.BadRequest("Vui lòng cung cấp mã đơn hàng.");
            }

            if (request.SoSaoChung < 1 || request.SoSaoChung > 5)
            {
                return KetQua.BadRequest("Số sao đánh giá chung phải từ 1 đến 5.");
            }

            var hoaDon = await _service.Query<HoaDon>()
                .Where(h => h.MaHoaDon == request.MaHoaDon)
                .Select(h => new { h.MaKhachHang, h.TrangThai })
                .FirstOrDefaultAsync();
            if (hoaDon == null)
            {
                return KetQua.BadRequest("Không tìm thấy đơn hàng.");
            }
            if (hoaDon.TrangThai != "Completed")
            {
                return KetQua.BadRequest("Chỉ được đánh giá đơn hàng đã hoàn tất.");
            }
            if (string.IsNullOrWhiteSpace(request.MaKhachHang)
                || !string.Equals(hoaDon.MaKhachHang, request.MaKhachHang, StringComparison.OrdinalIgnoreCase))
            {
                return KetQua.BadRequest("Đơn hàng này không thuộc tài khoản của bạn.");
            }

            var loiKhach = await KhachHangValidator.KiemTraHoatDongAsync(_service, request.MaKhachHang);
            if (loiKhach != null) return KetQua.BadRequest(loiKhach);

            // Kiểm tra xem đơn hàng này đã từng được đánh giá chưa
            bool daDanhGia = await _service.Query<DanhGia>().AnyAsync(d => d.MaHoaDon == request.MaHoaDon);
            if (daDanhGia)
            {
                return KetQua.BadRequest("Đơn hàng này đã được đánh giá trước đó.");
            }

            var monTrongDon = await LayMonTrongDonAsync(request.MaHoaDon);
            if (monTrongDon.Count == 0)
            {
                return KetQua.BadRequest("Đơn hàng không có món để đánh giá.");
            }

            // 1. Bản ghi Master: Đánh giá chung toàn đơn hàng (không gắn món)
            var dgChung = new DanhGia
            {
                MaDanhGia = "DG" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                MaKhachHang = request.MaKhachHang,
                MaHoaDon = request.MaHoaDon,
                MaMon = null,
                SoSao = request.SoSaoChung,
                NoiDung = string.IsNullOrWhiteSpace(request.NoiDungChung) ? null : request.NoiDungChung.Trim(),
                NgayDanhGia = DateTime.Now,
                TrangThai = true,
                DaXuLy = false
            };
            _service.Add(dgChung);

            // 2. Các bản ghi Detail: 1 dòng cho mỗi món trong đơn. Món gửi lên không thuộc đơn bị bỏ qua.
            var chamRieng = GomMonChamRieng(request.ChiTietMon);
            foreach (var maMon in monTrongDon)
            {
                var (soSao, noiDung) = chamRieng.TryGetValue(maMon, out var item)
                    ? TinhDiemMon(item, request.SoSaoChung)
                    : (null, null);

                _service.Add(new ChiTietDanhGia
                {
                    MaChiTietDanhGia = "CT" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    MaDanhGia = dgChung.MaDanhGia,
                    MaMon = maMon,
                    SoSao = soSao,
                    NoiDung = noiDung
                });
            }

            try
            {
                await _service.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbErrorHelper.IsUniqueViolation(ex))
            {
                // Gửi 2 lần cùng lúc: lần sau vướng UNIQUE(maHoaDon)
                return KetQua.BadRequest("Đơn hàng này đã được đánh giá trước đó.");
            }

            return KetQua.Ok(new GuiDanhGiaKetQua
            {
                Message = "Đánh giá đơn hàng thành công",
                MaDanhGia = dgChung.MaDanhGia
            });
        }

        // PUT: api/DanhGia/DonHang - Chỉnh sửa đánh giá của đơn hàng (Master & Detail)
        // Món có trong ChiTietMon → cập nhật theo lựa chọn của khách; món không gửi kèm → không đánh giá  (NULL).
        public async Task<KetQua<CapNhatDanhGiaKetQua>> CapNhatDanhGiaAsync(UpdateOrderReviewRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.MaHoaDon))
            {
                return KetQua.BadRequest("Vui lòng cung cấp mã đơn hàng.");
            }

            if (string.IsNullOrWhiteSpace(request.MaKhachHang))
            {
                return KetQua.BadRequest("Thiếu mã khách hàng.");
            }

            if (request.SoSaoChung < 1 || request.SoSaoChung > 5)
            {
                return KetQua.BadRequest("Số sao đánh giá chung phải từ 1 đến 5.");
            }

            var dg = await _service.Query<DanhGia>()
                .Where(d => d.MaHoaDon == request.MaHoaDon)
                .Include(d => d.ChiTietDanhGia)
                .FirstOrDefaultAsync();

            if (dg == null)
            {
                return KetQua.NotFound("Không tìm thấy đánh giá của đơn hàng này để cập nhật.");
            }

            // Kiểm tra quyền sở hữu. Trả cùng câu như khi không tồn tại để không lộ mã đơn của người khác.
            if (!string.Equals(dg.MaKhachHang, request.MaKhachHang, StringComparison.OrdinalIgnoreCase))
            {
                return KetQua.NotFound("Không tìm thấy đánh giá của đơn hàng này để cập nhật.");
            }

            var loiKhach = await KhachHangValidator.KiemTraHoatDongAsync(_service, request.MaKhachHang);
            if (loiKhach != null) return KetQua.BadRequest(loiKhach);

            // Tính nội dung mới rồi so với nội dung đang lưu: chỉ ghi khi thật sự có thay đổi,
            // để khách bấm Lưu mà không sửa gì không làm đánh giá bị đẩy lại hàng chờ của nhân viên.
            int soSaoMoi = request.SoSaoChung;
            string? noiDungMoi = string.IsNullOrWhiteSpace(request.NoiDungChung) ? null : request.NoiDungChung.Trim();
            bool coThayDoi = dg.SoSao != soSaoMoi || !string.Equals(dg.NoiDung, noiDungMoi, StringComparison.Ordinal);

            // Từng dòng chi tiết: món gửi kèm → theo khách chọn; món không gửi kèm → không đánh giá (NULL)
            var chamRieng = GomMonChamRieng(request.ChiTietMon);
            var giaTriMon = dg.ChiTietDanhGia.ToDictionary(
                ct => ct,
                ct => chamRieng.TryGetValue(ct.MaMon, out var item) ? TinhDiemMon(item, soSaoMoi) : (null, null));
            foreach (var (ct, (soSao, noiDung)) in giaTriMon)
            {
                if (ct.SoSao != soSao || !string.Equals(ct.NoiDung, noiDung, StringComparison.Ordinal))
                    coThayDoi = true;
            }

            // Món trong đơn chưa có dòng chi tiết (đánh giá cũ) → bổ sung. Dòng bổ sung không có nội dung
            // không tính là khách sửa.
            var monTrongDon = await LayMonTrongDonAsync(request.MaHoaDon);
            var daCo = dg.ChiTietDanhGia.Select(ct => ct.MaMon).ToHashSet();
            var monBoSung = monTrongDon.Where(m => !daCo.Contains(m))
                .Select(maMon => (MaMon: maMon, GiaTri: chamRieng.TryGetValue(maMon, out var item)
                    ? TinhDiemMon(item, soSaoMoi)
                    : ((int?)null, (string?)null)))
                .ToList();
            if (monBoSung.Any(m => m.GiaTri.Item1 != null || m.GiaTri.Item2 != null))
                coThayDoi = true;

            if (coThayDoi)
            {
                // Ghi đè nội dung; giữ nguyên ngayDanhGia, trạng thái ẩn/hiện và câu trả lời của nhà hàng.
                // Ghi lại lúc khách sửa và đưa đánh giá về "chưa xử lý" để nhân viên xem lại.
                dg.SoSao = soSaoMoi;
                dg.NoiDung = noiDungMoi;
                foreach (var (ct, (soSao, noiDung)) in giaTriMon)
                {
                    ct.SoSao = soSao;
                    ct.NoiDung = noiDung;
                }
                var bayGio = DateTime.Now;
                dg.NgayCapNhat = dg.NgayDanhGia.HasValue && bayGio < dg.NgayDanhGia.Value ? dg.NgayDanhGia : bayGio;
                dg.DaXuLy = false;
            }
            else if (monBoSung.Count == 0)
            {
                return KetQua.Ok(new CapNhatDanhGiaKetQua { Message = "Không có thay đổi", CoThayDoi = false });
            }

            foreach (var (maMon, (soSao, noiDung)) in monBoSung)
            {
                _service.Add(new ChiTietDanhGia
                {
                    MaChiTietDanhGia = "CT" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    MaDanhGia = dg.MaDanhGia,
                    MaMon = maMon,
                    SoSao = soSao,
                    NoiDung = noiDung
                });
            }

            try
            {
                await _service.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbErrorHelper.IsUniqueViolation(ex))
            {
                // 2 lần cập nhật cùng lúc cùng bổ sung dòng chi tiết cho 1 món
                return KetQua.BadRequest("Đánh giá vừa được cập nhật ở nơi khác, vui lòng tải lại trang.");
            }

            return coThayDoi
                ? KetQua.Ok(new CapNhatDanhGiaKetQua { Message = "Đã cập nhật đánh giá", CoThayDoi = true })
                : KetQua.Ok(new CapNhatDanhGiaKetQua { Message = "Không có thay đổi", CoThayDoi = false });
        }

        /// <summary>Gom các món khách gửi kèm (bỏ mã rỗng; trùng mã thì lấy dòng đầu).</summary>
        private static Dictionary<string, DishReviewItemDto> GomMonChamRieng(List<DishReviewItemDto>? ds)
        {
            return (ds ?? new List<DishReviewItemDto>())
                .Where(m => !string.IsNullOrWhiteSpace(m.MaMon))
                .GroupBy(m => m.MaMon.Trim())
                .ToDictionary(g => g.Key, g => g.First());
        }

        /// <summary>
        /// Quy tắc chấm món: có sao hợp lệ → dùng sao đó; chỉ có nhận xét → lấy sao chung (khách đã có ý kiến về món);
        /// không có gì → không đánh giá  (NULL).
        /// </summary>
        private static (int? SoSao, string? NoiDung) TinhDiemMon(DishReviewItemDto item, int soSaoChung)
        {
            string? noiDung = string.IsNullOrWhiteSpace(item.NoiDung) ? null : item.NoiDung.Trim();
            if (item.SoSao is >= 1 and <= 5) return (item.SoSao, noiDung);
            if (noiDung != null) return (soSaoChung, noiDung);
            return (null, null);
        }

        /// <summary>Danh sách mã món (không trùng) thực sự có trong đơn hàng.</summary>
        private async Task<List<string>> LayMonTrongDonAsync(string maHoaDon)
        {
            return await _service.Query<ChiTietHoaDon>()
                .Where(ct => ct.MaHoaDon == maHoaDon && ct.MaMon != null && ct.SoLuong > 0)
                .Select(ct => ct.MaMon!)
                .Distinct()
                .ToListAsync();
        }
    }
}
