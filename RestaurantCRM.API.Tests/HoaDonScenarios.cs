using RestaurantCRM.API.Tests.Infrastructure;

namespace RestaurantCRM.API.Tests;

[Collection("Api")]
public class HoaDonScenarios(ApiFactory api)
{
    private static object Item(string ma, int sl, string? vc = null) => new { maMon = ma, soLuong = sl, maVoucherMon = vc };

    [Fact]
    public async Task KiemTraGioHang()
    {
        var s = Scenario.Start(api, "HoaDon_KiemTraGioHang");
        var c = api.AnDanh();
        const string url = "/api/HoaDon/KiemTraGioHang";
        await s.Post(c, url, new { items = Array.Empty<object>() }, "gio rong");
        await s.Post(c, url, new { items = new[] { Item("MA002", 1), Item("MA017", 2) } }, "hop le");
        await s.Post(c, url, new { items = new[] { Item("KHONGCO", 1) } }, "ma sai");
        await s.Post(c, url, new { items = new[] { Item("MA002", 0), Item("MA005", 1000) } }, "so luong 0 va 1000");
        await s.Post(c, url, new { items = new[] { Item("MA001", 1) } }, "mon OutOfStock");
        await s.Post(c, url, new { items = new[] { Item("MA005", 500) } }, "vuot ton 1 mon");
        await s.Post(c, url, new { items = new[] { Item("MA021", 60), Item("MA005", 60), Item("MA013", 60) } }, "dung chung nguyen lieu");
        await s.Verify();
    }

    [Fact]
    public async Task TinhTienGioHang()
    {
        var s = Scenario.Start(api, "HoaDon_TinhTienGioHang");
        var c = api.AnDanh();
        const string url = "/api/HoaDon/TinhTienGioHang";
        await s.Post(c, url, new { items = Array.Empty<object>() }, "gio rong");
        await s.Post(c, url, new { items = new[] { Item("KHONGCO", 1) } }, "khong mon hop le");
        await s.Post(c, url, new { items = new[] { Item("MA002", 2), Item("MA017", 1) } }, "khong voucher");
        await s.Post(c, url, new { maKmvoucher = "THANK15", items = new[] { Item("MA022", 2) } }, "voucher toan don hop le");
        await s.Post(c, url, new { maKmvoucher = "THANK15", items = new[] { Item("MA017", 1) } }, "voucher chua dat toi thieu");
        await s.Post(c, url, new { maKmvoucher = "XUAN5", items = new[] { Item("MA022", 2) } }, "voucher het han");
        await s.Post(c, url, new { maKmvoucher = "KHONGCO", items = new[] { Item("MA022", 1) } }, "voucher khong ton tai");
        await s.Post(c, url, new { maKmvoucher = "COMBO15", items = new[] { Item("MA022", 1) } }, "ma tang 1 o o voucher");
        await s.Post(c, url, new { items = new[] { Item("MA021", 2) } }, "KM theo mon tu dong");
        await s.Post(c, url, new { items = new[] { Item("MA022", 1) } }, "KM theo loai tu dong");
        await s.Post(c, url, new { items = new[] { Item("MA021", 1, "COMBO15") } }, "voucher mon chi dinh");
        await s.Post(c, url, new { items = new[] { Item("MA021", 1, "TOM8") } }, "voucher mon sai");
        await s.Verify();
    }

    [Fact]
    public async Task TinhTienGioHang_HetSuat()
    {
        var s = Scenario.Start(api, "HoaDon_TinhTienGioHang_HetSuat");
        Sql.Exec("UPDATE KM_THEO_SP SET soLuongToiThieu = 1 WHERE maKmsp = 'KMSP05'");
        var c = api.AnDanh();
        await s.Post(c, "/api/HoaDon/TinhTienGioHang", new { items = new[] { Item("MA021", 3) } }, "quy suat con 1 phan");
        await s.Post(c, "/api/HoaDon/TinhTienGioHang", new { items = new[] { Item("MA021", 1, "COMBO15") } }, "voucher mon het suat");
        await s.Verify();
    }

