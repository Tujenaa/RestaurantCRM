using RestaurantCRM.API.Tests.Infrastructure;

namespace RestaurantCRM.API.Tests;

/// <summary>KhachHang, AdminKhachHang, AdminNhanVien, AdminVaiTro, AdminAuth.</summary>
[Collection("Api")]
public class TaiKhoanScenarios(ApiFactory api)
{
    [Fact]
    public async Task KhachHang()
    {
        var s = Scenario.Start(api, "KhachHang");
        var c = api.AnDanh();
        var kh = api.Khach("KH001");
        await s.Post(c, "/api/KhachHang/DangKy", new { hoTen = "Nguyễn Test", soDienThoai = "0999999999", email = "test@x.com", matKhau = "abc12345", gioiTinh = "Nam", ngaySinh = "2000-01-02" }, "dang ky");
        await s.Post(c, "/api/KhachHang/DangKy", new { hoTen = "Trùng", soDienThoai = "0904938364", matKhau = "abc12345" }, "dang ky trung sdt");
        await s.Post(c, "/api/KhachHang/DangKy", new { hoTen = "", soDienThoai = "123", matKhau = "1" }, "dang ky sai");
        await s.Post(c, "/api/KhachHang/DangNhap", new { emailOrPhone = "0904938364", matKhau = "123456" }, "dang nhap dung");
        await s.Post(c, "/api/KhachHang/DangNhap", new { emailOrPhone = "0904938364", matKhau = "sai" }, "dang nhap sai mk");
        await s.Post(c, "/api/KhachHang/DangNhap", new { emailOrPhone = "chau.ly@gmail.com", matKhau = "123456" }, "dang nhap bi khoa");
        await s.Post(c, "/api/KhachHang/DangNhap", new { emailOrPhone = "test@x.com", matKhau = "abc12345" }, "dang nhap tk moi");
        await s.Get(kh, "/api/KhachHang/ThongTin/KH001", "thong tin");
        await s.Get(c, "/api/KhachHang/ThongTin/KH001", "thong tin an danh");
        await s.Get(kh, "/api/KhachHang/ThongTin/KHXX", "thong tin khong ton tai");
        await s.Put(kh, "/api/KhachHang/ThongTin/KH001", new { hoTen = "Phạm Ngọc Diệp 2", soDienThoai = "0904938364", email = "diep.pham@gmail.com", gioiTinh = "Nữ", diaChi = "Q1" }, "cap nhat thong tin");
        await s.Put(kh, "/api/KhachHang/ThongTin/KH001", new { hoTen = "x", soDienThoai = "0906407546" }, "cap nhat trung sdt");
        await s.Put(kh, "/api/KhachHang/DiaChi/KH001", new { diaChi = "45 Hai Bà Trưng" }, "cap nhat dia chi");
        await s.Put(kh, "/api/KhachHang/DoiMatKhau/KH001", new { matKhauCu = "sai", matKhauMoi = "moi12345" }, "doi mk sai cu");
        await s.Put(kh, "/api/KhachHang/DoiMatKhau/KH001", new { matKhauCu = "123456", matKhauMoi = "moi12345" }, "doi mk");
        await s.Post(c, "/api/KhachHang/DangNhap", new { emailOrPhone = "0904938364", matKhau = "moi12345" }, "dang nhap mk moi");
        await s.Verify();
    }

    [Fact]
    public async Task AdminKhachHang()
    {
        var s = Scenario.Start(api, "AdminKhachHang");
        var nv = api.NhanVien("NV05");
        await s.Get(nv, "/api/AdminKhachHang", "list");
        await s.Get(nv, "/api/AdminKhachHang?search=linh&trangThai=Active", "search");
        await s.Get(nv, "/api/AdminKhachHang/KH003", "chi tiet");
        await s.Get(nv, "/api/AdminKhachHang/KHXX", "chi tiet khong ton tai");
        await s.Get(nv, "/api/AdminKhachHang/KH001/SoThich", "so thich");
        await s.Post(nv, "/api/AdminKhachHang", new { hoTen = "Khách mới", soDienThoai = "0988888888", email = "moi@x.com", gioiTinh = "Nữ" }, "them");
        await s.Post(nv, "/api/AdminKhachHang", new { hoTen = "", soDienThoai = "0988888889" }, "them thieu ten");
        await s.Post(nv, "/api/AdminKhachHang", new { hoTen = "Trùng", soDienThoai = "0904938364" }, "them trung sdt");
        await s.Put(nv, "/api/AdminKhachHang/KH002", new { hoTen = "Đặng Thị Kim Ngân", soDienThoai = "0906407546", email = "ngan.dang@gmail.com", diaChi = "Q3", trangThai = "Active" }, "sua");
        await s.Put(nv, "/api/AdminKhachHang/KH002", new { trangThai = "Sai" }, "sua trang thai sai");
        await s.Put(nv, "/api/AdminKhachHang/KHXX", new { hoTen = "x" }, "sua khong ton tai");
        await s.Put(nv, "/api/AdminKhachHang/KH002/Status", new { trangThai = "Locked" }, "khoa");
        await s.Put(nv, "/api/AdminKhachHang/KH002/Status", new { trangThai = "Xyz" }, "khoa sai");
        await s.Put(nv, "/api/AdminKhachHang/KH002/DoiMatKhau", new { matKhauMoi = "1" }, "doi mk ngan");
        await s.Put(nv, "/api/AdminKhachHang/KH002/DoiMatKhau", new { matKhauMoi = "matkhau123" }, "doi mk");
        await s.Delete(nv, "/api/AdminKhachHang/KH001", "xoa co don");
        await s.Delete(nv, "/api/AdminKhachHang/KHXX", "xoa khong ton tai");
        await s.Verify();
    }

