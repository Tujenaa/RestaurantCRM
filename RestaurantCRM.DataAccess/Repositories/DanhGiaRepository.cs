using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.DataAccess.Data;

namespace RestaurantCRM.DataAccess.Repositories;

public sealed class DanhGiaRepository(RestaurantCrmContext db) : RepositoryBase(db), IDanhGiaRepository
{
    // ── Phía khách ──
    public async Task<List<DanhGiaMonDto>> TheoMonAsync(string maMon)
    {
        return await Db.Set<ChiTietDanhGia>()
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
    }

    public async Task<List<DanhGiaKhachHangDto>> TheoKhachHangAsync(string maKhachHang)
    {
        return await Db.Set<DanhGia>()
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
    }

    public async Task<List<string>> DonHangDaDanhGiaAsync(string maKhachHang)
    {
        return await Db.Set<DanhGia>()
            .Where(d => d.MaKhachHang == maKhachHang && !string.IsNullOrEmpty(d.MaHoaDon))
            .Select(d => d.MaHoaDon!)
            .Distinct()
            .ToListAsync();
    }

    public Task<bool> DaDanhGiaDonAsync(string maHoaDon) => Db.Set<DanhGia>().AnyAsync(d => d.MaHoaDon == maHoaDon);

    public async Task<(bool TonTai, string? MaKhachHang)> LayChuSoHuuDonAsync(string maHoaDon)
    {
        var row = await Db.Set<HoaDon>()
            .AsNoTracking()
            .Where(h => h.MaHoaDon == maHoaDon)
            .Select(h => new { h.MaKhachHang })
            .FirstOrDefaultAsync();
        return row == null ? (false, null) : (true, row.MaKhachHang);
    }

    public async Task<DanhGia?> LayDanhGiaDonDayDuAsync(string maHoaDon)
    {
        return await Db.Set<DanhGia>()
            .Where(d => d.MaHoaDon == maHoaDon)
            .Include(d => d.MaKhachHangNavigation)
            .Include(d => d.ChiTietDanhGia)
                .ThenInclude(ct => ct.MaMonNavigation)
            .Include(d => d.TraLoiDanhGia)
                .ThenInclude(t => t.MaNhanVienNavigation)
            .FirstOrDefaultAsync();
    }

    public async Task<(bool TonTai, string? MaKhachHang, string? TrangThai)> LayHoaDonDeDanhGiaAsync(OrderReviewBatchRequest request)
    {
        var hoaDon = await Db.Set<HoaDon>()
            .Where(h => h.MaHoaDon == request.MaHoaDon)
            .Select(h => new { h.MaKhachHang, h.TrangThai })
            .FirstOrDefaultAsync();
        return hoaDon == null ? (false, null, null) : (true, hoaDon.MaKhachHang, hoaDon.TrangThai);
    }

    public Task<bool> DaDanhGiaAsync(OrderReviewBatchRequest request) =>
        Db.Set<DanhGia>().AnyAsync(d => d.MaHoaDon == request.MaHoaDon);

    public async Task<List<string>> LayMonTrongDonAsync(string maHoaDon)
    {
        return await Db.Set<ChiTietHoaDon>()
            .Where(ct => ct.MaHoaDon == maHoaDon && ct.MaMon != null && ct.SoLuong > 0)
            .Select(ct => ct.MaMon!)
            .Distinct()
            .ToListAsync();
    }

    public async Task<DanhGia?> LayDanhGiaDeSuaAsync(UpdateOrderReviewRequest request)
    {
        return await Db.Set<DanhGia>()
            .Where(d => d.MaHoaDon == request.MaHoaDon)
            .Include(d => d.ChiTietDanhGia)
            .FirstOrDefaultAsync();
    }

    // ── Quản trị ──
    public async Task<List<ChiTietDanhGiaPhanTichDuLieu>> LayChiTietPhanTichAsync()
    {
        return await Db.Set<ChiTietDanhGia>()
            .Select(ct => new ChiTietDanhGiaPhanTichDuLieu
            {
                MaDanhGia = ct.MaDanhGia,
                MaMon = ct.MaMon,
                TenMon = ct.MaMonNavigation != null ? ct.MaMonNavigation.TenMon : ct.MaMon,
                SoSao = ct.SoSao,
                SoSaoDon = ct.MaDanhGiaNavigation.SoSao,
                NoiDung = ct.NoiDung,
                NgayDanhGia = ct.MaDanhGiaNavigation.NgayDanhGia,
                HienThi = ct.MaDanhGiaNavigation.TrangThai
            })
            .ToListAsync();
    }

    public async Task<List<DanhGiaQuanTriDto>> DanhSachQuanTriAsync(string? search, string? trangThai, int? soSao)
    {
        var query = Db.Set<DanhGia>().AsQueryable();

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
        }

        if (soSao.HasValue)
        {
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

        return await query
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
    }

    public ValueTask<DanhGia?> TimAsync(string id) => Db.Set<DanhGia>().FindAsync(id);

    public Task<bool> DaCoTraLoiAsync(string id) => Db.Set<TraLoiDanhGia>().AnyAsync(t => t.MaDanhGia == id);

    public async Task<TraLoiDanhGia?> LayTraLoiAsync(string maTraLoi, string id)
    {
        return await Db.Set<TraLoiDanhGia>()
            .FirstOrDefaultAsync(t => t.MaTraLoi == maTraLoi && t.MaDanhGia == id);
    }

    public async Task<(bool TonTai, string? TrangThai, string? MaVaiTro)> LayNhanVienTraLoiAsync(string maNhanVien)
    {
        var nv = await Db.Set<NhanVien>()
            .Where(n => n.MaNhanVien == maNhanVien)
            .Select(n => new { n.TrangThai, n.MaVaiTro })
            .FirstOrDefaultAsync();
        return nv == null ? (false, null, null) : (true, nv.TrangThai, nv.MaVaiTro);
    }

    public void Them(DanhGia danhGia) => Db.Set<DanhGia>().Add(danhGia);
    public void ThemChiTiet(ChiTietDanhGia chiTiet) => Db.Set<ChiTietDanhGia>().Add(chiTiet);
    public void ThemTraLoi(TraLoiDanhGia traLoi) => Db.Set<TraLoiDanhGia>().Add(traLoi);
    public void XoaTraLoi(TraLoiDanhGia traLoi) => Db.Set<TraLoiDanhGia>().Remove(traLoi);
}
