using RestaurantCRM.API.Tests.Infrastructure;

namespace RestaurantCRM.API.Tests;

/// <summary>LoaiMon, MonAn, NhaCungCap, NguyenLieu, Kho, PhieuNhap.</summary>
[Collection("Api")]
public class DanhMucScenarios(ApiFactory api)
{
    [Fact]
    public async Task LoaiMon()
    {
        var s = Scenario.Start(api, "LoaiMon");
        var nv = api.NhanVien();
        await s.Get(api.AnDanh(), "/api/LoaiMon", "public list");
        await s.Get(nv, "/api/AdminLoaiMon", "admin list");
        await s.Get(api.AnDanh(), "/api/AdminLoaiMon", "admin list an danh");
        await s.Post(nv, "/api/AdminLoaiMon", new { tenLoaiMon = "Tráng miệng" }, "them tu sinh ma");
        await s.Post(nv, "/api/AdminLoaiMon", new { maLoaiMon = " lm001 ", tenLoaiMon = "Trùng" }, "them trung ma");
        await s.Post(nv, "/api/AdminLoaiMon", new { maLoaiMon = "lm099", tenLoaiMon = "Đồ nướng" }, "them co ma");
        await s.Put(nv, "/api/AdminLoaiMon/LM099", new { maLoaiMon = "LM098", tenLoaiMon = "x" }, "sua ma khong khop");
        await s.Put(nv, "/api/AdminLoaiMon/LM099", new { maLoaiMon = "LM099", tenLoaiMon = "Đồ nướng than" }, "sua");
        await s.Put(nv, "/api/AdminLoaiMon/LM097", new { maLoaiMon = "LM097", tenLoaiMon = "x" }, "sua khong ton tai");
        await s.Delete(nv, "/api/AdminLoaiMon/LM001", "xoa con mon");
        await s.Delete(nv, "/api/AdminLoaiMon/LM099", "xoa");
        await s.Delete(nv, "/api/AdminLoaiMon/LM099", "xoa lan 2");
        await s.Verify();
    }

    [Fact]
    public async Task MonAn()
    {
        var s = Scenario.Start(api, "MonAn");
        var c = api.AnDanh();
        var nv = api.NhanVien();
        await s.Get(c, "/api/MonAn", "list");
        await s.Get(c, "/api/MonAn?search=lau&sort=asc", "search asc");
        await s.Get(c, "/api/MonAn?maLoai=LM002&sort=desc", "loai desc");
        await s.Get(c, "/api/MonAn/TheoLoai/LM005", "theo loai");
        await s.Get(c, "/api/MonAn/MA021", "chi tiet");
        await s.Get(c, "/api/MonAn/KHONGCO", "khong ton tai");
        await s.Get(nv, "/api/AdminMonAn", "admin list");
        await s.Get(nv, "/api/AdminMonAn/MA021", "admin chi tiet");
        await s.Get(nv, "/api/AdminMonAn/KHONGCO", "admin khong ton tai");
        var dl = new[] { new { maNguyenLieu = "NL01", soLuongCan = 0.2m }, new { maNguyenLieu = "NL03", soLuongCan = 0.1m } };
        var tao = await s.Post(nv, "/api/AdminMonAn", new { tenMon = "Lẩu thử nghiệm", maLoaiMon = "LM001", donGia = 199000.0, moTa = "test", dinhLuong = dl }, "them mon");
        await s.Post(nv, "/api/AdminMonAn", new { tenMon = "", maLoaiMon = "LM001", donGia = 1.0, dinhLuong = dl }, "them thieu ten");
        await s.Post(nv, "/api/AdminMonAn", new { tenMon = "Món X", maLoaiMon = "LM001", donGia = -5.0, dinhLuong = dl }, "them gia am");
        await s.Post(nv, "/api/AdminMonAn", new { tenMon = "Món Y", maLoaiMon = "LMXX", donGia = 10000.0, dinhLuong = dl }, "them loai sai");
        await s.Post(nv, "/api/AdminMonAn", new { tenMon = "Món Z", maLoaiMon = "LM001", donGia = 10000.0, dinhLuong = new[] { new { maNguyenLieu = "NLXX", soLuongCan = 1m } } }, "them nl sai");
        var ma = tao?["maMon"]?.GetValue<string>() ?? tao?["MaMon"]?.GetValue<string>() ?? "MA025";
        await s.Put(nv, $"/api/AdminMonAn/{ma}", new { tenMon = "Lẩu thử nghiệm 2", maLoaiMon = "LM001", donGia = 209000.0, trangThai = "OutOfStock", dinhLuong = dl }, "sua mon");
        await s.Put(nv, "/api/AdminMonAn/KHONGCO", new { tenMon = "x", maLoaiMon = "LM001", donGia = 1.0, dinhLuong = dl }, "sua khong ton tai");
        await s.Get(nv, $"/api/AdminMonAn/{ma}", "chi tiet sau sua");
        await s.Delete(nv, $"/api/AdminMonAn/{ma}", "xoa mon moi");
        await s.Delete(nv, "/api/AdminMonAn/MA002", "xoa mon da ban");
        await s.Delete(nv, "/api/AdminMonAn/KHONGCO", "xoa khong ton tai");
        await s.Verify();
    }

