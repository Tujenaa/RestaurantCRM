using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Khảo sát phía khách (KhaoSatController, phần khảo sát thường).</summary>
    public interface IKhaoSatService
    {
        /// <summary>KhaoSatController.SubmitTraLoi</summary>
        Task<KetQua<ThongBaoKetQua>> GuiTraLoiAsync(SurveyAnswerRequest request);

        /// <summary>KhaoSatController.GetDanhSach</summary>
        Task<IEnumerable<KhaoSatKhachDto>> DanhSachAsync(string? maKhachHang);

        /// <summary>KhaoSatController.GetLichSu</summary>
        Task<IEnumerable<LichSuKhaoSatDto>> LichSuAsync(string maKhachHang);

        /// <summary>KhaoSatController.GetById</summary>
        Task<KetQua<KhaoSatKhachChiTietDto>> ChiTietAsync(string id, string? maKhachHang);
    }

    public class KhaoSatService : IKhaoSatService
    {
        private readonly IRestaurantService _service;

        public KhaoSatService(IRestaurantService service)
        {
            _service = service;
        }

        /// <summary>
        /// Khách được tham gia khi khảo sát không giới hạn đối tượng (công khai)
        /// hoặc khách có trong danh sách DOI_TUONG_KHAO_SAT của khảo sát.
        /// </summary>
        private static bool DuocThamGia(KhaoSat ks, string? maKhachHang) =>
            !ks.DoiTuongKhaoSat.Any() ||
            (!string.IsNullOrEmpty(maKhachHang) && ks.DoiTuongKhaoSat.Any(d => d.MaKhachHang == maKhachHang));

        // POST: api/KhaoSat/TraLoi - Nhận phiếu trả lời khảo sát từ khách hàng
        public async Task<KetQua<ThongBaoKetQua>> GuiTraLoiAsync(SurveyAnswerRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.MaKhaoSat) || string.IsNullOrWhiteSpace(request.MaKhachHang))
            {
                return KetQua.BadRequest("Thông tin khảo sát hoặc khách hàng không hợp lệ.");
            }

            var loiKhach = await KhachHangValidator.KiemTraHoatDongAsync(_service, request.MaKhachHang);
            if (loiKhach != null) return KetQua.BadRequest(loiKhach);

            var khaoSat = await _service.Query<KhaoSat>()
                .Include(k => k.DoiTuongKhaoSat)
                .Include(k => k.CauHoiKhaoSat)
                    .ThenInclude(c => c.TuyChonCauHoi)
                .FirstOrDefaultAsync(k => k.MaKhaoSat == request.MaKhaoSat && k.TrangThai == "Open");
            if (khaoSat == null)
            {
                return KetQua.BadRequest("Khảo sát không tồn tại hoặc đã đóng.");
            }
            if (khaoSat.LaSoThich)
            {
                return KetQua.BadRequest("Hồ sơ sở thích được cập nhật ở mục \"Sở thích của tôi\", không gửi như khảo sát.");
            }
            if (!DuocThamGia(khaoSat, request.MaKhachHang))
            {
                return KetQua.BadRequest("Bạn không thuộc đối tượng của khảo sát này.");
            }

            var daGui = await _service.Query<PhieuTraLoi>()
            .AnyAsync(p => p.MaKhaoSat == request.MaKhaoSat && p.MaKhachHang == request.MaKhachHang);
            if (daGui) return KetQua.BadRequest("Bạn đã hoàn thành khảo sát này rồi.");

            // Kiểm tra toàn bộ câu trả lời trước khi lưu; sai ở đâu thì không lưu gì
            var (loiTraLoi, cauTraLois) = KiemTraCauTraLoi(khaoSat, request.Answers);
            if (loiTraLoi != null) return KetQua.BadRequest(loiTraLoi);

            var phieuTraLoi = new PhieuTraLoi
            {
                MaPhieuTraLoi = "PTL" + Guid.NewGuid().ToString().Substring(0, 7).ToUpper(),
                MaKhaoSat = request.MaKhaoSat,
                MaKhachHang = request.MaKhachHang,
                NgayTraLoi = DateTime.Now
            };

            _service.Add(phieuTraLoi);

            foreach (var (maCauHoi, maTuyChon, noiDung) in cauTraLois)
            {
                _service.Add(new CauTraLoi
                {
                    MaCauTraLoi = "CTL" + Guid.NewGuid().ToString().Substring(0, 7).ToUpper(),
                    MaPhieuTraLoi = phieuTraLoi.MaPhieuTraLoi,
                    MaCauHoi = maCauHoi,
                    MaTuyChon = maTuyChon,
                    NoiDungTuDien = noiDung
                });
            }

            // Đánh dấu hoàn thành đối tượng khảo sát nếu khách hàng có trong danh sách
            var doiTuong = khaoSat.DoiTuongKhaoSat.FirstOrDefault(d => d.MaKhachHang == request.MaKhachHang);
            if (doiTuong != null)
            {
                doiTuong.DaHoanThanh = true;
            }

            try
            {
                await _service.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (DbErrorHelper.IsUniqueViolation(ex))
            {
                // Gửi 2 lần cùng lúc: lần sau vướng UNIQUE(maKhaoSat, maKhachHang)
                return KetQua.BadRequest("Bạn đã hoàn thành khảo sát này rồi.");
            }

            return KetQua.Ok(new ThongBaoKetQua { Message = "Gửi phản hồi thành công" });
        }

        private const int DoDaiTuLuanToiDa = 1000;   // khớp ô nhập trên Web

        /// <summary>
        /// Kiểm tra phiếu trả lời. Trả về lỗi đầu tiên, hoặc danh sách dòng CAU_TRA_LOI cần lưu.
        /// Trắc nghiệm: bắt buộc ít nhất 1 đáp án; câu không cho chọn nhiều thì đúng 1; đáp án phải thuộc đúng câu,
        /// không trùng; mỗi đáp án là 1 dòng. Tự luận: không có tùy chọn, trim, tối đa 1000 ký tự; để trống thì không lưu dòng.
        /// </summary>
        private static (string? Loi, List<(string MaCauHoi, string? MaTuyChon, string? NoiDung)> CauTraLois)
            KiemTraCauTraLoi(KhaoSat khaoSat, List<AnswerItem>? answers)
        {
            var ketQua = new List<(string, string?, string?)>();
            if (answers == null || answers.Count == 0)
                return ("Vui lòng trả lời các câu hỏi của khảo sát.", ketQua);

            var cauHois = khaoSat.CauHoiKhaoSat.ToDictionary(c => c.MaCauHoi);
            var daTraLoi = new HashSet<string>();

            foreach (var answer in answers)
            {
                var maCauHoi = answer?.MaCauHoi?.Trim();
                if (string.IsNullOrEmpty(maCauHoi) || !cauHois.TryGetValue(maCauHoi, out var cauHoi))
                    return ("Câu trả lời không thuộc khảo sát này.", ketQua);
                if (!daTraLoi.Add(maCauHoi))
                    return ($"Câu hỏi \"{cauHoi.NoiDungCauHoi}\" bị trả lời trùng.", ketQua);

                // Gom MaTuyChon (kiểu cũ) và MaTuyChons (chọn nhiều)
                var dsChon = new List<string>();
                if (!string.IsNullOrWhiteSpace(answer!.MaTuyChon)) dsChon.Add(answer.MaTuyChon.Trim());
                if (answer.MaTuyChons != null)
                    dsChon.AddRange(answer.MaTuyChons.Where(m => !string.IsNullOrWhiteSpace(m)).Select(m => m.Trim()));

                if (AdminKhaoSatService.ChuanHoaLoai(cauHoi.LoaiCauHoi) == AdminKhaoSatService.TracNghiem)
                {
                    if (dsChon.Count == 0)
                        return ($"Vui lòng chọn đáp án cho câu hỏi \"{cauHoi.NoiDungCauHoi}\".", ketQua);
                    if (dsChon.Distinct().Count() != dsChon.Count)
                        return ($"Câu hỏi \"{cauHoi.NoiDungCauHoi}\" có đáp án bị chọn trùng.", ketQua);
                    if (!cauHoi.ChonNhieu && dsChon.Count > 1)
                        return ($"Câu hỏi \"{cauHoi.NoiDungCauHoi}\" chỉ được chọn 1 đáp án.", ketQua);
                    foreach (var maTuyChon in dsChon)
                    {
                        if (!cauHoi.TuyChonCauHoi.Any(t => t.MaTuyChon == maTuyChon))
                            return ($"Đáp án không hợp lệ cho câu hỏi \"{cauHoi.NoiDungCauHoi}\".", ketQua);
                        ketQua.Add((maCauHoi, maTuyChon, null));
                    }
                }
                else
                {
                    if (dsChon.Count > 0)
                        return ($"Câu hỏi \"{cauHoi.NoiDungCauHoi}\" là câu tự luận, không có lựa chọn.", ketQua);
                    var noiDung = answer.NoiDungTuDien?.Trim();
                    if (noiDung?.Length > DoDaiTuLuanToiDa)
                        return ($"Câu trả lời cho \"{cauHoi.NoiDungCauHoi}\" tối đa {DoDaiTuLuanToiDa} ký tự.", ketQua);
                    if (!string.IsNullOrEmpty(noiDung))
                        ketQua.Add((maCauHoi, null, noiDung));
                }
            }

            var thieu = cauHois.Values.FirstOrDefault(c =>
                AdminKhaoSatService.ChuanHoaLoai(c.LoaiCauHoi) == AdminKhaoSatService.TracNghiem && !daTraLoi.Contains(c.MaCauHoi));
            if (thieu != null)
                return ($"Vui lòng trả lời câu hỏi \"{thieu.NoiDungCauHoi}\".", ketQua);

            return (null, ketQua);
        }

        // GET: api/KhaoSat/DanhSach?maKhachHang=KH01
        public async Task<IEnumerable<KhaoSatKhachDto>> DanhSachAsync(string? maKhachHang)
        {
            var dsKhaoSat = (await _service.Query<KhaoSat>().ChiKhaoSatThuong()
                .Include(k => k.CauHoiKhaoSat)
                .Include(k => k.DoiTuongKhaoSat)
                .Where(k => k.TrangThai == "Open")
                .OrderByDescending(k => k.NgayTao)
                .ToListAsync())
                .Where(k => DuocThamGia(k, maKhachHang))
                .ToList();

            var daTraLoi = new HashSet<string>();
            if (!string.IsNullOrEmpty(maKhachHang))
            {
                var ds = await _service.Query<PhieuTraLoi>()
                    .Where(p => p.MaKhachHang == maKhachHang)
                    .Select(p => p.MaKhaoSat)
                    .ToListAsync();
                daTraLoi = ds.Where(x => x != null).Select(x => x!).ToHashSet();
            }

            return dsKhaoSat.Select(k => new KhaoSatKhachDto
            {
                MaKhaoSat = k.MaKhaoSat,
                TieuDe = k.TieuDe,
                SoCauHoi = k.CauHoiKhaoSat.Count,
                DaTraLoi = daTraLoi.Contains(k.MaKhaoSat)
            });
        }

        // GET: api/KhaoSat/LichSu?maKhachHang=KH01
        public async Task<IEnumerable<LichSuKhaoSatDto>> LichSuAsync(string maKhachHang)
        {
            var phieus = await _service.Query<PhieuTraLoi>()
                .Where(p => p.MaKhachHang == maKhachHang
                            && !(p.MaKhaoSatNavigation != null && p.MaKhaoSatNavigation.LaSoThich))
                .OrderByDescending(p => p.NgayTraLoi)
                .ToListAsync();

            var maKs = phieus.Select(p => p.MaKhaoSat).Distinct().ToList();
            var tieuDe = await _service.Query<KhaoSat>()
                .Where(k => maKs.Contains(k.MaKhaoSat))
                .ToDictionaryAsync(k => k.MaKhaoSat, k => k.TieuDe);

            return phieus.Select(p => new LichSuKhaoSatDto
            {
                MaKhaoSat = p.MaKhaoSat,
                TieuDe = tieuDe.GetValueOrDefault(p.MaKhaoSat ?? "") ?? "(Khảo sát đã xóa)",
                NgayGui = p.NgayTraLoi
            });
        }

        // GET: api/KhaoSat/{id}?maKhachHang=
        public async Task<KetQua<KhaoSatKhachChiTietDto>> ChiTietAsync(string id, string? maKhachHang)
        {
            var khaoSat = await _service.Query<KhaoSat>()
                .Include(k => k.CauHoiKhaoSat).ThenInclude(c => c.TuyChonCauHoi)
                .Include(k => k.DoiTuongKhaoSat)
                .FirstOrDefaultAsync(k => k.MaKhaoSat == id && k.TrangThai == "Open" && !k.LaSoThich);

            if (khaoSat == null || !DuocThamGia(khaoSat, maKhachHang))
                return KetQua.NotFound("Khảo sát không tồn tại, đã đóng hoặc bạn không thuộc đối tượng khảo sát.");

            return KetQua.Ok(new KhaoSatKhachChiTietDto
            {
                MaKhaoSat = khaoSat.MaKhaoSat,
                TieuDe = khaoSat.TieuDe,
                CauHoi = AdminKhaoSatService.SapXep(khaoSat.CauHoiKhaoSat, c => c.MaCauHoi).Select(c => new CauHoiKhaoSatKhachDto
                {
                    MaCauHoi = c.MaCauHoi,
                    NoiDungCauHoi = c.NoiDungCauHoi,
                    LoaiCauHoi = c.LoaiCauHoi,
                    ChonNhieu = c.ChonNhieu,
                    TuyChon = AdminKhaoSatService.SapXep(c.TuyChonCauHoi, t => t.MaTuyChon).Select(t => new TuyChonKhaoSatKhachDto { MaTuyChon = t.MaTuyChon, NoiDungTuyChon = t.NoiDungTuyChon })
                })
            });
        }
    }
}
