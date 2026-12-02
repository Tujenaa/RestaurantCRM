using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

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
        private readonly IDanhGiaRepository _danhGia;
        private readonly IUnitOfWork _uow;

        public AdminDanhGiaService(IDanhGiaRepository danhGia, IUnitOfWork uow)
        {
            _danhGia = danhGia;
            _uow = uow;
        }

        // GET: api/AdminDanhGia/PhanTichMon - Tổng hợp đánh giá theo món ăn.
        // Tính trên mọi CHI_TIET_DANH_GIA, kể cả đánh giá đã ẩn (ẩn chỉ để không hiện trên website).
        // Điểm món chỉ lấy các lượt khách chấm riêng (SoSao != NULL); sao chung của đơn chỉ để tham khảo (DiemTheoDon).
        // NhanXet: các lượt chấm riêng (có sao) hoặc có nhận xét của món, kèm mã đánh giá, sao món và sao đơn.
        public async Task<List<PhanTichMonDto>> PhanTichMonAsync()
        {
            const int NguongDuDuLieu = 3;

            var ctDanhGias = await _danhGia.LayChiTietPhanTichAsync();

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
            switch ((trangThai ?? "").Trim())
            {
                case "TatCa": case "ChuaTraLoi": case "DaTraLoi": case "ChuaXuLy": case "DaXuLy": case "DaAn": case "": break;
                default: return KetQua.BadRequest("Trạng thái lọc không hợp lệ. Chấp nhận: TatCa, ChuaXuLy, DaXuLy, DaAn.");
            }

            if (soSao.HasValue)
            {
                if (soSao < 1 || soSao > 5) return KetQua.BadRequest("Số sao phải từ 1 đến 5.");
            }

            var danhGias = await _danhGia.DanhSachQuanTriAsync(search, trangThai, soSao);

            return KetQua.Ok(danhGias);
        }

        // POST: api/AdminDanhGia/{id}/Reply - Nhân viên trả lời phản hồi
        public async Task<KetQua<TraLoiDanhGiaKetQua>> TraLoiAsync(string id, ReplyRequest request)
        {
            var danhGia = await _danhGia.TimAsync(id);
            if (danhGia == null)
            {
                return KetQua.NotFound("Không tìm thấy phản hồi.");
            }

            var loi = KiemTraNoiDungTraLoi(request?.NoiDung);
            if (loi != null) return KetQua.BadRequest(loi);
            if (await _danhGia.DaCoTraLoiAsync(id))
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

            _danhGia.ThemTraLoi(traLoi);
            danhGia.DaXuLy = true;
            try
            {
                await _uow.LuuAsync();
            }
            catch (TrungKhoaException)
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
            var traLoi = await _danhGia.LayTraLoiAsync(maTraLoi, id);
            if (traLoi == null) return KetQua.NotFound("Không tìm thấy câu trả lời của phản hồi này.");

            var loi = KiemTraNoiDungTraLoi(request?.NoiDung)
                      ?? await KiemTraNhanVienTraLoiAsync(request!.NguoiGuiId);
            if (loi != null) return KetQua.BadRequest(loi);

            var danhGia = await _danhGia.TimAsync(id);
            if (danhGia == null) return KetQua.NotFound("Không tìm thấy phản hồi.");

            traLoi.NoiDung = request.NoiDung!.Trim();
            traLoi.NgayGui = DateTime.Now;
            traLoi.MaNhanVien = request.NguoiGuiId;
            danhGia.DaXuLy = true;
            await _uow.LuuAsync();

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

            var nv = await _danhGia.LayNhanVienTraLoiAsync(maNhanVien);
            if (!nv.TonTai) return "Không xác định được nhân viên trả lời. Vui lòng đăng nhập lại.";
            if (!string.Equals(nv.TrangThai, "Active", StringComparison.OrdinalIgnoreCase))
                return "Tài khoản nhân viên không còn hoạt động, không thể trả lời đánh giá.";
            if (nv.MaVaiTro == null || !VaiTroDuocTraLoi.Contains(nv.MaVaiTro))
                return "Chỉ nhân viên quản trị hoặc CRM mới được trả lời đánh giá.";
            return null;
        }

        // PUT: api/AdminDanhGia/{id}/XuLy - Admin đổi trạng thái xử lý (Chưa xử lý <-> Đã xử lý), không cần trả lời
        public async Task<KetQua<XuLyDanhGiaKetQua>> CapNhatXuLyAsync(string id, bool? daXuLy)
        {
            var danhGia = await _danhGia.TimAsync(id);
            if (danhGia == null) return KetQua.NotFound("Không tìm thấy phản hồi.");
            if (daXuLy == null) return KetQua.BadRequest("Thiếu dữ liệu trạng thái.");

            danhGia.DaXuLy = daXuLy.Value;
            await _uow.LuuAsync();
            return KetQua.Ok(new XuLyDanhGiaKetQua { Message = daXuLy.Value ? "Đã chuyển phản hồi sang Đã xử lý." : "Đã chuyển phản hồi về Chưa xử lý.", DaXuLy = daXuLy.Value });
        }

        // DELETE: api/AdminDanhGia/{id}/Reply/{maTraLoi} - Xóa một câu trả lời gửi nhầm
        public async Task<KetQua<ThongBaoKetQua>> XoaTraLoiAsync(string id, string maTraLoi)
        {
            var traLoi = await _danhGia.LayTraLoiAsync(maTraLoi, id);
            if (traLoi == null) return KetQua.NotFound("Không tìm thấy câu trả lời.");

            _danhGia.XoaTraLoi(traLoi);

            // Không còn câu trả lời → phản hồi quay lại "Chưa xử lý" để nhân viên xử lý lại
            var danhGia = await _danhGia.TimAsync(id);
            if (danhGia != null) danhGia.DaXuLy = false;

            await _uow.LuuAsync();
            return KetQua.Ok(new ThongBaoKetQua { Message = "Đã xóa câu trả lời." });
        }

        // PUT: api/AdminDanhGia/{id}/TrangThai - Ẩn / hiện phản hồi trên website
        public async Task<KetQua<HienThiDanhGiaKetQua>> CapNhatHienThiAsync(string id, PhanHoiTrangThaiRequest request)
        {
            var danhGia = await _danhGia.TimAsync(id);
            if (danhGia == null) return KetQua.NotFound("Không tìm thấy phản hồi.");
            if (request == null) return KetQua.BadRequest("Thiếu dữ liệu trạng thái.");

            danhGia.TrangThai = request.HienThi;
            await _uow.LuuAsync();

            return KetQua.Ok(new HienThiDanhGiaKetQua { Message = request.HienThi ? "Đã hiển thị lại phản hồi." : "Đã ẩn phản hồi.", HienThi = request.HienThi });
        }
    }
}
