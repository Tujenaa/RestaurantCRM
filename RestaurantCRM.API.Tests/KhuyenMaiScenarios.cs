using RestaurantCRM.API.Tests.Infrastructure;

namespace RestaurantCRM.API.Tests;

[Collection("Api")]
public class KhuyenMaiScenarios(ApiFactory api)
{
    [Fact]
    public async Task KhuyenMai_Public()
    {
        var s = Scenario.Start(api, "KhuyenMai_Public");
        var c = api.AnDanh();
        await s.Get(c, "/api/KhuyenMai/Vouchers", "vouchers");
        await s.Get(c, "/api/KhuyenMai/KiemTraVoucher?code=THANK15&subtotal=700000", "kiem tra hop le");
        await s.Get(c, "/api/KhuyenMai/KiemTraVoucher?code=THANK15&subtotal=100000", "chua dat toi thieu");
        await s.Get(c, "/api/KhuyenMai/KiemTraVoucher?code=XUAN5&subtotal=700000", "het han");
        await s.Get(c, "/api/KhuyenMai/KiemTraVoucher?code=COMBO15&subtotal=700000", "ma tang 1");
        await s.Get(c, "/api/KhuyenMai/KiemTraVoucher?code=KHONGCO&subtotal=700000", "khong ton tai");
        await s.Verify();
    }

