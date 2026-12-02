using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Nghiệp vụ tài khoản khách hàng phía Web (KhachHangController).</summary>
    public interface IKhachHangService
    {
        /// <summary>KhachHangController.DangKy</summary>
        Task<KetQua<KhachHangMoiKetQua>> DangKyAsync(RegisterRequest request);

        /// <summary>KhachHangController.DangNhap. <paramref name="taoToken"/>: controller tạo JWT (phụ thuộc HTTP/JWT ở lớp API).</summary>
        Task<KetQua<DangNhapKhachHangKetQua>> DangNhapAsync(LoginRequest request, Func<KhachHang, string> taoToken);

        /// <summary>KhachHangController.ThongTin</summary>
        Task<KetQua<ThongTinKhachHangDto>> ThongTinAsync(string id);

        /// <summary>KhachHangController.CapNhatThongTin</summary>
        Task<KetQua<string>> CapNhatThongTinAsync(string id, UpdateProfileRequest request);

        /// <summary>KhachHangController.CapNhatDiaChi</summary>
        Task<KetQua<string>> CapNhatDiaChiAsync(string id, UpdateAddressRequest request);

        /// <summary>KhachHangController.DoiMatKhau</summary>
        Task<KetQua<string>> DoiMatKhauAsync(string id, ChangePasswordRequest request);
    }

    public class KhachHangService : IKhachHangService
    {
        private readonly IKhachHangRepository _khachHang;
        private readonly IMaChungTuRepository _maChungTu;
        private readonly IUnitOfWork _uow;

        public KhachHangService(IKhachHangRepository khachHang, IMaChungTuRepository maChungTu, IUnitOfWork uow)
        {
            _khachHang = khachHang;
            _maChungTu = maChungTu;
            _uow = uow;
        }

        // POST: api/KhachHang/DangKy - Đăng ký tài khoản khách hàng mới
        public async Task<KetQua<KhachHangMoiKetQua>> DangKyAsync(RegisterRequest request)
        {
            var email = KhachHangValidator.ChuanHoa(request.Email);
            var sdt = KhachHangValidator.ChuanHoa(request.SoDienThoai);
            var gioiTinh = KhachHangValidator.ChuanHoa(request.GioiTinh);

            var loi = KhachHangValidator.KiemTraDuLieu(request.HoTen, sdt, email, request.NgaySinh, gioiTinh, null, batBuocHoTen: true)
                      ?? KhachHangValidator.KiemTraLienHe(sdt, email)
                      ?? KhachHangValidator.KiemTraMatKhau(request.MatKhau);
            if (loi != null) return KetQua.BadRequest(loi);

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
                GioiTinh = gioiTinh,
                MatKhau = PasswordVerifier.Hash(request.MatKhau),
                TrangThai = "Active"
            };

            var loiLuu = await KhachHangMoiHelper.LuuKhachHangMoiAsync(_khachHang, _maChungTu, _uow, khachHang);
            if (loiLuu != null) return KetQua.BadRequest(loiLuu);

            return KetQua.Ok(new KhachHangMoiKetQua { Message = "Đăng ký thành công", MaKhachHang = khachHang.MaKhachHang });
        }

        // POST: api/KhachHang/DangNhap - Xác thực đăng nhập khách hàng
        public async Task<KetQua<DangNhapKhachHangKetQua>> DangNhapAsync(LoginRequest request, Func<KhachHang, string> taoToken)
        {
            var khachHang = await _khachHang.LayTheoLienHeAsync(request);

            if (khachHang == null)
            {
                return KetQua.NotFound("Tài khoản không tồn tại.");
            }

            if (!PasswordVerifier.Verify(request.MatKhau, khachHang.MatKhau))
            {
                return KetQua.Unauthorized("Email/Số điện thoại hoặc mật khẩu không đúng.");
            }

            if (khachHang.TrangThai != "Active")
            {
                return KetQua.BadRequest("Tài khoản đã bị khóa.");
            }

            // Tự động nâng cấp mật khẩu MD5 cũ sang BCrypt ngay khi khách hàng đăng nhập thành công
            if (PasswordVerifier.NeedsRehash(khachHang.MatKhau))
            {
                khachHang.MatKhau = PasswordVerifier.Hash(request.MatKhau);
                await _uow.LuuAsync();
            }

            var jwtToken = taoToken(khachHang);

            return KetQua.Ok(new DangNhapKhachHangKetQua
            {
                Message = "Đăng nhập thành công",
                Token = jwtToken,
                KhachHang = new KhachHangDangNhapDto
                {
                    MaKhachHang = khachHang.MaKhachHang,
                    HoTen = khachHang.HoTen,
                    Email = khachHang.Email,
                    SoDienThoai = khachHang.SoDienThoai,
                    DiaChi = khachHang.DiaChi
                }
            });
        }

        // GET: api/KhachHang/ThongTin/{id} - Lấy thông tin chi tiết của khách hàng
        // Lưu ý: Sau khi có JWT, ta sẽ lấy ID từ token thay vì truyền qua URL
        public async Task<KetQua<ThongTinKhachHangDto>> ThongTinAsync(string id)
        {
            var khachHang = await _khachHang.LayKhongTheoDoiAsync(id);

            if (khachHang == null)
            {
                return KetQua.NotFound("Không tìm thấy thông tin khách hàng.");
            }

            return KetQua.Ok(new ThongTinKhachHangDto
            {
                MaKhachHang = khachHang.MaKhachHang,
                HoTen = khachHang.HoTen,
                Email = khachHang.Email,
                SoDienThoai = khachHang.SoDienThoai,
                NgaySinh = khachHang.NgaySinh,
                GioiTinh = khachHang.GioiTinh,
                DiaChi = khachHang.DiaChi
            });
        }

        // PUT: api/KhachHang/ThongTin/{id} - Cập nhật thông tin cá nhân khách hàng
        // Ghi đè toàn bộ hồ sơ theo dữ liệu gửi lên: HoTen bắt buộc; SoDienThoai, Email, NgaySinh, GioiTinh, DiaChi
        // để trống là xóa giá trị (form Web đã điền sẵn giá trị cũ). Phải còn ít nhất email hoặc số điện thoại.
        public async Task<KetQua<string>> CapNhatThongTinAsync(string id, UpdateProfileRequest request)
        {
            var loiTrangThai = await KhachHangValidator.KiemTraHoatDongAsync(_khachHang, id);
            if (loiTrangThai != null) return KetQua.BadRequest(loiTrangThai);

            var khachHang = await _khachHang.TimAsync(id);
            if (khachHang == null)
            {
                return KetQua.NotFound("Không tìm thấy thông tin khách hàng.");
            }

            var hoTen = KhachHangValidator.ChuanHoa(request.HoTen);
            var soDienThoai = KhachHangValidator.ChuanHoa(request.SoDienThoai);
            var email = KhachHangValidator.ChuanHoa(request.Email);
            var ngaySinh = request.NgaySinh;
            var gioiTinh = KhachHangValidator.ChuanHoa(request.GioiTinh);
            var diaChi = KhachHangValidator.ChuanHoa(request.DiaChi);

            var loi = KhachHangValidator.KiemTraDuLieu(hoTen, soDienThoai, email, ngaySinh,
                          gioiTinh, null, batBuocHoTen: true)
                      ?? KhachHangValidator.KiemTraLienHe(soDienThoai, email);
            if (loi != null) return KetQua.BadRequest(loi);
            if (diaChi?.Length > 255) return KetQua.BadRequest("Địa chỉ tối đa 255 ký tự.");

            if (email != null && await _khachHang.TrungEmailKhacAsync(email, id))
            {
                return KetQua.BadRequest("Email đã được sử dụng bởi người khác.");
            }
            if (soDienThoai != null && await _khachHang.TrungSoDienThoaiKhacAsync(soDienThoai, id))
            {
                return KetQua.BadRequest("Số điện thoại đã được sử dụng bởi người khác.");
            }

            khachHang.HoTen = hoTen;
            khachHang.SoDienThoai = soDienThoai;
            khachHang.Email = email;
            khachHang.NgaySinh = ngaySinh;
            khachHang.GioiTinh = gioiTinh;
            khachHang.DiaChi = diaChi;

            await _uow.LuuAsync();

            return KetQua.Ok("Cập nhật thông tin thành công.");
        }

        // PUT: api/KhachHang/DiaChi/{id} - Chỉ cập nhật địa chỉ giao hàng
        public async Task<KetQua<string>> CapNhatDiaChiAsync(string id, UpdateAddressRequest request)
        {
            var diaChi = request.DiaChi?.Trim();
            if (string.IsNullOrEmpty(diaChi)) return KetQua.BadRequest("Vui lòng nhập địa chỉ.");
            if (diaChi.Length > 255) return KetQua.BadRequest("Địa chỉ tối đa 255 ký tự.");

            var loiTrangThai = await KhachHangValidator.KiemTraHoatDongAsync(_khachHang, id);
            if (loiTrangThai != null) return KetQua.BadRequest(loiTrangThai);

            var khachHang = await _khachHang.TimAsync(id);
            if (khachHang == null)
            {
                return KetQua.NotFound("Không tìm thấy thông tin khách hàng.");
            }

            khachHang.DiaChi = diaChi;
            await _uow.LuuAsync();

            return KetQua.Ok("Cập nhật địa chỉ thành công.");
        }

        // PUT: api/KhachHang/DoiMatKhau/{id} - Đổi mật khẩu
        public async Task<KetQua<string>> DoiMatKhauAsync(string id, ChangePasswordRequest request)
        {
            var loiTrangThai = await KhachHangValidator.KiemTraHoatDongAsync(_khachHang, id);
            if (loiTrangThai != null) return KetQua.BadRequest(loiTrangThai);

            var loiMatKhau = KhachHangValidator.KiemTraMatKhau(request.MatKhauMoi);
            if (loiMatKhau != null) return KetQua.BadRequest("Mật khẩu mới phải có tối thiểu 6 ký tự.");

            var khachHang = await _khachHang.TimAsync(id);
            if (khachHang == null)
            {
                return KetQua.NotFound("Không tìm thấy thông tin khách hàng.");
            }

            if (!PasswordVerifier.Verify(request.MatKhauCu, khachHang.MatKhau))
            {
                return KetQua.BadRequest("Mật khẩu cũ không chính xác.");
            }

            khachHang.MatKhau = PasswordVerifier.Hash(request.MatKhauMoi);
            await _uow.LuuAsync();

            return KetQua.Ok("Đổi mật khẩu thành công.");
        }
    }
}
