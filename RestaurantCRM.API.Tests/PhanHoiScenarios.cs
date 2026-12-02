using RestaurantCRM.API.Tests.Infrastructure;

namespace RestaurantCRM.API.Tests;

/// <summary>DanhGia, AdminDanhGia, KhaoSat, AdminKhaoSat, ThongKe, AdminBackup (chỉ đọc).</summary>
[Collection("Api")]
public class PhanHoiScenarios(ApiFactory api)
{
    [Fact]
    public async Task DanhGia()
    {
        var s = Scenario.Start(api, "DanhGia");
        var c = api.AnDanh();
        var kh = api.Khach("KH001");
        await s.Get(c, "/api/DanhGia/MonAn/MA002", "theo mon");
        await s.Get(c, "/api/DanhGia/KhachHang/KH001", "theo khach");
        await s.Get(c, "/api/DanhGia/DaDanhGia/KH001", "da danh gia");
        await s.Get(c, "/api/DanhGia/KiemTraDonHang/HD044", "kiem tra don chua dg");
        await s.Get(c, "/api/DanhGia/KiemTraDonHang/HD004", "kiem tra don da dg");
        await s.Get(c, "/api/DanhGia/DonHang/HD004", "chi tiet dg");
        await s.Get(c, "/api/DanhGia/DonHang/HD044", "chi tiet dg chua co");
        await s.Post(kh, "/api/DanhGia/DonHang", new { maKhachHang = "KH001", maHoaDon = "HD044", soSaoChung = 4, noiDungChung = "Ngon", chiTietMon = new object[] { new { maMon = "MA002", soSao = 5, noiDung = "Rất ngon" } } }, "gui dg");
        await s.Post(kh, "/api/DanhGia/DonHang", new { maKhachHang = "KH001", maHoaDon = "HD044", soSaoChung = 4 }, "gui lai");
        await s.Post(kh, "/api/DanhGia/DonHang", new { maKhachHang = "KH001", maHoaDon = "HD091", soSaoChung = 4 }, "gui don khong phai cua minh");
        await s.Post(kh, "/api/DanhGia/DonHang", new { maKhachHang = "KH001", maHoaDon = "HD044", soSaoChung = 9 }, "so sao sai");
        await s.Put(kh, "/api/DanhGia/DonHang", new { maKhachHang = "KH001", maHoaDon = "HD044", soSaoChung = 3, noiDungChung = "Tạm", chiTietMon = new object[] { new { maMon = "MA002", soSao = 3 } } }, "sua dg");
        await s.Put(kh, "/api/DanhGia/DonHang", new { maKhachHang = "KH001", maHoaDon = "HD091", soSaoChung = 3 }, "sua dg khong ton tai");
        await s.Get(c, "/api/DanhGia/DonHang/HD044", "chi tiet sau sua");

        var nv = api.NhanVien("NV05");
        await s.Get(nv, "/api/AdminDanhGia", "admin list");
        await s.Get(nv, "/api/AdminDanhGia?search=ngon&trangThai=ChuaTraLoi&soSao=5", "admin loc");
        await s.Get(nv, "/api/AdminDanhGia/PhanTichMon", "phan tich mon");
        await s.Post(nv, "/api/AdminDanhGia/DG003/Reply", new { nguoiGuiId = "NV05", noiDung = "Cảm ơn bạn!" }, "tra loi");
        await s.Post(nv, "/api/AdminDanhGia/DG003/Reply", new { nguoiGuiId = "NV02", noiDung = "x" }, "tra loi vai tro khong duoc");
        await s.Post(nv, "/api/AdminDanhGia/DG003/Reply", new { nguoiGuiId = "NV05", noiDung = "" }, "tra loi rong");
        await s.Post(nv, "/api/AdminDanhGia/DGXX/Reply", new { nguoiGuiId = "NV05", noiDung = "x" }, "tra loi khong ton tai");
        var detail = await s.Get(c, "/api/DanhGia/DonHang/HD004", "chi tiet sau tra loi");
        var maTl = detail?["hoiThoai"]?.AsArray().LastOrDefault()?["maTraLoi"]?.GetValue<string>() ?? "TLXX";
        await s.Put(nv, $"/api/AdminDanhGia/DG003/Reply/{maTl}", new { nguoiGuiId = "NV05", noiDung = "Cảm ơn bạn nhiều!" }, "sua tra loi");
        await s.Put(nv, "/api/AdminDanhGia/DG003/Reply/TLXX", new { nguoiGuiId = "NV05", noiDung = "x" }, "sua tra loi khong ton tai");
        await s.Put(nv, "/api/AdminDanhGia/DG003/XuLy", new { daXuLy = true }, "xu ly");
        await s.Put(nv, "/api/AdminDanhGia/DGXX/XuLy", new { daXuLy = true }, "xu ly khong ton tai");
        await s.Put(nv, "/api/AdminDanhGia/DG003/TrangThai", new { hienThi = false }, "an");
        await s.Put(nv, "/api/AdminDanhGia/DGXX/TrangThai", new { hienThi = false }, "an khong ton tai");
        await s.Delete(nv, $"/api/AdminDanhGia/DG003/Reply/{maTl}", "xoa tra loi");
        await s.Delete(nv, "/api/AdminDanhGia/DG003/Reply/TLXX", "xoa tra loi khong ton tai");
        await s.Verify();
    }