    [Fact]
    public async Task TaoDon()
    {
        var s = Scenario.Start(api, "HoaDon_TaoDon");
        var nv = api.NhanVien("NV02");
        var kh = api.Khach("KH001");
        await s.Post(api.AnDanh(), "/api/HoaDon", new { items = new[] { Item("MA002", 1) } }, "khong token");
        await s.Post(nv, "/api/HoaDon", new { items = Array.Empty<object>() }, "don rong");
        await s.Post(nv, "/api/HoaDon", new { tenKhachHang = "Khách quầy", items = new[] { Item("MA002", 1), Item("MA017", 2) } }, "nhan vien tao don");
        await s.Post(kh, "/api/HoaDon", new { diaChiGiao = "12 Lê Lợi", phuongThucThanhToan = "online", items = new[] { Item("MA022", 1) }, maKmvoucher = "THANK15" }, "khach tao don voucher");
        await s.Post(kh, "/api/HoaDon", new { items = new[] { Item("MA003", 1) } }, "khach COD");
        await s.Post(api.Khach("KH004"), "/api/HoaDon", new { items = new[] { Item("MA003", 1) } }, "khach bi khoa");
        await s.Post(nv, "/api/HoaDon", new { items = new[] { Item("MA005", 500) } }, "thieu nguyen lieu");
        await s.Post(nv, "/api/HoaDon", new { items = new[] { Item("MA001", 1) } }, "mon het hang");
        await s.Post(nv, "/api/HoaDon", new { maKmvoucher = "KHONGCO", items = new[] { Item("MA022", 1) } }, "voucher sai");
        await s.Post(nv, "/api/HoaDon", new { maKmvoucher = "XUAN5", items = new[] { Item("MA022", 1) } }, "voucher het han");
        await s.Post(nv, "/api/HoaDon", new { maKmvoucher = "THANK15", items = new[] { Item("MA017", 1) } }, "voucher chua dat toi thieu");
        await s.Post(nv, "/api/HoaDon", new { tongThanhToanDuKien = 1000.0, items = new[] { Item("MA002", 1) } }, "lech tong du kien");
        await s.Post(nv, "/api/HoaDon", new { tongThanhToanDuKien = 219000.0, items = new[] { Item("MA002", 1) } }, "khop tong du kien");
        await s.Post(nv, "/api/HoaDon", new { items = new[] { Item("MA021", 2, "COMBO15") } }, "voucher mon");
        await s.Verify();
    }

    [Fact]
    public async Task TaoDon_VoucherHetLuot()
    {
        var s = Scenario.Start(api, "HoaDon_TaoDon_VoucherHetLuot");
        Sql.Exec("UPDATE KM_THEO_DON_HANG SET soLuongToiThieu = 1 + (SELECT COUNT(*) FROM HOA_DON WHERE maKMDonHang = 'KMDH05' AND trangThai <> 'Cancelled') WHERE maKMDonHang = 'KMDH05'");
        var nv = api.NhanVien("NV02");
        await s.Post(nv, "/api/HoaDon", new { maKmvoucher = "THANK15", items = new[] { Item("MA022", 1) } }, "lan 1");
        await s.Post(nv, "/api/HoaDon", new { maKmvoucher = "THANK15", items = new[] { Item("MA022", 1) } }, "lan 2 het luot");
        await s.Post(api.AnDanh(), "/api/HoaDon/TinhTienGioHang", new { maKmvoucher = "THANK15", items = new[] { Item("MA022", 1) } }, "preview het luot");
        await s.Verify();
    }