    [Fact]
    public async Task NhaCungCap_NguyenLieu()
    {
        var s = Scenario.Start(api, "NhaCungCap_NguyenLieu");
        var nv = api.NhanVien();
        await s.Get(nv, "/api/AdminNhaCungCap", "ncc list");
        await s.Get(nv, "/api/AdminNhaCungCap?trangThai=Active", "ncc active");
        await s.Post(nv, "/api/AdminNhaCungCap", new { tenNhaCungCap = "NCC Test", soDienThoai = "0900000000", diaChi = "HCM" }, "ncc them");
        await s.Put(nv, "/api/AdminNhaCungCap/NCC006", new { maNhaCungCap = "NCC006", tenNhaCungCap = "NCC Test 2", soDienThoai = "0900000001" }, "ncc sua");
        await s.Put(nv, "/api/AdminNhaCungCap/NCC006", new { maNhaCungCap = "NCC001", tenNhaCungCap = "x" }, "ncc sua khong khop");
        await s.Put(nv, "/api/AdminNhaCungCap/NCC999", new { maNhaCungCap = "NCC999", tenNhaCungCap = "x" }, "ncc sua khong ton tai");
        await s.Put(nv, "/api/AdminNhaCungCap/NCC006/toggle-status", null, "ncc toggle");
        await s.Put(nv, "/api/AdminNhaCungCap/NCC999/toggle-status", null, "ncc toggle khong ton tai");
        await s.Delete(nv, "/api/AdminNhaCungCap/NCC01", "ncc xoa da co phieu");
        await s.Delete(nv, "/api/AdminNhaCungCap/NCC006", "ncc xoa");
        await s.Delete(nv, "/api/AdminNhaCungCap/NCC999", "ncc xoa khong ton tai");

        await s.Get(nv, "/api/AdminNguyenLieu", "nl list");
        await s.Get(nv, "/api/AdminNguyenLieu?trangThai=Inactive", "nl inactive");
        await s.Get(nv, "/api/AdminNguyenLieu/NL01", "nl chi tiet");
        await s.Get(nv, "/api/AdminNguyenLieu/NLXX", "nl khong ton tai");
        await s.Post(nv, "/api/AdminNguyenLieu", new { tenNguyenLieu = "Sả cây", donViTinh = "kg", giaNhapGanNhat = 20000.0, tonToiThieu = 1m }, "nl them");
        await s.Post(nv, "/api/AdminNguyenLieu", new { tenNguyenLieu = "", donViTinh = "kg" }, "nl them thieu ten");
        await s.Post(nv, "/api/AdminNguyenLieu", new { maNguyenLieu = "NL01", tenNguyenLieu = "Trùng", donViTinh = "kg" }, "nl them trung ma");
        await s.Post(nv, "/api/AdminNguyenLieu", new { tenNguyenLieu = "Ớt", donViTinh = "kg", soLuongTon = 5m }, "nl them co ton");
        await s.Put(nv, "/api/AdminNguyenLieu/NL01", new { tenNguyenLieu = "Ba chỉ bò Mỹ", donViTinh = "kg", tonToiThieu = 3m, trangThai = "Active" }, "nl sua");
        await s.Put(nv, "/api/AdminNguyenLieu/NL01", new { tenNguyenLieu = "x", donViTinh = "kg", soLuongTon = 999m }, "nl sua ton");
        await s.Put(nv, "/api/AdminNguyenLieu/NL01", new { tenNguyenLieu = "x", donViTinh = "kg", trangThai = "Sai" }, "nl sua trang thai sai");
        await s.Put(nv, "/api/AdminNguyenLieu/NLXX", new { tenNguyenLieu = "x", donViTinh = "kg" }, "nl sua khong ton tai");
        await s.Delete(nv, "/api/AdminNguyenLieu/NL01", "nl xoa dang dung");
        await s.Delete(nv, "/api/AdminNguyenLieu/NLXX", "nl xoa khong ton tai");
        await s.Verify();
    }