    [Fact]
    public async Task KhaoSat()
    {
        var s = Scenario.Start(api, "KhaoSat");
        var c = api.AnDanh();
        await s.Get(c, "/api/KhaoSat/DanhSach?maKhachHang=KH001", "danh sach");
        await s.Get(c, "/api/KhaoSat/DanhSach", "danh sach an danh");
        await s.Get(c, "/api/KhaoSat/LichSu?maKhachHang=KH001", "lich su");
        await s.Get(c, "/api/KhaoSat/KS004?maKhachHang=KH001", "chi tiet");
        await s.Get(c, "/api/KhaoSat/KS004?maKhachHang=KH004", "chi tiet khong duoc tham gia");
        await s.Get(c, "/api/KhaoSat/KSXX", "chi tiet khong ton tai");
        await s.Post(c, "/api/KhaoSat/TraLoi", new
        {
            maKhachHang = "KH001", maKhaoSat = "KS004",
            answers = new object[]
            {
                new { maCauHoi = "CH016", maTuyChon = "TC050" },
                new { maCauHoi = "CH017", maTuyChons = new[] { "TC054" } },
                new { maCauHoi = "CH020", noiDungTuDien = "Thêm lẩu cá" }
            }
        }, "tra loi");
        await s.Post(c, "/api/KhaoSat/TraLoi", new { maKhachHang = "KH001", maKhaoSat = "KS004", answers = new[] { new { maCauHoi = "CH016", maTuyChon = "TC050" } } }, "tra loi lan 2");
        await s.Post(c, "/api/KhaoSat/TraLoi", new { maKhachHang = "KH001", maKhaoSat = "KS001", answers = Array.Empty<object>() }, "tra loi ks dong");
        await s.Post(c, "/api/KhaoSat/TraLoi", new { maKhachHang = "KH002", maKhaoSat = "KS004", answers = new[] { new { maCauHoi = "CH016", maTuyChon = "TC999" } } }, "tuy chon sai");
        await s.Get(c, "/api/KhaoSat/SoThich?maKhachHang=KH001", "so thich");
        await s.Get(c, "/api/KhaoSat/SoThich/MonYeuThich?maKhachHang=KH001", "mon yeu thich");
        await s.Put(c, "/api/KhaoSat/SoThich", new { maKhachHang = "KH001", cauTraLoi = new object[] { new { maCauHoi = "CH035", noiDung = "Dị ứng tôm" } } }, "luu so thich");
        await s.Put(c, "/api/KhaoSat/SoThich", new { maKhachHang = "KHXX", cauTraLoi = Array.Empty<object>() }, "luu so thich khach sai");
        await s.Put(c, "/api/KhaoSat/SoThich/MonYeuThich/MA002", new { maKhachHang = "KH001", yeuThich = true }, "dat mon yeu thich");
        await s.Put(c, "/api/KhaoSat/SoThich/MonYeuThich/MA002", new { maKhachHang = "KH001", yeuThich = false }, "bo mon yeu thich");
        await s.Put(c, "/api/KhaoSat/SoThich/MonYeuThich/MAXX", new { maKhachHang = "KH001", yeuThich = true }, "mon yeu thich sai");
        await s.Get(c, "/api/KhaoSat/SoThich?maKhachHang=KH001", "so thich sau");
        await s.Verify();
    }