    [Fact]
    public async Task AdminKhuyenMai()
    {
        var s = Scenario.Start(api, "AdminKhuyenMai");
        var nv = api.NhanVien("NV14");
        await s.Get(nv, "/api/AdminKhuyenMai/ChuongTrinh", "ct list");
        await s.Get(nv, "/api/AdminKhuyenMai/Voucher", "voucher list");
        await s.Get(nv, "/api/AdminKhuyenMai/AvailableDishes", "mon");
        await s.Get(nv, "/api/AdminKhuyenMai/LoaiMon", "loai mon");
        var ct = await s.Post(nv, "/api/AdminKhuyenMai/ChuongTrinh", new { tenChuongTrinh = "Tết 2027", ngayBatDau = "2026-12-01", ngayKetThuc = "2027-02-28" }, "ct them");
        await s.Post(nv, "/api/AdminKhuyenMai/ChuongTrinh", new { tenChuongTrinh = "", ngayBatDau = "2026-12-01" }, "ct them thieu ten");
        await s.Post(nv, "/api/AdminKhuyenMai/ChuongTrinh", new { tenChuongTrinh = "Ngược", ngayBatDau = "2027-01-01", ngayKetThuc = "2026-01-01" }, "ct them ngay nguoc");
        var maCt = FindString(ct?["data"], "maChuongTrinh") ?? "CTKM05";
        await s.Put(nv, $"/api/AdminKhuyenMai/ChuongTrinh/{maCt}", new { tenChuongTrinh = "Tết 2027 sửa", ngayBatDau = "2026-12-01", ngayKetThuc = "2027-03-01" }, "ct sua");
        await s.Put(nv, "/api/AdminKhuyenMai/ChuongTrinh/KHONGCO", new { tenChuongTrinh = "x" }, "ct sua khong ton tai");

        await s.Post(nv, "/api/AdminKhuyenMai/Voucher", new { maChuongTrinh = maCt, maVoucher = "TET50K", loaiGiam = "VND", giaTriGiam = 50000.0, giaTriDonToiThieu = 300000.0, phamViApDung = "TOAN_DON", soLuongToiThieu = 50 }, "voucher toan don");
        await s.Post(nv, "/api/AdminKhuyenMai/Voucher", new { maChuongTrinh = maCt, maVoucher = "TETLAU", loaiGiam = "%", giaTriGiam = 10.0, giamToiDa = 30000.0, phamViApDung = "THEO_LOAI", maLoaiMon = "LM001", soLuongToiThieu = 20 }, "voucher theo loai thieu gia toi thieu");
        await s.Post(nv, "/api/AdminKhuyenMai/Voucher", new { maChuongTrinh = maCt, maVoucher = "TETLAU", loaiGiam = "%", giaTriGiam = 10.0, giamToiDa = 30000.0, giaTriDonToiThieu = 100000.0, phamViApDung = "THEO_LOAI", maLoaiMon = "LM001", soLuongToiThieu = 20 }, "voucher theo loai");
        await s.Post(nv, "/api/AdminKhuyenMai/Voucher", new { maChuongTrinh = maCt, maVoucher = "TETBO", loaiGiam = "%", giaTriGiam = 5.0, phamViApDung = "THEO_MON", maMon = "MA005", soLuongToiThieu = 10 }, "voucher theo mon thieu toi da");
        await s.Post(nv, "/api/AdminKhuyenMai/Voucher", new { maChuongTrinh = maCt, maVoucher = "TETBO", loaiGiam = "%", giaTriGiam = 5.0, giamToiDa = 20000.0, giaTriDonToiThieu = 50000.0, phamViApDung = "THEO_MON", maMon = "MA005", soLuongToiThieu = 10 }, "voucher theo mon");
        await s.Post(nv, "/api/AdminKhuyenMai/Voucher", new { maChuongTrinh = maCt, maVoucher = "TET50K", loaiGiam = "VND", giaTriGiam = 1.0, phamViApDung = "TOAN_DON" }, "voucher trung ma");
        await s.Post(nv, "/api/AdminKhuyenMai/Voucher", new { maChuongTrinh = maCt, maVoucher = "PHANTRAM", loaiGiam = "%", giaTriGiam = 150.0, phamViApDung = "TOAN_DON" }, "voucher % qua 100");
        await s.Post(nv, "/api/AdminKhuyenMai/Voucher", new { maChuongTrinh = "KHONGCO", maVoucher = "ABC", loaiGiam = "%", giaTriGiam = 10.0 }, "voucher ct sai");
        await s.Post(nv, "/api/AdminKhuyenMai/Voucher", new { maChuongTrinh = maCt, maVoucher = "LOTLAI", loaiGiam = "VND", giaTriGiam = 500000.0, phamViApDung = "THEO_MON", maMon = "MA018" }, "voucher ban lo");
        var list = await s.Get(nv, "/api/AdminKhuyenMai/Voucher", "voucher list sau them");
        var maTet = FindVoucherId(list, "TET50K") ?? "KHONGCO";
        var maTetBo = FindVoucherId(list, "TETBO") ?? "KHONGCO";
        await s.Put(nv, $"/api/AdminKhuyenMai/Voucher/{maTet}", new { maChuongTrinh = maCt, maVoucher = "TET60K", loaiGiam = "VND", giaTriGiam = 60000.0, giaTriDonToiThieu = 400000.0, phamViApDung = "TOAN_DON", soLuongToiThieu = 40 }, "voucher sua");
        await s.Put(nv, "/api/AdminKhuyenMai/Voucher/KMDH05", new { maChuongTrinh = "CTKM05", maVoucher = "THANK15", loaiGiam = "%", giaTriGiam = 20.0, giaTriDonToiThieu = 600000.0, giamToiDa = 80000.0, phamViApDung = "TOAN_DON", soLuongToiThieu = 100 }, "voucher sua da dung");
        await s.Put(nv, "/api/AdminKhuyenMai/Voucher/KHONGCO", new { maChuongTrinh = maCt, maVoucher = "X", loaiGiam = "%", giaTriGiam = 1.0 }, "voucher sua khong ton tai");
        await s.Delete(nv, $"/api/AdminKhuyenMai/Voucher/{maTetBo}", "voucher xoa chua dung");
        await s.Delete(nv, "/api/AdminKhuyenMai/Voucher/KMSP05", "voucher xoa da dung");
        await s.Delete(nv, "/api/AdminKhuyenMai/Voucher/KHONGCO", "voucher xoa khong ton tai");
        await s.Delete(nv, "/api/AdminKhuyenMai/ChuongTrinh/CTKM01", "ct xoa da dung");
        await s.Delete(nv, $"/api/AdminKhuyenMai/ChuongTrinh/{maCt}", "ct xoa");
        await s.Delete(nv, "/api/AdminKhuyenMai/ChuongTrinh/KHONGCO", "ct xoa khong ton tai");
        await s.Get(nv, "/api/AdminKhuyenMai/Voucher", "voucher list cuoi");
        await s.Verify();
    }

    private static string? FindString(System.Text.Json.Nodes.JsonNode? n, string key)
    {
        if (n is System.Text.Json.Nodes.JsonObject o)
            foreach (var kv in o)
                if (string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase) && kv.Value is System.Text.Json.Nodes.JsonValue v && v.TryGetValue<string>(out var str))
                    return str;
        return null;
    }

    private static string? FindVoucherId(System.Text.Json.Nodes.JsonNode? list, string maVoucher)
    {
        if (list is not System.Text.Json.Nodes.JsonArray a) return null;
        foreach (var x in a)
            if (string.Equals(FindString(x, "maVoucher"), maVoucher, StringComparison.OrdinalIgnoreCase))
                return FindString(x, "maKmvoucher");
        return null;
    }
}
