using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Models;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>Nghiệp vụ danh mục nguyên vật liệu (AdminNguyenLieuController).</summary>
    public interface INguyenLieuService
    {
        /// <summary>AdminNguyenLieuController.GetNguyenLieus</summary>
        Task<List<NguyenLieu>> DanhSachAsync(string? trangThai);

        /// <summary>AdminNguyenLieuController.GetNguyenLieu</summary>
        Task<KetQua<NguyenLieu>> ChiTietAsync(string id);

        /// <summary>AdminNguyenLieuController.PostNguyenLieu (thành công trả Created, controller dựng CreatedAtAction)</summary>
        Task<KetQua<NguyenLieu>> ThemAsync(NguyenLieuRequest req);

        /// <summary>AdminNguyenLieuController.PutNguyenLieu</summary>
        Task<KetQua<NguyenLieu>> CapNhatAsync(string id, NguyenLieuRequest req);

        /// <summary>AdminNguyenLieuController.DeleteNguyenLieu</summary>
        Task<KetQua<ThongBaoKetQua>> XoaAsync(string id);
    }

    public class NguyenLieuService : INguyenLieuService
    {
        private static readonly string[] TrangThaiHopLe = { "Active", "Inactive" };

        private readonly INguyenLieuRepository _nguyenLieu;
        private readonly IMaChungTuRepository _maChungTu;
        private readonly IUnitOfWork _uow;
        private readonly IKhoService _khoService;

        public NguyenLieuService(INguyenLieuRepository nguyenLieu, IMaChungTuRepository maChungTu, IUnitOfWork uow, IKhoService khoService)
        {
            _khoService = khoService;
            _nguyenLieu = nguyenLieu;
            _maChungTu = maChungTu;
            _uow = uow;
        }

        // GET: api/AdminNguyenLieu - Lấy danh sách tất cả nguyên vật liệu (có lọc theo trạng thái nếu có)
        public async Task<List<NguyenLieu>> DanhSachAsync(string? trangThai)
        {
            return await _nguyenLieu.DanhSachAsync(trangThai);
        }

        // GET: api/AdminNguyenLieu/{id}
        public async Task<KetQua<NguyenLieu>> ChiTietAsync(string id)
        {
            var nl = await _nguyenLieu.LayKhongTheoDoiAsync(id);
            if (nl == null)
            {
                return KetQua.NotFound("Không tìm thấy nguyên vật liệu.");
            }
            return KetQua.Ok(nl);
        }

        // POST: api/AdminNguyenLieu - Thêm nguyên vật liệu mới. Tồn kho luôn bắt đầu từ 0:
        // hàng chỉ vào kho qua phiếu nhập (api/AdminPhieuNhap).
        public async Task<KetQua<NguyenLieu>> ThemAsync(NguyenLieuRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TenNguyenLieu))
            {
                return KetQua.BadRequest("Tên nguyên vật liệu không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(req.DonViTinh))
            {
                return KetQua.BadRequest("Đơn vị tính không được để trống.");
            }
            if ((req.SoLuongTon ?? 0) != 0)
            {
                return KetQua.BadRequest("Nguyên liệu mới luôn có tồn kho 0. Vui lòng lập phiếu nhập để đưa hàng vào kho.");
            }

            double giaNhap = req.GiaNhapGanNhat ?? 0;
            decimal tonToiThieu = req.TonToiThieu ?? 0;

            if (giaNhap < 0)
                return KetQua.BadRequest("Giá nhập không được âm.");
            if (tonToiThieu < 0 || decimal.Round(tonToiThieu, 2) != tonToiThieu)
                return KetQua.BadRequest("Tồn tối thiểu phải >= 0 và tối đa 2 chữ số thập phân.");

            var trangThai = string.IsNullOrWhiteSpace(req.TrangThai) ? "Active" : req.TrangThai.Trim();
            if (!TrangThaiHopLe.Contains(trangThai))
                return KetQua.BadRequest("Trạng thái chỉ nhận 'Active' hoặc 'Inactive'.");

            await using var tx = await _uow.BatDauGiaoDichAsync();
            var maNl = string.IsNullOrWhiteSpace(req.MaNguyenLieu)
                ? await RestaurantCRM.BusinessLogic.Helpers.CodeGenerator.GenerateMaNguyenLieuAsync(_maChungTu)
                : req.MaNguyenLieu.Trim();

            if (await _nguyenLieu.TonTaiMaAsync(maNl))
            {
                await tx.RollbackAsync();
                return KetQua.Conflict("Mã nguyên liệu đã tồn tại.");
            }

            // Giá nhập ở đây chỉ là giá tham khảo để ước tính giá vốn món trước khi có phiếu nhập đầu tiên
            var nl = new NguyenLieu
            {
                MaNguyenLieu = maNl,
                TenNguyenLieu = req.TenNguyenLieu.Trim(),
                DonViTinh = req.DonViTinh.Trim(),
                SoLuongTon = 0,
                GiaNhapGanNhat = giaNhap,
                GiaVonBinhQuan = 0,
                TonToiThieu = tonToiThieu,
                TrangThai = trangThai
            };
            _nguyenLieu.Them(nl);
            try
            {
                await _uow.LuuAsync();
                await tx.CommitAsync();
                return KetQua.Created(nl);
            }
            catch (Exception ex) when (_uow.LaLoiLuuDuLieu(ex))
            {
                await tx.RollbackAsync();
                if (await _nguyenLieu.TonTaiMaAsync(maNl))
                {
                    return KetQua.Conflict("Mã nguyên liệu đã tồn tại.");
                }
                if (ex is LoiLuuDuLieuException loi) loi.NemLaiLoiGoc();
                throw;
            }
        }

        // PUT: api/AdminNguyenLieu/{id} - Sửa thông tin nguyên liệu (KHÔNG sửa tồn kho: tồn chỉ đổi qua sổ kho)
        public async Task<KetQua<NguyenLieu>> CapNhatAsync(string id, NguyenLieuRequest req)
        {
            if (!string.IsNullOrWhiteSpace(req.MaNguyenLieu) && id != req.MaNguyenLieu)
            {
                return KetQua.BadRequest("Mã nguyên liệu không khớp.");
            }

            var existing = await _nguyenLieu.TimAsync(id);
            if (existing == null)
            {
                return KetQua.NotFound("Không tìm thấy nguyên vật liệu.");
            }

            if (req.GiaNhapGanNhat.HasValue && req.GiaNhapGanNhat.Value < 0)
                return KetQua.BadRequest("Giá nhập không được âm.");
            if (req.TonToiThieu.HasValue && (req.TonToiThieu.Value < 0 || decimal.Round(req.TonToiThieu.Value, 2) != req.TonToiThieu.Value))
                return KetQua.BadRequest("Tồn tối thiểu phải >= 0 và tối đa 2 chữ số thập phân.");
            if (!string.IsNullOrWhiteSpace(req.TrangThai) && !TrangThaiHopLe.Contains(req.TrangThai.Trim()))
                return KetQua.BadRequest("Trạng thái chỉ nhận 'Active' hoặc 'Inactive'.");

            // Chỉ gán các cột thông tin; EF chỉ ghi cột đã đổi nên không đụng soLuongTon / giaVonBinhQuan
            if (!string.IsNullOrWhiteSpace(req.TenNguyenLieu))
            {
                existing.TenNguyenLieu = req.TenNguyenLieu.Trim();
            }
            if (!string.IsNullOrWhiteSpace(req.DonViTinh))
            {
                existing.DonViTinh = req.DonViTinh.Trim();
            }
            if (!string.IsNullOrWhiteSpace(req.TrangThai))
            {
                existing.TrangThai = req.TrangThai.Trim();
            }
            if (req.GiaNhapGanNhat.HasValue)
            {
                existing.GiaNhapGanNhat = req.GiaNhapGanNhat.Value;
            }
            if (req.TonToiThieu.HasValue)
            {
                existing.TonToiThieu = req.TonToiThieu.Value;
            }

            await _uow.LuuAsync();

            // Ngừng / dùng lại nguyên liệu làm đổi số suất nấu được: đồng bộ trạng thái các món (Discontinued giữ nguyên)
            if (!string.IsNullOrWhiteSpace(req.TrangThai))
            {
                _khoService.DanhDauNguyenLieuCanDongBo(existing.MaNguyenLieu);
                await _khoService.DongBoSauGiaoDichAsync();
            }
            return KetQua.Ok(existing);
        }

        // DELETE: api/AdminNguyenLieu/{id}
        public async Task<KetQua<ThongBaoKetQua>> XoaAsync(string id)
        {
            var nl = await _nguyenLieu.LayKemLichSuAsync(id);

            if (nl == null)
            {
                return KetQua.NotFound("Không tìm thấy nguyên vật liệu.");
            }

            bool coSoKho = await _nguyenLieu.CoSoKhoAsync(id);
            bool hasHistory = nl.DinhLuong.Any() || nl.ChiTietPhieuNhap.Any() || coSoKho;
            if (hasHistory)
            {
                if (string.Equals(nl.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase))
                {
                    return KetQua.BadRequest("Nguyên liệu này đã ở trạng thái 'Ngừng sử dụng' và có dữ liệu lịch sử liên quan (nhập kho, sổ kho hoặc công thức). Hệ thống bảo lưu toàn bộ dữ liệu lịch sử và không xóa khỏi cơ sở dữ liệu.");
                }

                // Tự động chuyển trạng thái sang Inactive (Ngừng sử dụng).
                // Không gọi Update(nl): lệnh đó ghi đè mọi cột, kể cả tồn kho đọc từ trước (mất cập nhật).
                nl.TrangThai = "Inactive";
                await _uow.LuuAsync();

                // Món dùng nguyên liệu này không nấu được nữa → OutOfStock (Discontinued giữ nguyên)
                _khoService.DanhDauNguyenLieuCanDongBo(nl.MaNguyenLieu);
                await _khoService.DongBoSauGiaoDichAsync();

                return KetQua.Ok(new ThongBaoKetQua { Message = "Nguyên liệu đã có lịch sử nhập kho hoặc đang nằm trong công thức món ăn. Hệ thống đã tự động chuyển sang trạng thái 'Ngừng sử dụng' để bảo toàn dữ liệu tồn kho. Các món dùng nguyên liệu này sẽ tạm ngừng phục vụ." });
            }

            // Nếu chưa từng phát sinh dữ liệu: Xóa vĩnh viễn
            _nguyenLieu.Xoa(nl);
            await _uow.LuuAsync();
            return KetQua.Ok(new ThongBaoKetQua { Message = "Đã xóa vĩnh viễn nguyên liệu khỏi hệ thống." });
        }
    }
}