    [Fact]
    public async Task AdminKhaoSat()
    {
        var s = Scenario.Start(api, "AdminKhaoSat");
        var nv = api.NhanVien("NV05");
        await s.Get(nv, "/api/AdminKhaoSat", "list");
        await s.Get(nv, "/api/AdminKhaoSat?search=mon&trangThai=Open", "loc");
        await s.Get(nv, "/api/AdminKhaoSat/KS004", "chi tiet");
        await s.Get(nv, "/api/AdminKhaoSat/KSXX", "chi tiet khong ton tai");
        await s.Get(nv, "/api/AdminKhaoSat/KS004/results", "ket qua");
        await s.Get(nv, "/api/AdminKhaoSat/KS004/DoiTuong", "doi tuong");
        await s.Get(nv, "/api/AdminKhaoSat/KS004/NguoiDaTraLoi", "nguoi da tra loi");
        await s.Get(nv, "/api/AdminKhaoSat/SoThich", "bo so thich");
        await s.Get(nv, "/api/AdminKhaoSat/SoThich/KhachHang", "so thich khach");
        await s.Post(nv, "/api/AdminKhaoSat/SoThich?maNhanVien=NV05", null, "tao bo so thich da co");
        var tao = await s.Post(nv, "/api/AdminKhaoSat", new
        {
            tieuDe = "Khảo sát test", maNhanVien = "NV05",
            cauHois = new object[]
            {
                new { noiDungCauHoi = "Bạn thích gì?", loaiCauHoi = "Option", tuyChons = new[] { "A", "B" }, chonNhieu = false },
                new { noiDungCauHoi = "Góp ý", loaiCauHoi = "Text", tuyChons = Array.Empty<string>() }
            }
        }, "tao");
        await s.Post(nv, "/api/AdminKhaoSat", new { tieuDe = "", cauHois = Array.Empty<object>() }, "tao thieu tieu de");
        await s.Post(nv, "/api/AdminKhaoSat", new { tieuDe = "x", cauHois = new[] { new { noiDungCauHoi = "q", loaiCauHoi = "Option", tuyChons = new[] { "A" } } } }, "tao thieu tuy chon");
        var ma = tao?["maKhaoSat"]?.GetValue<string>() ?? "KS009";
        await s.Put(nv, $"/api/AdminKhaoSat/{ma}", new { tieuDe = "Khảo sát test 2" }, "sua");
        await s.Put(nv, "/api/AdminKhaoSat/KSXX", new { tieuDe = "x" }, "sua khong ton tai");
        await s.Post(nv, $"/api/AdminKhaoSat/{ma}/CauHoi", new { noiDung = "Câu mới", loaiCauHoi = "TracNghiem", tuyChons = new[] { "X", "Y", "Z" }, chonNhieu = true }, "them cau hoi");
        await s.Post(nv, $"/api/AdminKhaoSat/{ma}/CauHoi", new { noiDung = "", loaiCauHoi = "Text" }, "them cau hoi rong");
        var ct = await s.Get(nv, $"/api/AdminKhaoSat/{ma}", "chi tiet moi");
        var cauHoi = ct?["cauHoi"]?.AsArray().FirstOrDefault();
        var maCh = cauHoi?["maCauHoi"]?.GetValue<string>() ?? "CHXX";
        var maTc = cauHoi?["tuyChons"]?.AsArray().FirstOrDefault()?["maTuyChon"]?.GetValue<string>() ?? "TCXX";
        await s.Put(nv, $"/api/AdminKhaoSat/{ma}/CauHoi/{maCh}", new { noiDung = "Bạn thích gì nhất?", loaiCauHoi = "Option", tuyChons = new[] { "A", "B", "C" } }, "sua cau hoi");
        await s.Put(nv, $"/api/AdminKhaoSat/{ma}/CauHoi/{maCh}/TuyChon/{maTc}", new { noiDungTuyChon = "A+" }, "sua tuy chon");
        await s.Put(nv, $"/api/AdminKhaoSat/{ma}/CauHoi/{maCh}/TuyChon/TCXX", new { noiDungTuyChon = "x" }, "sua tuy chon khong ton tai");
        await s.Put(nv, $"/api/AdminKhaoSat/{ma}/DoiTuong", new { maKhachHangs = new[] { "KH001", "KH002" } }, "dat doi tuong");
        await s.Put(nv, $"/api/AdminKhaoSat/{ma}/status", "Open", "mo");
        await s.Put(nv, $"/api/AdminKhaoSat/{ma}/status", "Sai", "trang thai sai");
        await s.Put(nv, "/api/AdminKhaoSat/KSXX/status", "Open", "trang thai khong ton tai");
        await s.Delete(nv, $"/api/AdminKhaoSat/{ma}/CauHoi/{maCh}", "xoa cau hoi");
        await s.Delete(nv, $"/api/AdminKhaoSat/{ma}/CauHoi/CHXX", "xoa cau hoi khong ton tai");
        await s.Delete(nv, "/api/AdminKhaoSat/KS001", "xoa ks co tra loi");
        await s.Delete(nv, $"/api/AdminKhaoSat/{ma}", "xoa");
        await s.Delete(nv, "/api/AdminKhaoSat/KSXX", "xoa khong ton tai");
        await s.Verify();
    }

    [Fact]
    public async Task ThongKe()
    {
        var s = Scenario.Start(api, "ThongKe");
        var nv = api.NhanVien();
        await s.Get(nv, "/api/ThongKe/DoanhThuTheoThang?nam=2026", "doanh thu thang");
        await s.Get(nv, "/api/ThongKe/MonBanChay", "mon ban chay");
        await s.Get(nv, "/api/ThongKe/MonBanChay?top=10", "mon ban chay top 10");
        await s.Get(nv, "/api/ThongKe/DashboardMetrics", "dashboard");
        await s.Get(nv, "/api/ThongKe/PhanTichKhachHang", "phan tich khach");
        await s.Get(nv, "/api/ThongKe/BaoCaoDoanhThuTheoQuy?nam=2026", "bao cao quy 2026");
        await s.Get(nv, "/api/ThongKe/BaoCaoDoanhThuTheoQuy?nam=2020", "bao cao quy 2020");
        await s.Get(api.Khach("KH001"), "/api/ThongKe/DashboardMetrics", "khach goi");
        await s.Get(api.AnDanh(), "/api/ThongKe/DashboardMetrics", "an danh goi");
        await s.Verify();
    }
}
