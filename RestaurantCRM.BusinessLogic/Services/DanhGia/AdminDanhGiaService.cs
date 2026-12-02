using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>
    /// Quản lý phản hồi / góp ý của khách hàng (AdminDanhGiaController).
    /// CSDL đã bỏ bảng PHAN_HOI: phản hồi của khách chính là DANH_GIA, nhân viên trả lời lưu ở TRA_LOI_DANH_GIA.
    /// Trạng thái xử lý: "Chưa xử lý" / "Đã xử lý" theo cột DANH_GIA.daXuLy.
    /// Gửi trả lời tự chuyển sang Đã xử lý; admin có thể đổi trạng thái bất cứ lúc nào (kể cả chưa trả lời).
    /// Ẩn / hiện trên website là thông tin riêng (DANH_GIA.trangThai). Mỗi phản hồi chỉ trả lời 1 lần.
    /// </summary>
    public interface IAdminDanhGiaService
    {
        /// <summary>AdminDanhGiaController.GetPhanTichMon</summary>
        Task<List<PhanTichMonDto>> PhanTichMonAsync();

        /// <summary>AdminDanhGiaController.GetAllDanhGia</summary>
        Task<KetQua<List<DanhGiaQuanTriDto>>> DanhSachAsync(string? search, string? trangThai, int? soSao);

        /// <summary>AdminDanhGiaController.CreateReply</summary>
        Task<KetQua<TraLoiDanhGiaKetQua>> TraLoiAsync(string id, ReplyRequest request);

        /// <summary>AdminDanhGiaController.UpdateReply</summary>
        Task<KetQua<TraLoiDanhGiaKetQua>> SuaTraLoiAsync(string id, string maTraLoi, ReplyRequest request);

        /// <summary>AdminDanhGiaController.CapNhatXuLy. <paramref name="daXuLy"/> = request?.DaXuLy (null khi thiếu body).</summary>
        Task<KetQua<XuLyDanhGiaKetQua>> CapNhatXuLyAsync(string id, bool? daXuLy);

        /// <summary>AdminDanhGiaController.DeleteReply</summary>
        Task<KetQua<ThongBaoKetQua>> XoaTraLoiAsync(string id, string maTraLoi);

        /// <summary>AdminDanhGiaController.UpdateTrangThai</summary>
        Task<KetQua<HienThiDanhGiaKetQua>> CapNhatHienThiAsync(string id, PhanHoiTrangThaiRequest request);
    }

    public class AdminDanhGiaService : IAdminDanhGiaService
    {
        private readonly IRestaurantService _service;

        public AdminDanhGiaService(IRestaurantService service)
        {
            _service = service;
        }

        // GET: api/AdminDanhGia/PhanTichMon - Tổng hợp đánh giá theo món ăn.
        // Tính trên mọi CHI_TIET_DANH_GIA, kể cả đánh giá đã ẩn (ẩn chỉ để không hiện trên website).
        // Điểm món chỉ lấy các lượt khách chấm riêng (SoSao != NULL); sao chung của đơn chỉ để tham khảo (DiemTheoDon).
        // NhanXet: các lượt chấm riêng (có sao) hoặc có nhận xét của món, kèm mã đánh giá, sao món và sao đơn.
        public async Task<List<PhanTichMonDto>> PhanTichMonAsync()
        {
            const int NguongDuDuLieu = 3;

            var ctDanhGias = await _service.Query<ChiTietDanhGia>()
                .Select(ct => new
                {
                    ct.MaDanhGia,
                    ct.MaMon,
                    TenMon = ct.MaMonNavigation != null ? ct.MaMonNavigation.TenMon : ct.MaMon,
                    ct.SoSao,
                    SoSaoDon = ct.MaDanhGiaNavigation.SoSao,
                    ct.NoiDung,
                    NgayDanhGia = ct.MaDanhGiaNavigation.NgayDanhGia,
                    HienThi = ct.MaDanhGiaNavigation.TrangThai
                })
                .ToListAsync();

            var ketQua = ctDanhGias
                .GroupBy(d => d.MaMon)
                .Select(g =>
                {
                    var diem = g.Where(d => d.SoSao is >= 1 and <= 5).Select(d => d.SoSao!.Value).ToList();
                    var diemDon = g.Where(d => d.SoSaoDon is >= 1 and <= 5).Select(d => d.SoSaoDon!.Value).ToList();
                    return new PhanTichMonDto
                    {
                        MaMon = g.Key,
                        TenMon = g.Select(d => d.TenMon).FirstOrDefault(t => !string.IsNullOrWhiteSpace(t)) ?? g.Key,
                        SoLuotTrongDon = g.Count(),
                        SoLuotChamRieng = diem.Count,
                        SoLuotDanhGia = diem.Count, // giữ tên cũ cho App, = SoLuotChamRieng
                        DiemTrungBinh = diem.Count == 0 ? (double?)null : Math.Round(diem.Average(), 2),
                        SoSao1 = diem.Count(s => s == 1),
                        SoSao2 = diem.Count(s => s == 2),
                        SoSao3 = diem.Count(s => s == 3),
                        SoSao4 = diem.Count(s => s == 4),
                        SoSao5 = diem.Count(s => s == 5),
                        DiemTheoDon = diemDon.Count == 0 ? (double?)null : Math.Round(diemDon.Average(), 2),
                        DuDuLieu = diem.Count >= NguongDuDuLieu,
                        NhanXet = g.Where(d => d.SoSao != null || !string.IsNullOrWhiteSpace(d.NoiDung))
                            .OrderByDescending(d => d.NgayDanhGia)
                            .Select(d => new NhanXetMonDto
                            {
                                MaDanhGia = d.MaDanhGia,
                                SoSao = d.SoSao,
                                SoSaoDon = d.SoSaoDon,
                                ChamRieng = d.SoSao != null,
                                NoiDung = d.NoiDung,
                                NgayDanhGia = d.NgayDanhGia,
                                HienThi = d.HienThi
                            })
                            .ToList()
                    };
                })
                // Món đủ dữ liệu trước, điểm thấp lên đầu; món chưa đủ dữ liệu xếp sau
                .OrderByDescending(mon => mon.DuDuLieu)
                .ThenBy(mon => mon.DuDuLieu ? mon.DiemTrungBinh : null)
                .ThenBy(mon => mon.TenMon)
                .ToList();

            return ketQua;
        }

        // GET: api/AdminDanhGia?search=&trangThai=&soSao=
        //   trangThai: (bỏ trống) = chỉ phản hồi Hiển thị (giữ như cũ cho Dashboard)
        //              TatCa | ChuaXuLy | DaXuLy | DaAn  (ChuaTraLoi / DaTraLoi giữ để tương thích)
        //   search: tìm theo mã, tên khách hàng, tên món, nội dung
        public async Task<KetQua<List<DanhGiaQuanTriDto>>> DanhSachAsync(string? search, string? trangThai, int? soSao)
        {
            var query = _service.Query<DanhGia>().AsQueryable();

            // Chỉ lấy các phản hồi có nội dung ý kiến đóng góp hoặc đánh giá cấp đơn hàng (MaMon == null)
            // Bỏ qua các dòng món ăn chỉ chấm sao không có nội dung chữ để danh sách Admin không bị rác/trùng lặp
            query = query.Where(d => !string.IsNullOrEmpty(d.NoiDung) || d.MaMon == null);

            switch ((trangThai ?? "").Trim())
            {
                case "TatCa": break;
                case "ChuaTraLoi": query = query.Where(d => d.TrangThai && !d.TraLoiDanhGia.Any()); break;
                case "DaTraLoi": query = query.Where(d => d.TrangThai && d.TraLoiDanhGia.Any()); break;
                case "ChuaXuLy": query = query.Where(d => !d.DaXuLy); break;
                case "DaXuLy": query = query.Where(d => d.DaXuLy); break;
                case "DaAn": query = query.Where(d => !d.TrangThai); break;
                case "": query = query.Where(d => d.TrangThai); break;
                default: return KetQua.BadRequest("Trạng thái lọc không hợp lệ. Chấp nhận: TatCa, ChuaXuLy, DaXuLy, DaAn.");
            }

            if (soSao.HasValue)
            {
                if (soSao < 1 || soSao > 5) return KetQua.BadRequest("Số sao phải từ 1 đến 5.");
                query = query.Where(d => d.SoSao == soSao);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(d =>
                    d.MaDanhGia.Contains(s) ||
                    (d.NoiDung != null && d.NoiDung.Contains(s)) ||
                    (d.MaKhachHangNavigation != null && d.MaKhachHangNavigation.HoTen != null && d.MaKhachHangNavigation.HoTen.Contains(s)) ||
                    (d.MaMonNavigation != null && d.MaMonNavigation.TenMon != null && d.MaMonNavigation.TenMon.Contains(s)));
            }

            var danhGias = await query
                .OrderByDescending(d => d.NgayDanhGia)
                .Select(d => new DanhGiaQuanTriDto
                {
                    MaDanhGia = d.MaDanhGia,
                    MaKhachHang = d.MaKhachHang,
                    MaHoaDon = d.MaHoaDon,
                    MaMon = d.MaMon,
                    TenMon = d.MaMonNavigation != null ? d.MaMonNavigation.TenMon : null,
                    SoSao = d.SoSao,
                    NoiDung = d.NoiDung,
                    NgayDanhGia = d.NgayDanhGia,
                    NgayCapNhat = d.NgayCapNhat,
                    HienThi = d.TrangThai,
                    TenKhachHang = d.MaKhachHangNavigation != null ? d.MaKhachHangNavigation.HoTen : "Khách ẩn danh",
                    TongSoTraLoi = d.TraLoiDanhGia.Count,
                    DaXuLy = d.DaXuLy,
                    TrangThaiXuLy = d.DaXuLy ? "Đã xử lý" : "Chưa xử lý",
                    ChiTietMon = d.ChiTietDanhGia.OrderBy(ct => ct.SoSao == null).ThenBy(ct => ct.SoSao).Select(ct => new ChiTietMonDanhGiaDto
                    {
                        MaMon = ct.MaMon,
                        TenMon = ct.MaMonNavigation != null ? ct.MaMonNavigation.TenMon : ct.MaMon,
                        SoSao = ct.SoSao,
                        NoiDung = ct.NoiDung
                    }).ToList(),
                    HoiThoai = d.TraLoiDanhGia.OrderBy(t => t.NgayGui).Select(t => new HoiThoaiQuanTriDto
                    {
                        MaTraLoi = t.MaTraLoi,
                        NoiDung = t.NoiDung,
                        NgayGui = t.NgayGui,
                        MaNhanVien = t.MaNhanVien,
                        NguoiTraLoi = t.MaNhanVienNavigation.HoTen
                    }).ToList()
                })
                .ToListAsync();

            return KetQua.Ok(danhGias);
        }

        // POST: api/AdminDanhGia/{id}/Reply - Nhân viên trả lời phản hồi
        public async Task<KetQua<TraLoiDanhGiaKetQua>> TraLoiAsync(string id, ReplyRequest request)
        {
            var danhGia = await _service.FindAsync<DanhGia>(id);
            if (danhGia == null)
            {
                return KetQua.NotFound("Không tìm thấy phản hồi.");
            }

            var loi = KiemTraNoiDungTraLoi(request?.NoiDung);
            if (loi != null) return KetQua.BadRequest(loi);
            if (await _service.Query<TraLoiDanhGia>().AnyAsync(t => t.MaDanhGia == id))
                return KetQua.BadRequest("Phản hồi này đã được trả lời. Mỗi phản hồi chỉ trả lời 1 lần.");
            loi = await KiemTraNhanVienTraLoiAsync(request!.NguoiGuiId);
            if (loi != null) return KetQua.BadRequest(loi);

            var traLoi = new TraLoiDanhGia
            {
                MaTraLoi = "TL" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
                MaDanhGia = id,
                MaNhanVien = request.NguoiGuiId,
                NoiDung = request.NoiDung.Trim(),
                NgayGui = DateTime.Now
            };

            _service.Add(traLoi);
            danhGia.DaXuLy = true;
            try
            {
                await _service.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbErrorHelper.IsUniqueViolation(ex))
            {
                // 2 nhân viên trả lời cùng lúc: lần sau vướng UNIQUE(maDanhGia)
                return KetQua.BadRequest("Phản hồi này đã được trả lời. Mỗi phản hồi chỉ trả lời 1 lần.");
            }

            return KetQua.Ok(new TraLoiDanhGiaKetQua { Message = "Gửi trả lời thành công.", MaTraLoi = traLoi.MaTraLoi });
        }

        // PUT: api/AdminDanhGia/{id}/Reply/{maTraLoi} - Sửa câu trả lời (dùng khi khách đã sửa đánh giá sau phản hồi).
        // ngayGui = lúc sửa, người trả lời = người sửa; đánh giá chuyển sang "Đã xử lý". Không đổi ngayCapNhat của đánh giá.
        public async Task<KetQua<TraLoiDanhGiaKetQua>> SuaTraLoiAsync(string id, string maTraLoi, ReplyRequest request)
        {
            var traLoi = await _service.Query<TraLoiDanhGia>()
                .FirstOrDefaultAsync(t => t.MaTraLoi == maTraLoi && t.MaDanhGia == id);
            if (traLoi == null) return KetQua.NotFound("Không tìm thấy câu trả lời của phản hồi này.");

            var loi = KiemTraNoiDungTraLoi(request?.NoiDung)
                      ?? await KiemTraNhanVienTraLoiAsync(request!.NguoiGuiId);
            if (loi != null) return KetQua.BadRequest(loi);

            var danhGia = await _service.FindAsync<DanhGia>(id);
            if (danhGia == null) return KetQua.NotFound("Không tìm thấy phản hồi.");

            traLoi.NoiDung = request.NoiDung!.Trim();
            traLoi.NgayGui = DateTime.Now;
            traLoi.MaNhanVien = request.NguoiGuiId;
            danhGia.DaXuLy = true;
            await _service.SaveChangesAsync();

            return KetQua.Ok(new TraLoiDanhGiaKetQua { Message = "Đã cập nhật câu trả lời.", MaTraLoi = maTraLoi });
        }

        private const int DoDaiTraLoiToiDa = 1000;
        private static readonly string[] VaiTroDuocTraLoi = { "VT01", "VT05" };

        /// <summary>Nội dung trả lời bắt buộc, tối đa 1000 ký tự. Trả về lỗi hoặc null.</summary>
        private static string? KiemTraNoiDungTraLoi(string? noiDung)
        {
            if (string.IsNullOrWhiteSpace(noiDung)) return "Nội dung trả lời không được để trống.";
            if (noiDung.Trim().Length > DoDaiTraLoiToiDa) return $"Nội dung trả lời tối đa {DoDaiTraLoiToiDa} ký tự.";
            return null;
        }

        /// <summary>Người trả lời phải là nhân viên đang hoạt động, vai trò Admin (VT01) hoặc CRM (VT05).</summary>
        private async Task<string?> KiemTraNhanVienTraLoiAsync(string? maNhanVien)
        {
            if (string.IsNullOrWhiteSpace(maNhanVien))
                return "Không xác định được nhân viên trả lời. Vui lòng đăng nhập lại.";

            var nv = await _service.Query<NhanVien>()
                .Where(n => n.MaNhanVien == maNhanVien)
                .Select(n => new { n.TrangThai, n.MaVaiTro })
                .FirstOrDefaultAsync();
            if (nv == null) return "Không xác định được nhân viên trả lời. Vui lòng đăng nhập lại.";
            if (!string.Equals(nv.TrangThai, "Active", StringComparison.OrdinalIgnoreCase))
                return "Tài khoản nhân viên không còn hoạt động, không thể trả lời đánh giá.";
            if (nv.MaVaiTro == null || !VaiTroDuocTraLoi.Contains(nv.MaVaiTro))
                return "Chỉ nhân viên quản trị hoặc CRM mới được trả lời đánh giá.";
            return null;
        }

        // PUT: api/AdminDanhGia/{id}/XuLy - Admin đổi trạng thái xử lý (Chưa xử lý <-> Đã xử lý), không cần trả lời
        public async Task<KetQua<XuLyDanhGiaKetQua>> CapNhatXuLyAsync(string id, bool? daXuLy)
        {
            var danhGia = await _service.FindAsync<DanhGia>(id);
            if (danhGia == null) return KetQua.NotFound("Không tìm thấy phản hồi.");
            if (daXuLy == null) return KetQua.BadRequest("Thiếu dữ liệu trạng thái.");

            danhGia.DaXuLy = daXuLy.Value;
            await _service.SaveChangesAsync();
            return KetQua.Ok(new XuLyDanhGiaKetQua { Message = daXuLy.Value ? "Đã chuyển phản hồi sang Đã xử lý." : "Đã chuyển phản hồi về Chưa xử lý.", DaXuLy = daXuLy.Value });
        }

        // DELETE: api/AdminDanhGia/{id}/Reply/{maTraLoi} - Xóa một câu trả lời gửi nhầm
        public async Task<KetQua<ThongBaoKetQua>> XoaTraLoiAsync(string id, string maTraLoi)
        {
            var traLoi = await _service.Query<TraLoiDanhGia>()
                .FirstOrDefaultAsync(t => t.MaTraLoi == maTraLoi && t.MaDanhGia == id);
            if (traLoi == null) return KetQua.NotFound("Không tìm thấy câu trả lời.");

            _service.Remove(traLoi);

            // Không còn câu trả lời → phản hồi quay lại "Chưa xử lý" để nhân viên xử lý lại
            var danhGia = await _service.FindAsync<DanhGia>(id);
            if (danhGia != null) danhGia.DaXuLy = false;

            await _service.SaveChangesAsync();
            return KetQua.Ok(new ThongBaoKetQua { Message = "Đã xóa câu trả lời." });
        }

        // PUT: api/AdminDanhGia/{id}/TrangThai - Ẩn / hiện phản hồi trên website
        public async Task<KetQua<HienThiDanhGiaKetQua>> CapNhatHienThiAsync(string id, PhanHoiTrangThaiRequest request)
        {
            var danhGia = await _service.FindAsync<DanhGia>(id);
            if (danhGia == null) return KetQua.NotFound("Không tìm thấy phản hồi.");
            if (request == null) return KetQua.BadRequest("Thiếu dữ liệu trạng thái.");

            danhGia.TrangThai = request.HienThi;
            await _service.SaveChangesAsync();

            return KetQua.Ok(new HienThiDanhGiaKetQua { Message = request.HienThi ? "Đã hiển thị lại phản hồi." : "Đã ẩn phản hồi.", HienThi = request.HienThi });
        }
    }
}
