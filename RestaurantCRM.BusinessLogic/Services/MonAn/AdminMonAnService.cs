using Microsoft.EntityFrameworkCore;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Nghiệp vụ quản trị món ăn + định lượng (AdminMonAnController).</summary>
    public interface IAdminMonAnService
    {
        /// <summary>AdminMonAnController.GetMonAns</summary>
        Task<List<MonAnQuanTriDto>> DanhSachAsync();

        /// <summary>AdminMonAnController.GetMonAn</summary>
        Task<KetQua<MonAnQuanTriDto>> ChiTietAsync(string id);

        /// <summary>AdminMonAnController.PostMonAn (thành công trả Created, controller dựng CreatedAtAction)</summary>
        Task<KetQua<ThemMonAnKetQua>> ThemAsync(TaoMonAnRequest request);

        /// <summary>AdminMonAnController.PutMonAn</summary>
        Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, CapNhatMonAnRequest request);

        /// <summary>AdminMonAnController.DeleteMonAn</summary>
        Task<KetQua<ThongBaoKetQua>> XoaAsync(string id);
    }

    public class AdminMonAnService : IAdminMonAnService
    {
        private readonly IRestaurantService _service;

        public AdminMonAnService(IRestaurantService service)
        {
            _service = service;
        }

        // GET: api/AdminMonAn - Lấy danh sách món ăn kèm định lượng, giá vốn ước tính và số suất khả dụng
        public async Task<List<MonAnQuanTriDto>> DanhSachAsync()
        {
            var dsMonAn = await _service.Query<MonAn>().OrderByDescending(m => m.MaMon)
                .Include(m => m.MaLoaiMonNavigation)
                .Include(m => m.DinhLuong)
                    .ThenInclude(dl => dl.MaNguyenLieuNavigation)
                .AsNoTracking()
                .ToListAsync();

            var result = dsMonAn.Select(m =>
            {
                var dinhLuongList = m.DinhLuong.Select(dl => new DinhLuongDetailDto
                {
                    MaDinhLuong = dl.MaDinhLuong,
                    MaNguyenLieu = dl.MaNguyenLieu,
                    TenNguyenLieu = dl.MaNguyenLieuNavigation?.TenNguyenLieu ?? "",
                    DonViTinh = dl.MaNguyenLieuNavigation?.DonViTinh ?? "",
                    SoLuongCan = dl.SoLuongCan,
                    SoLuongTon = dl.MaNguyenLieuNavigation?.SoLuongTon ?? 0,
                    TrangThai = dl.MaNguyenLieuNavigation?.TrangThai ?? "Active",
                    GiaNhapGanNhat = dl.MaNguyenLieuNavigation?.GiaNhapGanNhat ?? 0,
                    GiaVonBinhQuan = KhoService.GiaVonNguyenLieu(dl.MaNguyenLieuNavigation)
                }).ToList();

                // Tính giá vốn ước tính = SUM(soLuongCan * giá vốn bình quân)
                double giaVonUocTinh = dinhLuongList.Sum(dl => dl.ThanhTienGiaVon);

                // Tính số suất có thể phục vụ từ tồn kho nguyên liệu hiện có: Min(Floor(TonKho / SoLuongCan)); nếu có nguyên liệu Inactive/null => 0
                int soSuatKhaDung = KhoService.TinhSoSuatKhaDung(m.DinhLuong);

                return new MonAnQuanTriDto
                {
                    MaMon = m.MaMon,
                    TenMon = m.TenMon,
                    MaLoaiMon = m.MaLoaiMon,
                    TenLoaiMon = m.MaLoaiMonNavigation?.TenLoaiMon,
                    DonGia = m.DonGia,
                    MoTa = m.MoTa,
                    DuongDanAnh = m.DuongDanAnh,
                    TrangThai = m.TrangThai,
                    GiaVonUocTinh = giaVonUocTinh,
                    SoLuong = soSuatKhaDung,
                    DinhLuong = dinhLuongList
                };
            }).ToList();

            return result;
        }

        // GET: api/AdminMonAn/{id} - Xem chi tiết 1 món ăn cùng công thức định lượng (BOM)
        public async Task<KetQua<MonAnQuanTriDto>> ChiTietAsync(string id)
        {
            var monAn = await _service.Query<MonAn>()
                .Include(m => m.MaLoaiMonNavigation)
                .Include(m => m.DinhLuong)
                    .ThenInclude(dl => dl.MaNguyenLieuNavigation)
                .FirstOrDefaultAsync(m => m.MaMon == id);

            if (monAn == null)
            {
                return KetQua.NotFound("Không tìm thấy món ăn.");
            }

            var dinhLuongList = monAn.DinhLuong.Select(dl => new DinhLuongDetailDto
            {
                MaDinhLuong = dl.MaDinhLuong,
                MaNguyenLieu = dl.MaNguyenLieu,
                TenNguyenLieu = dl.MaNguyenLieuNavigation?.TenNguyenLieu ?? "",
                DonViTinh = dl.MaNguyenLieuNavigation?.DonViTinh ?? "",
                SoLuongCan = dl.SoLuongCan,
                SoLuongTon = dl.MaNguyenLieuNavigation?.SoLuongTon ?? 0,
                TrangThai = dl.MaNguyenLieuNavigation?.TrangThai ?? "Active",
                GiaNhapGanNhat = dl.MaNguyenLieuNavigation?.GiaNhapGanNhat ?? 0,
                GiaVonBinhQuan = KhoService.GiaVonNguyenLieu(dl.MaNguyenLieuNavigation)
            }).ToList();

            double giaVonUocTinh = dinhLuongList.Sum(dl => dl.ThanhTienGiaVon);

            int soSuatKhaDung = KhoService.TinhSoSuatKhaDung(monAn.DinhLuong);

            return KetQua.Ok(new MonAnQuanTriDto
            {
                MaMon = monAn.MaMon,
                TenMon = monAn.TenMon,
                MaLoaiMon = monAn.MaLoaiMon,
                TenLoaiMon = monAn.MaLoaiMonNavigation?.TenLoaiMon,
                DonGia = monAn.DonGia,
                MoTa = monAn.MoTa,
                DuongDanAnh = monAn.DuongDanAnh,
                TrangThai = monAn.TrangThai,
                GiaVonUocTinh = giaVonUocTinh,
                SoLuong = soSuatKhaDung,
                DinhLuong = dinhLuongList
            });
        }

        // POST: api/AdminMonAn - Thêm món ăn mới kèm bảng định lượng (Database Transaction)
        public async Task<KetQua<ThemMonAnKetQua>> ThemAsync(TaoMonAnRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.TenMon))
            {
                return KetQua.BadRequest("Tên món ăn không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(request.MaLoaiMon))
            {
                return KetQua.BadRequest("Vui lòng chọn loại món ăn.");
            }

            if (request.DonGia < 0)
            {
                return KetQua.BadRequest("Đơn giá món ăn không hợp lệ.");
            }

            // RÀNG BUỘC BẮT BUỘC: Món ăn phải có ít nhất 1 định lượng nguyên liệu hợp lệ
            var loiDinhLuong = await KiemTraDinhLuongAsync(request.DinhLuong);
            if (loiDinhLuong != null)
            {
                return KetQua.BadRequest(loiDinhLuong);
            }

            // 1. Kiểm tra trùng tên món ăn (100%, không phân biệt hoa thường)
            var tenMonNorm = request.TenMon.Trim();
            var duplicateName = await _service.Query<MonAn>()
                .AnyAsync(m => m.TenMon.Trim().ToLower() == tenMonNorm.ToLower());
            if (duplicateName)
            {
                return KetQua.BadRequest("món đã có, vui lòng nhập tên mới");
            }

            // 2. RÀNG BUỘC: Công thức món ăn phải có sự khác biệt giữa các món
            bool isDuplicateRecipe = await TrungCongThucAsync(request.DinhLuong, null);

            if (isDuplicateRecipe)
            {
                return KetQua.BadRequest("công thức đã tồn tại trong món khác, vui lòng chọn công thức khác");
            }

            // Mở Database Transaction để đảm bảo tính toàn vẹn
            using var transaction = await _service.BeginTransactionAsync();
            try
            {
                // 1. Tạo Món ăn mới (mã tự sinh dạng MA001, MA002...)
                var maMon = await RestaurantCRM.BusinessLogic.Helpers.CodeGenerator.GenerateMaMonAnAsync(_service);

                string trangThai = string.IsNullOrWhiteSpace(request.TrangThai) ? "InStock" : ChuanHoaTrangThaiMon(request.TrangThai);

                var monAn = new MonAn
                {
                    MaMon = maMon,
                    TenMon = request.TenMon.Trim(),
                    MaLoaiMon = request.MaLoaiMon,
                    DonGia = request.DonGia,
                    MoTa = request.MoTa,
                    DuongDanAnh = request.DuongDanAnh,
                    TrangThai = trangThai
                };

                _service.Add(monAn);
                await _service.SaveChangesAsync();

                // 2. Thêm các bản ghi Định lượng
                foreach (var item in request.DinhLuong)
                {
                    var maDl = await RestaurantCRM.BusinessLogic.Helpers.CodeGenerator.GenerateMaDinhLuongAsync(_service);
                    var dinhLuong = new DinhLuong
                    {
                        MaDinhLuong = maDl,
                        MaMon = maMon,
                        MaNguyenLieu = item.MaNguyenLieu,
                        SoLuongCan = item.SoLuongCan
                    };
                    _service.Add(dinhLuong);
                    await _service.SaveChangesAsync(); // Lưu từng dòng để đảm bảo sinh mã duy nhất
                }

                // 3. Món mới đang bán: tự thêm vào đáp án câu "Món yêu thích" của hồ sơ sở thích
                await RestaurantCRM.BusinessLogic.Services.SoThichService.DongBoMonVaoCauYeuThichAsync(_service, monAn);
                await _service.SaveChangesAsync();

                await transaction.CommitAsync();

                return KetQua.Created(new ThemMonAnKetQua
                {
                    Message = "Thêm món ăn và công thức định lượng thành công.",
                    MaMon = maMon,
                    TenMon = monAn.TenMon
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return KetQua.LoiHeThong($"Lỗi hệ thống khi lưu món ăn: {ex.Message}");
            }
        }

        // PUT: api/AdminMonAn/{id} - Sửa món ăn & cập nhật công thức định lượng (Database Transaction)
        public async Task<KetQua<ThongBaoKetQua>> CapNhatAsync(string id, CapNhatMonAnRequest request)
        {
            var monAn = await _service.Query<MonAn>()
                .Include(m => m.DinhLuong)
                .FirstOrDefaultAsync(m => m.MaMon == id);

            if (monAn == null)
            {
                return KetQua.NotFound("Không tìm thấy món ăn để cập nhật.");
            }

            if (string.IsNullOrWhiteSpace(request.TenMon))
            {
                return KetQua.BadRequest("Tên món ăn không được để trống.");
            }

            if (request.DonGia < 0)
            {
                return KetQua.BadRequest("Đơn giá không hợp lệ.");
            }

            // Nếu người dùng gửi kèm danh sách định lượng mới: phải có ít nhất 1 dòng, cùng quy tắc như khi thêm món
            if (request.DinhLuong != null)
            {
                var loiDinhLuong = await KiemTraDinhLuongAsync(request.DinhLuong, monAn.DinhLuong.Select(d => d.MaNguyenLieu));
                if (loiDinhLuong != null)
                {
                    return KetQua.BadRequest(loiDinhLuong);
                }
            }

            // 1. Kiểm tra trùng tên món ăn (100%, không phân biệt hoa thường)
            var tenMonNormPut = request.TenMon.Trim();
            var duplicateNamePut = await _service.Query<MonAn>()
                .AnyAsync(m => m.MaMon != id && m.TenMon.Trim().ToLower() == tenMonNormPut.ToLower());
            if (duplicateNamePut)
            {
                return KetQua.BadRequest("món đã có, vui lòng nhập tên mới");
            }

            // 2. RÀNG BUỘC: Công thức món ăn phải có sự khác biệt giữa các món (khi client cập nhật định lượng)
            if (request.DinhLuong != null && request.DinhLuong.Any())
            {
                bool isDuplicateRecipePut = await TrungCongThucAsync(request.DinhLuong, id);

                if (isDuplicateRecipePut)
                {
                    return KetQua.BadRequest("công thức đã tồn tại trong món khác, vui lòng chọn công thức khác");
                }
            }

            using var transaction = await _service.BeginTransactionAsync();
            try
            {
                // 1. Cập nhật thông tin cơ bản món ăn
                monAn.TenMon = request.TenMon.Trim();
                monAn.DonGia = request.DonGia;
                if (!string.IsNullOrWhiteSpace(request.MaLoaiMon))
                {
                    monAn.MaLoaiMon = request.MaLoaiMon;
                }
                if (request.DuongDanAnh != null)
                {
                    monAn.DuongDanAnh = request.DuongDanAnh;
                }
                if (request.MoTa != null)
                {
                    monAn.MoTa = request.MoTa;
                }

                if (!string.IsNullOrWhiteSpace(request.TrangThai))
                {
                    monAn.TrangThai = ChuanHoaTrangThaiMon(request.TrangThai);
                }

                // 2. Cập nhật danh sách định lượng (nếu client gửi danh sách mới; đã kiểm tra ở trên).
                //    Đơn đã bán trước đó không bị ảnh hưởng: hoàn kho dựa vào sổ kho, không dựa vào định lượng hiện tại.
                if (request.DinhLuong != null && request.DinhLuong.Any())
                {
                    // Xóa các dòng định lượng cũ
                    _service.RemoveRange(monAn.DinhLuong);
                    await _service.SaveChangesAsync();

                    // Thêm lại các dòng định lượng mới
                    foreach (var item in request.DinhLuong)
                    {
                        var maDl = await RestaurantCRM.BusinessLogic.Helpers.CodeGenerator.GenerateMaDinhLuongAsync(_service);
                        _service.Add(new DinhLuong
                        {
                            MaDinhLuong = maDl,
                            MaMon = id,
                            MaNguyenLieu = item.MaNguyenLieu.Trim(),
                            SoLuongCan = item.SoLuongCan
                        });
                        await _service.SaveChangesAsync();
                    }
                }

                // 3. Đồng bộ câu "Món yêu thích": đổi tên đáp án theo tên món; món bán lại mà chưa có đáp án thì thêm
                await RestaurantCRM.BusinessLogic.Services.SoThichService.DongBoMonVaoCauYeuThichAsync(_service, monAn);

                await _service.SaveChangesAsync();
                await transaction.CommitAsync();

                return KetQua.Ok(new ThongBaoKetQua { Message = "Cập nhật món ăn và định lượng thành công." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return KetQua.LoiHeThong($"Lỗi khi cập nhật món ăn: {ex.Message}");
            }
        }

        // DELETE: api/AdminMonAn/{id} - Xóa món ăn (kiểm tra ràng buộc đơn hàng/đánh giá/khuyến mãi)
        public async Task<KetQua<ThongBaoKetQua>> XoaAsync(string id)
        {
            var monAn = await _service.Query<MonAn>()
                .Include(m => m.ChiTietHoaDon)
                .Include(m => m.DanhGia)
                .Include(m => m.KmTheoSp)
                .Include(m => m.DinhLuong)
                .Include(m => m.TuyChonCauHoi)
                    .ThenInclude(t => t.CauTraLoi)
                .FirstOrDefaultAsync(m => m.MaMon == id);

            if (monAn == null)
            {
                return KetQua.NotFound("Không tìm thấy món ăn để xóa.");
            }

            using var transaction = await _service.BeginTransactionAsync();
            try
            {
                // Đáp án "Món yêu thích" tự tạo khi khách ♥ mà chưa ai chọn (khách đã bỏ ♥): dọn trước, không tính là lịch sử
                var dapAnKhongDung = monAn.TuyChonCauHoi.Where(t => !t.CauTraLoi.Any()).ToList();
                if (dapAnKhongDung.Any())
                {
                    _service.RemoveRange(dapAnKhongDung);
                }

                // Đáp án "Món yêu thích" đã có khách chọn (FK TUY_CHON_CAU_HOI.maMon) vẫn là dữ liệu lịch sử
                bool hasHistory = monAn.ChiTietHoaDon.Any() || monAn.DanhGia.Any() || monAn.KmTheoSp.Any()
                                  || monAn.TuyChonCauHoi.Any(t => t.CauTraLoi.Any());
                if (hasHistory)
                {
                    if (monAn.TrangThai == "Discontinued")
                    {
                        await _service.SaveChangesAsync();
                        await transaction.CommitAsync();
                        return KetQua.BadRequest("Món ăn này đã ở trạng thái 'Ngừng kinh doanh' và có dữ liệu lịch sử liên quan (hóa đơn bán/đánh giá/món yêu thích của khách). Hệ thống bảo lưu toàn bộ dữ liệu lịch sử và không xóa khỏi cơ sở dữ liệu.");
                    }

                    // Tự động chuyển sang trạng thái Ngừng kinh doanh
                    monAn.TrangThai = "Discontinued";
                    _service.Update(monAn);
                    await _service.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return KetQua.Ok(new ThongBaoKetQua { Message = "Món ăn đã phát sinh dữ liệu lịch sử (hóa đơn bán hàng/đánh giá/món yêu thích của khách). Hệ thống đã tự động chuyển món sang trạng thái 'Ngừng kinh doanh' để bảo toàn dữ liệu." });
                }

                // Nếu chưa từng phát sinh dữ liệu: xóa định lượng và xóa vĩnh viễn món ăn
                if (monAn.DinhLuong.Any())
                {
                    _service.RemoveRange(monAn.DinhLuong);
                }
                _service.Remove(monAn);
                await _service.SaveChangesAsync();
                await transaction.CommitAsync();

                return KetQua.Ok(new ThongBaoKetQua { Message = "Đã xóa vĩnh viễn món ăn khỏi hệ thống." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return KetQua.LoiHeThong($"Lỗi khi xóa món ăn: {ex.Message}");
            }
        }

        /// <summary>
        /// Kiểm tra công thức định lượng (dùng chung cho thêm và sửa món): ít nhất 1 dòng, có mã nguyên liệu,
        /// không trùng nguyên liệu, số lượng cần &gt; 0 và tối đa 2 chữ số thập phân, nguyên liệu tồn tại và đang sử dụng.
        /// Trả về thông báo lỗi đầu tiên, hoặc null nếu hợp lệ.
        /// </summary>
        /// <param name="nguyenLieuDangCo">Khi sửa món: nguyên liệu đã có trong công thức hiện tại được giữ lại kể cả khi đã ngừng
        /// (để vẫn sửa được giá / chuyển món sang ngừng kinh doanh). Món dùng nguyên liệu ngừng vẫn không bán được.</param>
        private async Task<string?> KiemTraDinhLuongAsync(List<DinhLuongItemRequest>? dinhLuong, IEnumerable<string>? nguyenLieuDangCo = null)
        {
            var dangCo = new HashSet<string>(nguyenLieuDangCo ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
            if (dinhLuong == null || !dinhLuong.Any())
                return "Món ăn bắt buộc phải có ít nhất 1 nguyên vật liệu định lượng.";

            if (dinhLuong.Any(d => string.IsNullOrWhiteSpace(d.MaNguyenLieu)))
                return "Có dòng định lượng chưa chọn nguyên liệu.";

            var trung = dinhLuong
                .GroupBy(d => d.MaNguyenLieu.Trim(), StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(g => g.Count() > 1);
            if (trung != null)
                return $"Nguyên liệu '{trung.Key}' bị khai báo nhiều lần trong công thức, vui lòng gộp lại thành 1 dòng.";

            foreach (var item in dinhLuong)
            {
                if (item.SoLuongCan <= 0)
                    return $"Số lượng tiêu hao cho nguyên liệu '{item.MaNguyenLieu}' phải lớn hơn 0.";
                if (decimal.Round(item.SoLuongCan, 2) != item.SoLuongCan)
                    return $"Số lượng tiêu hao cho nguyên liệu '{item.MaNguyenLieu}' chỉ được tối đa 2 chữ số thập phân.";
            }

            var dsMaNl = dinhLuong.Select(d => d.MaNguyenLieu.Trim()).ToList();
            var dsNl = await _service.Query<NguyenLieu>().AsNoTracking()
                .Where(nl => dsMaNl.Contains(nl.MaNguyenLieu))
                .Select(nl => new { nl.MaNguyenLieu, nl.TenNguyenLieu, nl.TrangThai })
                .ToListAsync();

            foreach (var ma in dsMaNl)
            {
                var nl = dsNl.FirstOrDefault(x => string.Equals(x.MaNguyenLieu, ma, StringComparison.OrdinalIgnoreCase));
                if (nl == null)
                    return $"Danh sách định lượng chứa mã nguyên liệu '{ma}' không tồn tại trong hệ thống.";
                if (string.Equals(nl.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase) && !dangCo.Contains(nl.MaNguyenLieu))
                    return $"Nguyên liệu '{nl.TenNguyenLieu}' đã ngừng sử dụng, không đưa vào công thức được.";
            }
            return null;
        }

        /// <summary>Quy đổi trạng thái gửi lên về giá trị CSDL: Discontinued (cả "Inactive") / OutOfStock / InStock.</summary>
        private static string ChuanHoaTrangThaiMon(string trangThai) =>
            (trangThai == "Discontinued" || trangThai == "Inactive")
                ? "Discontinued"
                : (trangThai == "OutOfStock" ? "OutOfStock" : "InStock");

        /// <summary>
        /// Công thức (gộp theo mã nguyên liệu) trùng 100% với một món khác đã có định lượng.
        /// <paramref name="boQuaMaMon"/>: món đang sửa (không so với chính nó); null khi thêm mới.
        /// </summary>
        private async Task<bool> TrungCongThucAsync(List<DinhLuongItemRequest> dinhLuong, string? boQuaMaMon)
        {
            var currentRecipe = dinhLuong
                .GroupBy(d => d.MaNguyenLieu.Trim())
                .Select(g => new { MaNguyenLieu = g.Key, SoLuongCan = g.Sum(x => x.SoLuongCan) })
                .ToList();

            var otherDishes = await _service.Query<MonAn>()
                .Where(m => boQuaMaMon == null || m.MaMon != boQuaMaMon)
                .Include(m => m.DinhLuong)
                .AsNoTracking()
                .ToListAsync();

            return otherDishes.Any(m =>
            {
                if (m.DinhLuong == null || !m.DinhLuong.Any()) return false;
                var otherRecipe = m.DinhLuong
                    .GroupBy(d => d.MaNguyenLieu.Trim())
                    .Select(g => new { MaNguyenLieu = g.Key, SoLuongCan = g.Sum(x => x.SoLuongCan) })
                    .ToList();

                if (otherRecipe.Count != currentRecipe.Count) return false;

                return currentRecipe.All(cur => otherRecipe.Any(oth =>
                    string.Equals(oth.MaNguyenLieu, cur.MaNguyenLieu, StringComparison.OrdinalIgnoreCase) &&
                    oth.SoLuongCan == cur.SoLuongCan));
            });
        }
    }
}