    [Fact]
    public async Task Kho_PhieuNhap()
    {
        var s = Scenario.Start(api, "Kho_PhieuNhap");
        var nv = api.NhanVien("NV07");
        await s.Get(nv, "/api/AdminKho", "ton kho");
        await s.Get(nv, "/api/AdminKho/DoiSoat", "doi soat");
        await s.Get(nv, "/api/AdminKho/TheKho/NL01", "the kho");
        await s.Get(nv, "/api/AdminKho/TheKho/NL01?tuNgay=2026-06-01&denNgay=2026-09-30", "the kho loc ngay");
        await s.Get(nv, "/api/AdminKho/TheKho/NLXX", "the kho khong ton tai");
        await s.Get(nv, "/api/AdminPhieuNhap", "phieu nhap list");
        await s.Get(nv, "/api/AdminPhieuNhap/KHONGCO", "phieu nhap khong ton tai");
        await s.Post(nv, "/api/AdminPhieuNhap", new
        {
            maNhaCungCap = "NCC01", maNhanVien = "NV07", ghiChu = "Nhập test",
            chiTiet = new object[] { new { maNguyenLieu = "NL01", soLuong = 10m, donGiaNhap = 250000.0 }, new { maMon = "NL02", soLuong = 6m, donGiaNhap = 300000.0 } }
        }, "nhap kho");
        await s.Post(nv, "/api/AdminPhieuNhap", new { maNhaCungCap = "NCC01", maNhanVien = "NV07", chiTiet = new[] { new { maNguyenLieu = "NL02", soLuong = 5.5m, donGiaNhap = 1.0 } } }, "nhap so le");
        await s.Post(nv, "/api/AdminPhieuNhap", new { maNhaCungCap = "NCC01", chiTiet = Array.Empty<object>() }, "nhap rong");
        await s.Post(nv, "/api/AdminPhieuNhap", new { maNhaCungCap = "NCC01", chiTiet = new[] { new { maNguyenLieu = "NL01", soLuong = 1m, donGiaNhap = 1.0 } } }, "nhap thieu nhan vien");
        await s.Post(nv, "/api/AdminPhieuNhap", new { maNhaCungCap = "NCC999", maNhanVien = "NV07", chiTiet = new[] { new { maNguyenLieu = "NL01", soLuong = 1m, donGiaNhap = 1.0 } } }, "nhap ncc sai");
        await s.Post(nv, "/api/AdminPhieuNhap", new { maNhaCungCap = "NCC01", maNhanVien = "NV07", chiTiet = new[] { new { maNguyenLieu = "NLXX", soLuong = 1m, donGiaNhap = 1.0 } } }, "nhap nl sai");
        await s.Post(nv, "/api/AdminPhieuNhap", new { maNhaCungCap = "NCC01", maNhanVien = "NV07", chiTiet = new[] { new { maNguyenLieu = "NL01", soLuong = -1m, donGiaNhap = 1.0 } } }, "nhap so luong am");
        await s.Get(nv, "/api/AdminPhieuNhap", "phieu nhap list sau nhap");
        await s.Post(nv, "/api/AdminKho/KiemKe", new
        {
            maNhanVien = "NV07", ghiChu = "Kiểm kê cuối ngày",
            chiTiet = new object[] { new { maNguyenLieu = "NL01", tonThucTe = 40m, lyDo = "hao hụt" }, new { maNguyenLieu = "NL03", tonThucTe = 60m } }
        }, "kiem ke");
        await s.Post(nv, "/api/AdminKho/KiemKe", new { chiTiet = Array.Empty<object>() }, "kiem ke rong");
        await s.Post(nv, "/api/AdminKho/KiemKe", new { chiTiet = new[] { new { maNguyenLieu = "NL01", tonThucTe = 1m } } }, "kiem ke thieu nhan vien");
        await s.Post(nv, "/api/AdminKho/KiemKe", new { maNhanVien = "NV07", chiTiet = new[] { new { maNguyenLieu = "NLXX", tonThucTe = 1m } } }, "kiem ke nl sai");
        await s.Post(nv, "/api/AdminKho/KiemKe", new { maNhanVien = "NV07", chiTiet = new[] { new { maNguyenLieu = "NL01", tonThucTe = -1m } } }, "kiem ke am");
        await s.Post(nv, "/api/AdminKho/KiemKe", new { maNhanVien = "NV07", chiTiet = new[] { new { maNguyenLieu = "NL03", tonThucTe = 60m } } }, "kiem ke khong chenh lech");
        await s.Get(nv, "/api/AdminKho/TheKho/NL01", "the kho sau");
        await s.Get(nv, "/api/AdminKho/DoiSoat", "doi soat sau");
        await s.Verify();
    }
}
