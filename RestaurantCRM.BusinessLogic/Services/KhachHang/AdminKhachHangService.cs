using RestaurantCRM.Shared;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Nghiệp vụ quản trị khách hàng (AdminKhachHangController).</summary>
    public interface IAdminKhachHangService
    {
        /// <summary>AdminKhachHangController.GetKhachHangs</summary>
        Task<List<KhachHangQuanTriDto>> DanhSachAsync(string? search, string? trangThai);

        /// <summary>AdminKhachHangController.TraCuuSdt</summary>
        Task<KhachHangTraCuuDto> TraCuuTheoSdtAsync(string? sdt);

        /// <summary>AdminKhachHangController.TraCuu</summary>
        Task<List<KhachHangTraCuuItemDto>> TraCuuNhanhAsync(string? search);

        /// <summary>AdminKhachHangController.GetKhachHang</summary>
        Task<KetQua<KhachHangChiTietDto>> ChiTietAsync(string id);

        /// <summary>AdminKhachHangController.GetSoThich</summary>
        Task<KetQua<SoThichKhachHangDto>> SoThichAsync(string id);

        /// <summary>AdminKhachHangController.CreateKhachHang</summary>
        Task<KetQua<KhachHangMoiKetQua>> ThemAsync(AdminCreateKhachHangRequest request);

        /// <summary>AdminKhachHangController.UpdateKhachHang</summary>
        Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, AdminUpdateKhachHangRequest request);

        /// <summary>AdminKhachHangController.UpdateStatus</summary>
        Task<KetQua<TrangThaiKhachHangKetQua>> CapNhatTrangThaiAsync(string id, AdminLockKhachHangRequest request);

        /// <summary>AdminKhachHangController.DeleteKhachHang</summary>
        Task<KetQua<XoaKhachHangKetQua>> XoaAsync(string id);

        /// <summary>AdminKhachHangController.DoiMatKhau</summary>
        Task<KetQua<ThongBaoKetQua>> DoiMatKhauAsync(string id, AdminDoiMatKhauKhachHangRequest request);
    }

    public class AdminKhachHangService : IAdminKhachHangService
    {
        private static readonly string[] TrangThaiHopLe = KhachHangValidator.TrangThaiHopLe;

        // Ngưỡng "Hay gọi" (tab Món hay gọi): gọi ít nhất 2 đơn VÀ chiếm ít nhất 30% số đơn hoàn tất của khách
        private const int SoLanHayGoiToiThieu = 2;
        private const double TyLeHayGoiToiThieu = 30;

        private readonly IKhachHangRepository _khachHang;
        private readonly IKhaoSatRepository _khaoSat;
        private readonly IMaChungTuRepository _maChungTu;
        private readonly IUnitOfWork _uow;

        public AdminKhachHangService(IKhachHangRepository khachHang, IKhaoSatRepository khaoSat, IMaChungTuRepository maChungTu, IUnitOfWork uow)
        {
            _khachHang = khachHang;
            _khaoSat = khaoSat;
            _maChungTu = maChungTu;
            _uow = uow;
        }

        // GET: api/AdminKhachHang?search=&trangThai=
        // Danh sách khách hàng; tìm theo mã, tên, số điện thoại, email; lọc theo trạng thái (Active / Locked).
        public async Task<List<KhachHangQuanTriDto>> DanhSachAsync(string? search, string? trangThai)
        {
            var khachHangs = await _khachHang.DanhSachQuanTriAsync(search, trangThai, TrangThaiHoaDon.TinhDoanhThu);

            return khachHangs;
        }

        // GET: api/AdminKhachHang/TraCuuSdt?sdt= - Tra khách theo SĐT (form tạo đơn tự điền tên).
        public async Task<KhachHangTraCuuDto> TraCuuTheoSdtAsync(string? sdt)
        {
            sdt = sdt?.Trim();
            if (string.IsNullOrEmpty(sdt)) return new KhachHangTraCuuDto { TimThay = false };

            var kh = await _khachHang.LayTheoSoDienThoaiAsync(sdt);
            if (kh == null) return new KhachHangTraCuuDto { TimThay = false };

            return new KhachHangTraCuuDto
            {
                TimThay = true,
                MaKhachHang = kh.MaKhachHang,
                HoTen = kh.HoTen
            };
        }

        // GET: api/AdminKhachHang/TraCuu?search= - Tra cứu danh sách nhẹ khách Active cho popup nút "..." ở POS.
        public Task<List<KhachHangTraCuuItemDto>> TraCuuNhanhAsync(string? search)
        {
            return _khachHang.TraCuuNhanhAsync(search, TrangThaiHoaDon.TinhDoanhThu);
        }

        // GET: api/AdminKhachHang/{id} - Chi tiết khách hàng kèm lịch sử tương tác và sở thích món.
        public async Task<KetQua<KhachHangChiTietDto>> ChiTietAsync(string id)
        {
            var khachHang = await _khachHang.LayChiTietQuanTriAsync(id, TrangThaiHoaDon.TinhDoanhThu);

            if (khachHang == null)
            {
                return KetQua.NotFound("Không tìm thấy khách hàng.");
            }

            // "Món hay gọi": suy ra từ các đơn đã hoàn tất (không trộn với sở thích khách tự khai).
            // Gom theo mã món, tên và loại lấy từ MON_AN để món đổi tên không bị tách đôi.
            var chiTietDaMua = await _khachHang.LayMonDaMuaAsync(id, TrangThaiHoaDon.TinhDoanhThu);

            // Mẫu số: tổng số đơn hoàn tất của khách
            int soDonHoanTat = await _khachHang.DemDonTheoTrangThaiAsync(id, TrangThaiHoaDon.TinhDoanhThu);

            // Các món khách đã ♥ trong hồ sơ sở thích
            var monYeuThich = (await _khachHang.LayMaMonYeuThichAsync(id)).ToHashSet();

            var monUaThich = chiTietDaMua
                .GroupBy(ct => ct.MaMon)
                .Select(g =>
                {
                    // Số lần gọi = số đơn có món; gọi nhiều phần trong 1 đơn vẫn tính 1 lần
                    int soLanGoi = g.Select(ct => ct.MaHoaDon).Distinct().Count();
                    double tyLe = soDonHoanTat > 0 ? Math.Round(soLanGoi * 100.0 / soDonHoanTat, 1) : 0;
                    bool hayGoi = soLanGoi >= SoLanHayGoiToiThieu && tyLe >= TyLeHayGoiToiThieu;
                    return new MonUaThichKhachDto
                    {
                        MaMon = g.Key,
                        TenMon = g.Select(ct => ct.TenMon).FirstOrDefault(ten => !string.IsNullOrWhiteSpace(ten)) ?? g.Key,
                        TenLoaiMon = g.Select(ct => ct.TenLoaiMon).FirstOrDefault(t => !string.IsNullOrWhiteSpace(t)),
                        SoLanGoi = soLanGoi,
                        TyLeDon = tyLe,
                        SoLuongDaMua = g.Sum(ct => ct.SoLuong),   // tổng số phần, chỉ để tham khảo
                        LanGanNhat = g.Max(ct => ct.Ngay),
                        MucDo = hayGoi ? "Hay gọi" : "Đã thử",
                        YeuThich = monYeuThich.Contains(g.Key)
                    };
                })
                .OrderByDescending(m => m.MucDo == "Hay gọi")
                .ThenByDescending(m => m.SoLanGoi)
                .ThenByDescending(m => m.LanGanNhat)
                .ThenBy(m => m.TenMon)
                .ToList();

            return KetQua.Ok(new KhachHangChiTietDto
            {
                MaKhachHang = khachHang.MaKhachHang,
                HoTen = khachHang.HoTen,
                SoDienThoai = khachHang.SoDienThoai,
                Email = khachHang.Email,
                NgaySinh = khachHang.NgaySinh,
                GioiTinh = khachHang.GioiTinh,
                DiaChi = khachHang.DiaChi,
                TrangThai = khachHang.TrangThai,
                SoDonHang = khachHang.SoDonHang,
                TongChiTieu = khachHang.TongChiTieu,
                SoDanhGia = khachHang.SoDanhGia,
                SoKhaoSatDaTraLoi = khachHang.SoKhaoSatDaTraLoi,
                LichSuHoaDon = khachHang.LichSuHoaDon,
                LichSuDanhGia = khachHang.LichSuDanhGia,
                LichSuKhaoSat = khachHang.LichSuKhaoSat,
                SoDonHoanTat = soDonHoanTat,
                MonUaThich = monUaThich
            });
        }

        // GET: api/AdminKhachHang/{id}/SoThich - Sở thích khách tự khai báo, nhóm theo câu hỏi (câu dị ứng đứng đầu).
        public async Task<KetQua<SoThichKhachHangDto>> SoThichAsync(string id)
        {
            if (!await _khachHang.TonTaiAsync(id))
                return KetQua.NotFound("Không tìm thấy khách hàng.");

            var phieu = await _khachHang.LayPhieuSoThichAsync(id);

            if (phieu == null)
                return KetQua.Ok(new SoThichKhachHangDto { DaKhaiBao = false, NgayCapNhat = (DateTime?)null, CauHoi = new List<SoThichCauHoiKhachDto>() });

            var cauHoi = phieu.CauTraLoi
                .Where(c => c.MaCauHoiNavigation != null)
                .GroupBy(c => c.MaCauHoiNavigation!)
                .Select(g => new SoThichCauHoiKhachDto
                {
                    MaCauHoi = g.Key.MaCauHoi,
                    CauHoi = g.Key.NoiDungCauHoi,
                    Loai = AdminKhaoSatService.ChuanHoaLoai(g.Key.LoaiCauHoi) ?? g.Key.LoaiCauHoi,
                    LaDiUng = SoThichService.LaCauDiUng(g.Key.NoiDungCauHoi),
                    DapAn = AdminKhaoSatService.SapXep(g.Where(c => c.MaTuyChonNavigation != null), c => c.MaTuyChon!)
                        .Select(c => new SoThichDapAnKhachDto
                        {
                            MaTuyChon = c.MaTuyChon,
                            NoiDung = c.MaTuyChonNavigation!.NoiDungTuyChon,
                            MaMon = c.MaTuyChonNavigation.MaMon,
                            NgungBan = c.MaTuyChonNavigation.MaMonNavigation != null
                                       && SoThichService.NgungBan(c.MaTuyChonNavigation.MaMonNavigation.TrangThai)
                        }).ToList(),
                    NoiDung = g.Where(c => c.MaTuyChon == null).Select(c => c.NoiDungTuDien).FirstOrDefault()
                })
                .OrderByDescending(x => x.LaDiUng)
                .ThenBy(x => x.MaCauHoi.Length).ThenBy(x => x.MaCauHoi, StringComparer.Ordinal)
                .ToList();

            return KetQua.Ok(new SoThichKhachHangDto { DaKhaiBao = true, NgayCapNhat = phieu.NgayTraLoi, CauHoi = cauHoi });
        }

        // POST: api/AdminKhachHang - Thêm khách hàng mới.
        public async Task<KetQua<KhachHangMoiKetQua>> ThemAsync(AdminCreateKhachHangRequest request)
        {
            var loi = KiemTraDuLieu(request.HoTen, request.SoDienThoai, request.Email, request.NgaySinh, request.GioiTinh, request.TrangThai, batBuocHoTen: true);
            if (loi != null) return KetQua.BadRequest(loi);

            var email = ChuanHoa(request.Email);
            var sdt = ChuanHoa(request.SoDienThoai);

            if (email != null && await _khachHang.TrungEmailAsync(email))
            {
                return KetQua.BadRequest("Email đã được sử dụng.");
            }
            if (sdt != null && await _khachHang.TrungSdtAsync(sdt))
            {
                return KetQua.BadRequest("Số điện thoại đã được sử dụng.");
            }

            var khachHang = new KhachHang
            {
                HoTen = request.HoTen.Trim(),
                SoDienThoai = sdt,
                Email = email,
                NgaySinh = request.NgaySinh,
                GioiTinh = ChuanHoa(request.GioiTinh),
                DiaChi = ChuanHoa(request.DiaChi),
                MatKhau = PasswordVerifier.Hash("123456"), // Mật khẩu mặc định, khách tự đổi sau khi đăng nhập
                TrangThai = ChuanHoa(request.TrangThai) ?? "Active"
            };

            var loiLuu = await KhachHangMoiHelper.LuuKhachHangMoiAsync(_khachHang, _maChungTu, _uow, khachHang);
            if (loiLuu != null) return KetQua.BadRequest(loiLuu);

            return KetQua.Ok(new KhachHangMoiKetQua { Message = "Thêm khách hàng thành công.", MaKhachHang = khachHang.MaKhachHang });
        }

        // PUT: api/AdminKhachHang/{id} - Cập nhật thông tin khách hàng.
        public async Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, AdminUpdateKhachHangRequest request)
        {
            var khachHang = await _khachHang.TimAsync(id);
            if (khachHang == null)
            {
                return KetQua.NotFound("Không tìm thấy khách hàng.");
            }

            var loi = KiemTraDuLieu(request.HoTen, request.SoDienThoai, request.Email, request.NgaySinh, request.GioiTinh, request.TrangThai, batBuocHoTen: false);
            if (loi != null) return KetQua.BadRequest(loi);

            var email = ChuanHoa(request.Email);
            var sdt = ChuanHoa(request.SoDienThoai);

            if (email != null &&
                await _khachHang.TrungEmailKhacAsync(email, id))
            {
                return KetQua.BadRequest("Email đã được sử dụng bởi khách hàng khác.");
            }
            if (sdt != null &&
                await _khachHang.TrungSdtKhacAsync(sdt, id))
            {
                return KetQua.BadRequest("Số điện thoại đã được sử dụng bởi khách hàng khác.");
            }

            if (!string.IsNullOrWhiteSpace(request.HoTen))
                khachHang.HoTen = request.HoTen.Trim();
            khachHang.SoDienThoai = sdt;
            khachHang.Email = email;
            khachHang.NgaySinh = request.NgaySinh;
            khachHang.GioiTinh = ChuanHoa(request.GioiTinh);
            khachHang.DiaChi = ChuanHoa(request.DiaChi);
            if (!string.IsNullOrWhiteSpace(request.TrangThai))
                khachHang.TrangThai = request.TrangThai.Trim();

            await _uow.LuuAsync();

            return KetQua.Ok(new ThongBaoKetQua { Message = "Cập nhật thông tin khách hàng thành công." });
        }

        // PUT: api/AdminKhachHang/{id}/Status - Khóa / mở khóa tài khoản khách hàng.
        public async Task<KetQua<TrangThaiKhachHangKetQua>> CapNhatTrangThaiAsync(string id, AdminLockKhachHangRequest request)
        {
            var khachHang = await _khachHang.TimAsync(id);
            if (khachHang == null)
            {
                return KetQua.NotFound("Không tìm thấy khách hàng.");
            }

            if (request == null || !TrangThaiHopLe.Contains(request.TrangThai))
            {
                return KetQua.BadRequest("Trạng thái không hợp lệ. Chỉ chấp nhận 'Active' hoặc 'Locked'.");
            }

            khachHang.TrangThai = request.TrangThai;
            await _uow.LuuAsync();

            return KetQua.Ok(new TrangThaiKhachHangKetQua
            {
                Message = request.TrangThai == "Locked" ? "Đã khóa tài khoản khách hàng." : "Đã mở khóa tài khoản khách hàng.",
                TrangThai = request.TrangThai
            });
        }

        // DELETE: api/AdminKhachHang/{id} - Khóa tài khoản nếu có dữ liệu liên quan, xóa vĩnh viễn nếu chưa có.
        public async Task<KetQua<XoaKhachHangKetQua>> XoaAsync(string id)
        {
            var khachHang = await _khachHang.LayKemDuLieuLienQuanAsync(id);

            if (khachHang == null)
            {
                return KetQua.NotFound("Không tìm thấy khách hàng.");
            }

            // Phiếu hồ sơ sở thích không tính là dữ liệu liên quan (R12)
            var maBoSoThich = await SoThichService.LayMaBoSoThichAsync(_khaoSat);
            bool hasRelatedData = khachHang.HoaDon.Any() || khachHang.DanhGia.Any()
                || khachHang.PhieuTraLoi.Any(p => p.MaKhaoSat != maBoSoThich)
                || khachHang.DoiTuongKhaoSat.Any();

            if (hasRelatedData)
            {
                khachHang.TrangThai = "Locked";
                await _uow.LuuAsync();
                return KetQua.Ok(new XoaKhachHangKetQua
                {
                    Message = "Khách hàng đã có dữ liệu giao dịch liên quan (hóa đơn, khảo sát hoặc đánh giá). Hệ thống đã tự động chuyển sang trạng thái tạm khóa tài khoản để bảo toàn dữ liệu lịch sử.",
                    IsLocked = true
                });
            }

            // Khách chỉ có sở thích: xóa câu trả lời và phiếu sở thích trước, rồi xóa khách (cùng 1 lần lưu)
            await SoThichService.XoaPhieuSoThichAsync(_khaoSat, id);
            _khachHang.Xoa(khachHang);
            await _uow.LuuAsync();

            return KetQua.Ok(new XoaKhachHangKetQua
            {
                Message = "Đã xóa vĩnh viễn khách hàng khỏi hệ thống thành công.",
                IsLocked = false
            });
        }

        // PUT: api/AdminKhachHang/{id}/DoiMatKhau - Đổi/đặt lại mật khẩu cho khách hàng từ quản trị
        public async Task<KetQua<ThongBaoKetQua>> DoiMatKhauAsync(string id, AdminDoiMatKhauKhachHangRequest request)
        {
            var khachHang = await _khachHang.TimAsync(id);
            if (khachHang == null)
            {
                return KetQua.NotFound("Không tìm thấy khách hàng.");
            }

            if (string.IsNullOrWhiteSpace(request?.MatKhauMoi) || request.MatKhauMoi.Length < 6)
            {
                return KetQua.BadRequest("Mật khẩu mới phải có tối thiểu 6 ký tự.");
            }

            khachHang.MatKhau = PasswordVerifier.Hash(request.MatKhauMoi);
            await _uow.LuuAsync();

            return KetQua.Ok(new ThongBaoKetQua { Message = "Đổi mật khẩu cho khách hàng thành công." });
        }

        // ── Hàm hỗ trợ ───────────────────────────────────────────────────────

        private static string? ChuanHoa(string? s) => KhachHangValidator.ChuanHoa(s);

        private static string? KiemTraDuLieu(string? hoTen, string? soDienThoai, string? email, DateOnly? ngaySinh,
            string? gioiTinh, string? trangThai, bool batBuocHoTen)
            => KhachHangValidator.KiemTraDuLieu(hoTen, soDienThoai, email, ngaySinh, gioiTinh, trangThai, batBuocHoTen);
    }
}
