using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Hồ sơ sở thích phía khách (KhaoSatController, nhóm api/KhaoSat/SoThich).</summary>
    public interface ISoThichService
    {
        /// <summary>KhaoSatController.GetSoThich (DuLieu: SoThichChuaCoHoSoDto hoặc SoThichHoSoDto)</summary>
        Task<object> HoSoAsync(string? maKhachHang);

        /// <summary>KhaoSatController.GetMonYeuThich</summary>
        Task<MonYeuThichDto> MonYeuThichAsync(string? maKhachHang);

        /// <summary>KhaoSatController.LuuSoThich</summary>
        Task<KetQua<LuuSoThichKetQua>> LuuAsync(SoThichLuuRequest request);

        /// <summary>KhaoSatController.DatMonYeuThich</summary>
        Task<KetQua<MonYeuThichKetQua>> DatMonYeuThichAsync(string maMon, MonYeuThichRequest request);
    }

    /// <summary>Phần nghiệp vụ endpoint (instance) của SoThichService; các hàm tiện ích static giữ nguyên ở SoThichService.cs.</summary>
    public partial class SoThichService
    {
        private readonly IRestaurantService _service;

        public SoThichService(IRestaurantService service)
        {
            _service = service;
        }

        // GET: api/KhaoSat/SoThich?maKhachHang= - Danh mục sở thích + lựa chọn hiện tại của khách
        public async Task<object> HoSoAsync(string? maKhachHang)
        {
            var bo = await SoThichService.LayBoSoThichAsync(_service);
            if (bo == null) return new SoThichChuaCoHoSoDto { CoHoSo = false };

            PhieuTraLoi? phieu = null;
            if (!string.IsNullOrWhiteSpace(maKhachHang))
            {
                phieu = await _service.Query<PhieuTraLoi>()
                    .Include(p => p.CauTraLoi)
                    .FirstOrDefaultAsync(p => p.MaKhaoSat == bo.MaKhaoSat && p.MaKhachHang == maKhachHang);
            }
            var cauTraLois = phieu?.CauTraLoi.ToList() ?? new List<CauTraLoi>();
            var daChon = cauTraLois.Where(c => c.MaTuyChon != null).Select(c => c.MaTuyChon!).ToHashSet();
            var cauMon = SoThichService.TimCauMonYeuThich(bo);

            return new SoThichHoSoDto
            {
                CoHoSo = true,
                MaKhaoSat = bo.MaKhaoSat,
                TieuDe = bo.TieuDe,
                CoMonYeuThich = cauMon != null,
                MaCauMonYeuThich = cauMon?.MaCauHoi,
                DaKhaiBao = phieu != null,
                NgayCapNhat = phieu?.NgayTraLoi,
                CauHoi = AdminKhaoSatService.SapXep(bo.CauHoiKhaoSat, c => c.MaCauHoi).Select(c => new SoThichCauHoiDto
                {
                    MaCauHoi = c.MaCauHoi,
                    NoiDungCauHoi = c.NoiDungCauHoi,
                    LoaiCauHoi = AdminKhaoSatService.ChuanHoaLoai(c.LoaiCauHoi) ?? c.LoaiCauHoi,
                    ChonNhieu = c.ChonNhieu,
                    LaMonYeuThich = c == cauMon,
                    LaDiUng = SoThichService.LaCauDiUng(c.NoiDungCauHoi),
                    // Món ngừng bán chỉ hiện khi khách đang chọn (để còn bỏ chọn được)
                    TuyChon = AdminKhaoSatService.SapXep(c.TuyChonCauHoi, t => t.MaTuyChon)
                        .Where(t => t.MaMonNavigation == null || !SoThichService.NgungBan(t.MaMonNavigation.TrangThai) || daChon.Contains(t.MaTuyChon))
                        .Select(t => new SoThichTuyChonDto
                        {
                            MaTuyChon = t.MaTuyChon,
                            NoiDungTuyChon = t.NoiDungTuyChon,
                            MaMon = t.MaMon,
                            TenMon = t.MaMonNavigation?.TenMon,
                            DuongDanAnh = t.MaMonNavigation?.DuongDanAnh,
                            NgungBan = t.MaMonNavigation != null && SoThichService.NgungBan(t.MaMonNavigation.TrangThai),
                            DaChon = daChon.Contains(t.MaTuyChon)
                        }),
                    NoiDung = cauTraLois.FirstOrDefault(x => x.MaCauHoi == c.MaCauHoi && x.MaTuyChon == null)?.NoiDungTuDien
                })
            };
        }

        // GET: api/KhaoSat/SoThich/MonYeuThich?maKhachHang= - Các món khách đang ♥ (để tô nút ♥ trên trang món)
        public async Task<MonYeuThichDto> MonYeuThichAsync(string? maKhachHang)
        {
            var bo = await SoThichService.LayBoSoThichAsync(_service);
            var cauMon = bo == null ? null : SoThichService.TimCauMonYeuThich(bo);
            if (cauMon == null) return new MonYeuThichDto { CoMonYeuThich = false, MaMons = new List<string>() };

            var maMons = string.IsNullOrWhiteSpace(maKhachHang)
                ? new List<string>()
                : await _service.Query<CauTraLoi>()
                    .Where(c => c.MaCauHoi == cauMon.MaCauHoi && c.MaTuyChonNavigation != null && c.MaTuyChonNavigation.MaMon != null
                                && c.MaPhieuTraLoiNavigation != null && c.MaPhieuTraLoiNavigation.MaKhachHang == maKhachHang)
                    .Select(c => c.MaTuyChonNavigation!.MaMon!)
                    .Distinct()
                    .ToListAsync();
            return new MonYeuThichDto { CoMonYeuThich = true, MaMons = maMons };
        }

        // PUT: api/KhaoSat/SoThich - Lưu (ghi đè) hồ sơ sở thích của khách (R8, R9)
        public async Task<KetQua<LuuSoThichKetQua>> LuuAsync(SoThichLuuRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.MaKhachHang))
                return KetQua.BadRequest("Thiếu mã khách hàng.");
            var maKhachHang = request.MaKhachHang.Trim();
            var loiKhach = await KhachHangValidator.KiemTraHoatDongAsync(_service, maKhachHang);
            if (loiKhach != null) return KetQua.BadRequest(loiKhach);

            var bo = await SoThichService.LayBoSoThichAsync(_service);
            if (bo == null) return KetQua.BadRequest("Nhà hàng chưa mở hồ sơ sở thích.");

            var phieu = await _service.Query<PhieuTraLoi>()
                .Include(p => p.CauTraLoi)
                .FirstOrDefaultAsync(p => p.MaKhaoSat == bo.MaKhaoSat && p.MaKhachHang == maKhachHang);
            var daChonTruoc = phieu?.CauTraLoi.Where(c => c.MaTuyChon != null).Select(c => c.MaTuyChon!).ToHashSet() ?? new HashSet<string>();

            // Kiểm tra toàn bộ trước khi ghi (R9). Mọi câu đều không bắt buộc (R7).
            var cauHois = bo.CauHoiKhaoSat.ToDictionary(c => c.MaCauHoi);
            var cauMon = SoThichService.TimCauMonYeuThich(bo);
            var dong = new List<(string MaCauHoi, string? MaTuyChon, string? NoiDung)>();
            var daGap = new HashSet<string>();
            foreach (var item in request.CauTraLoi ?? new List<SoThichCauTraLoi>())
            {
                var maCauHoi = item?.MaCauHoi?.Trim();
                if (string.IsNullOrEmpty(maCauHoi) || !cauHois.TryGetValue(maCauHoi, out var cauHoi))
                    return KetQua.BadRequest("Câu trả lời không thuộc hồ sơ sở thích.");
                if (!daGap.Add(maCauHoi))
                    return KetQua.BadRequest($"Câu \"{cauHoi.NoiDungCauHoi}\" bị gửi trùng.");

                var ds = (item!.MaTuyChons ?? new List<string>())
                    .Where(m => !string.IsNullOrWhiteSpace(m)).Select(m => m.Trim()).ToList();

                if (AdminKhaoSatService.ChuanHoaLoai(cauHoi.LoaiCauHoi) == AdminKhaoSatService.TracNghiem)
                {
                    if (ds.Distinct().Count() != ds.Count)
                        return KetQua.BadRequest($"Câu \"{cauHoi.NoiDungCauHoi}\" có đáp án bị chọn trùng.");
                    if (!cauHoi.ChonNhieu && ds.Count > 1)
                        return KetQua.BadRequest($"Câu \"{cauHoi.NoiDungCauHoi}\" chỉ được chọn 1 đáp án.");
                    if (cauHoi == cauMon && ds.Count > SoThichService.SoMonYeuThichToiDa)
                        return KetQua.BadRequest($"Chỉ được chọn tối đa {SoThichService.SoMonYeuThichToiDa} món yêu thích.");
                    foreach (var ma in ds)
                    {
                        var tc = cauHoi.TuyChonCauHoi.FirstOrDefault(t => t.MaTuyChon == ma);
                        if (tc == null)
                            return KetQua.BadRequest($"Đáp án không hợp lệ cho câu \"{cauHoi.NoiDungCauHoi}\".");
                        // Món ngừng bán: giữ được nếu đã chọn từ trước, không chọn mới được (R10)
                        if (tc.MaMonNavigation != null && !SoThichService.DangKinhDoanh(tc.MaMonNavigation.TrangThai) && !daChonTruoc.Contains(ma))
                            return KetQua.BadRequest($"Món \"{tc.MaMonNavigation.TenMon}\" đã ngừng bán, không thể thêm vào yêu thích.");
                        dong.Add((maCauHoi, ma, null));
                    }
                }
                else
                {
                    if (ds.Count > 0)
                        return KetQua.BadRequest($"Câu \"{cauHoi.NoiDungCauHoi}\" là câu tự luận, không có lựa chọn.");
                    var noiDung = item.NoiDung?.Trim();
                    if (noiDung?.Length > SoThichService.DoDaiGhiChuToiDa)
                        return KetQua.BadRequest($"Câu \"{cauHoi.NoiDungCauHoi}\" tối đa {SoThichService.DoDaiGhiChuToiDa} ký tự.");
                    if (!string.IsNullOrEmpty(noiDung))
                        dong.Add((maCauHoi, null, noiDung));
                }
            }

            // Ghi đè trên chính phiếu của khách, trong 1 transaction (R8)
            try
            {
                using var transaction = await _service.BeginTransactionAsync();
                if (phieu != null)
                {
                    _service.RemoveRange(phieu.CauTraLoi.ToList());
                    if (dong.Count == 0)
                        _service.Remove(phieu);   // không còn gì: quay về "chưa khai báo"
                    else
                        phieu.NgayTraLoi = DateTime.Now;
                    // Lưu phần xóa trước để không vướng UNIQUE (maPhieuTraLoi, maTuyChon) khi thêm lại cùng đáp án
                    await _service.SaveChangesAsync();
                }

                if (dong.Count > 0)
                {
                    if (phieu == null)
                    {
                        phieu = new PhieuTraLoi
                        {
                            MaPhieuTraLoi = SoThichService.MaPhieuMoi(),
                            MaKhaoSat = bo.MaKhaoSat,
                            MaKhachHang = maKhachHang,
                            NgayTraLoi = DateTime.Now
                        };
                        _service.Add(phieu);
                    }
                    foreach (var (maCauHoi, maTuyChon, noiDung) in dong)
                    {
                        _service.Add(new CauTraLoi
                        {
                            MaCauTraLoi = SoThichService.MaCauTraLoiMoi(),
                            MaPhieuTraLoi = phieu.MaPhieuTraLoi,
                            MaCauHoi = maCauHoi,
                            MaTuyChon = maTuyChon,
                            NoiDungTuDien = noiDung
                        });
                    }
                    await _service.SaveChangesAsync();
                }
                await transaction.CommitAsync();
            }
            catch (DbUpdateException ex) when (DbErrorHelper.IsUniqueViolation(ex))
            {
                return KetQua.BadRequest("Hồ sơ sở thích vừa được cập nhật ở nơi khác, vui lòng tải lại trang và thử lại.");
            }

            return KetQua.Ok(new LuuSoThichKetQua
            {
                Message = dong.Count == 0 ? "Đã xóa hồ sơ sở thích của bạn." : "Đã lưu sở thích của bạn.",
                DaKhaiBao = dong.Count > 0,
                NgayCapNhat = dong.Count > 0 ? phieu?.NgayTraLoi : null
            });
        }

        // PUT: api/KhaoSat/SoThich/MonYeuThich/{maMon} - Bật / tắt ♥ một món (R10)
        public async Task<KetQua<MonYeuThichKetQua>> DatMonYeuThichAsync(string maMon, MonYeuThichRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.MaKhachHang))
                return KetQua.BadRequest("Thiếu mã khách hàng.");
            var maKhachHang = request.MaKhachHang.Trim();
            var loiKhach = await KhachHangValidator.KiemTraHoatDongAsync(_service, maKhachHang);
            if (loiKhach != null) return KetQua.BadRequest(loiKhach);

            var bo = await SoThichService.LayBoSoThichAsync(_service);
            var cauMon = bo == null ? null : SoThichService.TimCauMonYeuThich(bo);
            if (bo == null || cauMon == null)
                return KetQua.BadRequest("Nhà hàng chưa mở mục \"Món yêu thích\".");

            var mon = await _service.Query<MonAn>().FirstOrDefaultAsync(m => m.MaMon == maMon);
            if (mon == null) return KetQua.NotFound("Không tìm thấy món ăn.");

            var tuyChon = cauMon.TuyChonCauHoi.FirstOrDefault(t => t.MaMon == maMon);
            var phieu = await _service.Query<PhieuTraLoi>()
                .Include(p => p.CauTraLoi)
                .FirstOrDefaultAsync(p => p.MaKhaoSat == bo.MaKhaoSat && p.MaKhachHang == maKhachHang);
            var dongHienCo = tuyChon == null ? null : phieu?.CauTraLoi.FirstOrDefault(c => c.MaTuyChon == tuyChon.MaTuyChon);

            if (request.YeuThich)
            {
                if (dongHienCo != null) return KetQua.Ok(new MonYeuThichKetQua { YeuThich = true, Message = "Món đã có trong danh sách yêu thích." });
                if (!SoThichService.DangKinhDoanh(mon.TrangThai))
                    return KetQua.BadRequest("Món này đã ngừng bán, không thể thêm vào yêu thích.");
                int soMon = phieu?.CauTraLoi.Count(c => c.MaCauHoi == cauMon.MaCauHoi && c.MaTuyChon != null) ?? 0;
                if (soMon >= SoThichService.SoMonYeuThichToiDa)
                    return KetQua.BadRequest($"Bạn chỉ được lưu tối đa {SoThichService.SoMonYeuThichToiDa} món yêu thích.");

                // Chưa có đáp án cho món này: tự tạo trong câu "Món yêu thích"
                if (tuyChon == null)
                    tuyChon = await SoThichService.TaoDapAnMonAsync(_service, cauMon, mon);
                if (phieu == null)
                {
                    phieu = new PhieuTraLoi
                    {
                        MaPhieuTraLoi = SoThichService.MaPhieuMoi(),
                        MaKhaoSat = bo.MaKhaoSat,
                        MaKhachHang = maKhachHang
                    };
                    _service.Add(phieu);
                }
                phieu.NgayTraLoi = DateTime.Now;
                _service.Add(new CauTraLoi
                {
                    MaCauTraLoi = SoThichService.MaCauTraLoiMoi(),
                    MaPhieuTraLoi = phieu.MaPhieuTraLoi,
                    MaCauHoi = cauMon.MaCauHoi,
                    MaTuyChon = tuyChon.MaTuyChon
                });
            }
            else
            {
                if (dongHienCo == null || phieu == null) return KetQua.Ok(new MonYeuThichKetQua { YeuThich = false, Message = "Món không có trong danh sách yêu thích." });
                _service.Remove(dongHienCo);
                // Phiếu rỗng thì xóa luôn: khách quay về "chưa khai báo" (R8)
                if (phieu.CauTraLoi.Count == 1)
                    _service.Remove(phieu);
                else
                    phieu.NgayTraLoi = DateTime.Now;
            }

            try
            {
                await _service.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbErrorHelper.IsUniqueViolation(ex))
            {
                return KetQua.BadRequest("Thao tác vừa được thực hiện ở nơi khác, vui lòng tải lại trang và thử lại.");
            }

            return KetQua.Ok(new MonYeuThichKetQua
            {
                YeuThich = request.YeuThich,
                Message = request.YeuThich ? "Đã thêm vào món yêu thích." : "Đã bỏ khỏi món yêu thích."
            });
        }
    }
}