    [Fact]
    public async Task NhanVien_VaiTro_Auth()
    {
        var s = Scenario.Start(api, "NhanVien_VaiTro_Auth");
        var c = api.AnDanh();
        var nv = api.NhanVien();
        await s.Post(c, "/api/AdminAuth/Login", new { tenDangNhap = "admin", matKhau = "123456" }, "login dung");
        await s.Post(c, "/api/AdminAuth/Login", new { tenDangNhap = "admin", matKhau = "sai" }, "login sai");
        await s.Post(c, "/api/AdminAuth/Login", new { tenDangNhap = "phucvu01", matKhau = "123456" }, "login inactive");
        await s.Get(nv, "/api/AdminNhanVien", "nv list");
        await s.Get(nv, "/api/AdminNhanVien?search=sale&maVaiTro=VT03&trangThai=Active", "nv loc");
        await s.Post(nv, "/api/AdminNhanVien", new { maVaiTro = "VT03", tenDangNhap = "sale99", matKhau = "abc123", hoTen = "Sale 99" }, "nv them");
        await s.Post(nv, "/api/AdminNhanVien", new { maVaiTro = "VT03", tenDangNhap = "admin", matKhau = "abc123", hoTen = "Trùng" }, "nv them trung");
        await s.Post(nv, "/api/AdminNhanVien", new { maVaiTro = "VTXX", tenDangNhap = "x1", matKhau = "abc123", hoTen = "x" }, "nv them vai tro sai");
        await s.Put(nv, "/api/AdminNhanVien/NV16", new { maVaiTro = "VT02", hoTen = "Sale 99 sửa", trangThai = "Inactive" }, "nv sua");
        await s.Put(nv, "/api/AdminNhanVien/NVXX", new { maVaiTro = "VT02", hoTen = "x" }, "nv sua khong ton tai");
        await s.Put(nv, "/api/AdminNhanVien/NV16/doi-mat-khau", new { matKhauMoi = "moi123" }, "nv doi mk");
        await s.Put(nv, "/api/AdminNhanVien/NVXX/doi-mat-khau", new { matKhauMoi = "moi123" }, "nv doi mk khong ton tai");
        await s.Delete(nv, "/api/AdminNhanVien/NV02", "nv xoa co du lieu");
        await s.Delete(nv, "/api/AdminNhanVien/NV16", "nv xoa");
        await s.Delete(nv, "/api/AdminNhanVien/NVXX", "nv xoa khong ton tai");

        await s.Get(nv, "/api/AdminVaiTro/Permissions", "quyen");
        await s.Get(nv, "/api/AdminVaiTro", "vai tro list");
        await s.Post(nv, "/api/AdminVaiTro", new { maVaiTro = "VT08", tenVaiTro = "Sai quyền", permissions = new[] { "KHONG_CO_QUYEN" } }, "vt them quyen sai");
        await s.Post(nv, "/api/AdminVaiTro", new { maVaiTro = "VT09", tenVaiTro = "Thử", moTa = "test", permissions = new[] { "ORDER_VIEW", "ORDER_CREATE" } }, "vt them");
        await s.Post(nv, "/api/AdminVaiTro", new { maVaiTro = "VT01", tenVaiTro = "Trùng" }, "vt them trung");
        await s.Put(nv, "/api/AdminVaiTro/VT09", new { maVaiTro = "VT09", tenVaiTro = "Thử 2", permissions = Array.Empty<string>() }, "vt sua");
        await s.Put(nv, "/api/AdminVaiTro/VTXX", new { maVaiTro = "VTXX", tenVaiTro = "x" }, "vt sua khong ton tai");
        await s.Delete(nv, "/api/AdminVaiTro/VT03", "vt xoa dang dung");
        await s.Delete(nv, "/api/AdminVaiTro/VT09", "vt xoa");
        await s.Delete(nv, "/api/AdminVaiTro/VTXX", "vt xoa khong ton tai");
        await s.Verify();
    }
}