    [Fact]
    public async Task HuyDon_LichSu_ChiTiet()
    {
        var s = Scenario.Start(api, "HoaDon_HuyDon_LichSu_ChiTiet");
        var kh = api.Khach("KH001");
        var tao = await s.Post(kh, "/api/HoaDon", new { items = new[] { Item("MA003", 2) } }, "khach tao don");
        var ma = tao?["maHoaDon"]?.GetValue<string>() ?? "X";
        await s.Get(kh, $"/api/HoaDon/{ma}", "chi tiet don cua minh");
        await s.Get(api.Khach("KH002"), $"/api/HoaDon/{ma}", "khach khac xem chi tiet");
        await s.Get(api.NhanVien(), $"/api/HoaDon/{ma}", "nhan vien xem chi tiet");
        await s.Get(api.NhanVien(), "/api/HoaDon/KHONGCO", "chi tiet khong ton tai");
        await s.Get(kh, "/api/HoaDon/LichSu/KH001", "lich su cua minh");
        await s.Get(kh, "/api/HoaDon/LichSu/KH003", "lich su nguoi khac");
        await s.Get(api.NhanVien(), "/api/HoaDon/LichSu/KH003", "nhan vien xem lich su");
        await s.Put(api.Khach("KH002"), $"/api/HoaDon/{ma}/HuyDon", null, "khach khac huy");
        await s.Put(kh, $"/api/HoaDon/{ma}/HuyDon", null, "khach huy");
        await s.Put(kh, $"/api/HoaDon/{ma}/HuyDon", null, "huy lan 2");
        await s.Put(api.Khach("KH003"), "/api/HoaDon/HD090/HuyDon", null, "huy don da xac nhan");
        await s.Put(api.NhanVien(), $"/api/HoaDon/{ma}/HuyDon", null, "nhan vien goi huy");
        await s.Verify();
    }

    [Fact]
    public async Task AdminHoaDon()
    {
        var s = Scenario.Start(api, "AdminHoaDon_TrangThai");
        var nv = api.NhanVien("NV02");
        var kh = api.Khach("KH001");
        await s.Get(nv, "/api/AdminHoaDon", "danh sach");
        await s.Get(nv, "/api/AdminHoaDon/HD091", "chi tiet");
        await s.Get(nv, "/api/AdminHoaDon/KHONGCO", "chi tiet khong co");
        await s.Get(nv, "/api/AdminHoaDon/HD091/LichSuTrangThai", "lich su trang thai");
        await s.Get(kh, "/api/AdminHoaDon", "khach goi admin");
        const string tt = "/api/AdminHoaDon/{0}/TrangThai";
        await s.Put(nv, string.Format(tt, "HD091"), new { trangThaiMoi = "Confirmed", ghiChu = "xac nhan" }, "Pending->Confirmed");
        await s.Put(nv, string.Format(tt, "HD091"), new { trangThaiMoi = "Pending" }, "di lui");
        await s.Put(nv, string.Format(tt, "HD091"), new { trangThaiMoi = "Preparing" }, "Confirmed->Preparing");
        await s.Put(nv, string.Format(tt, "HD091"), new { trangThaiMoi = "Delivering" }, "->Delivering");
        await s.Put(nv, string.Format(tt, "HD091"), new { trangThaiMoi = "Completed" }, "->Completed");
        await s.Put(nv, string.Format(tt, "HD091"), new { trangThaiMoi = "Cancelled" }, "huy don da hoan tat");
        await s.Put(nv, string.Format(tt, "HD090"), new { trangThaiMoi = "Cancelled", hoanKho = true, ghiChu = "khach doi y" }, "huy co hoan kho");
        await s.Put(nv, string.Format(tt, "HD089"), new { trangThaiMoi = "Cancelled", hoanKho = false }, "huy khong hoan kho");
        await s.Put(nv, string.Format(tt, "HD088"), new { trangThaiMoi = "KhongHopLe" }, "trang thai sai");
        await s.Put(nv, string.Format(tt, "KHONGCO"), new { trangThaiMoi = "Confirmed" }, "don khong ton tai");
        await s.Get(nv, "/api/AdminHoaDon/HD090/LichSuTrangThai", "lich su sau huy");
        await s.Verify();
    }
}
