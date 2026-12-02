using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    /// <summary>
    /// Quản trị khảo sát: khảo sát, câu hỏi, tùy chọn, mở/đóng, thống kê.
    /// Giá trị lưu trong CSDL phải khớp ràng buộc CHECK của script Database/RestaurantCRM.sql:
    ///   KHAO_SAT.trangThai         : 'Draft' | 'Open' | 'Closed'
    ///   CAU_HOI_KHAO_SAT.loaiCauHoi : 'Option' (trắc nghiệm) | 'Text' (tự luận)
    /// API vẫn nhận các tên cũ ('Active', 'TracNghiem', 'TuLuan') và tự quy đổi.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AdminKhaoSatController : ControllerBase
    {
        public const string Nhap = AdminKhaoSatService.Nhap;
        public const string DangMo = AdminKhaoSatService.DangMo;
        public const string DaDong = AdminKhaoSatService.DaDong;
        public const string TracNghiem = AdminKhaoSatService.TracNghiem;
        public const string TuLuan = AdminKhaoSatService.TuLuan;

        private readonly IAdminKhaoSatService _adminKhaoSatService;

        public AdminKhaoSatController(IAdminKhaoSatService adminKhaoSatService)
        {
            _adminKhaoSatService = adminKhaoSatService;
        }

        // ── KHẢO SÁT ─────────────────────────────────────────────────────────

        // GET: api/AdminKhaoSat?search=&trangThai= - Danh sách khảo sát
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? trangThai)
        {
            return this.ToActionResult(await _adminKhaoSatService.DanhSachAsync(search, trangThai));
        }

        // GET: api/AdminKhaoSat/{id} - Chi tiết khảo sát kèm câu hỏi và tùy chọn (dùng cho sửa và xem trước)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            return this.ToActionResult(await _adminKhaoSatService.ChiTietAsync(id));
        }

        // POST: api/AdminKhaoSat - Tạo khảo sát mới (trạng thái Nháp), có thể kèm danh sách câu hỏi
        [HttpPost]
        public async Task<IActionResult> Create(KhaoSatCreateRequest request)
        {
            var kq = await _adminKhaoSatService.TaoAsync(request);
            if (kq.Loai == KetQuaLoai.Created)
            {
                return CreatedAtAction(nameof(GetById), new { id = kq.DuLieu!.MaKhaoSat }, kq.DuLieu);
            }
            return this.ToActionResult(kq);
        }

        // PUT: api/AdminKhaoSat/{id} - Cập nhật tiêu đề khảo sát
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] KhaoSatUpdateRequest request)
        {
            return this.ToActionResult(await _adminKhaoSatService.CapNhatAsync(id, request));
        }

        // PUT: api/AdminKhaoSat/{id}/status - Mở / đóng / chuyển về nháp. Body: "Open" | "Closed" | "Draft"
        [HttpPut("{id}/status")]
        public async Task<IActionResult> ChangeStatus(string id, [FromBody] string status)
        {
            return this.ToActionResult(await _adminKhaoSatService.DoiTrangThaiAsync(id, status));
        }

        // DELETE: api/AdminKhaoSat/{id} - Xóa khảo sát (tự động đóng nếu đã có phiếu trả lời, hoặc xóa vĩnh viễn nếu chưa có)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            return this.ToActionResult(await _adminKhaoSatService.XoaAsync(id));
        }

        // ── CÂU HỎI ──────────────────────────────────────────────────────────

        // POST: api/AdminKhaoSat/{id}/CauHoi - Thêm câu hỏi vào khảo sát
        [HttpPost("{id}/CauHoi")]
        public async Task<IActionResult> AddCauHoi(string id, [FromBody] CauHoiUpsertRequest request)
        {
            return this.ToActionResult(await _adminKhaoSatService.ThemCauHoiAsync(id, request));
        }

        // PUT: api/AdminKhaoSat/{id}/CauHoi/{cauHoiId} - Sửa câu hỏi (nội dung, loại, chọn nhiều, danh sách tùy chọn)
        [HttpPut("{id}/CauHoi/{cauHoiId}")]
        public async Task<IActionResult> UpdateCauHoi(string id, string cauHoiId, [FromBody] CauHoiUpsertRequest request)
        {
            return this.ToActionResult(await _adminKhaoSatService.SuaCauHoiAsync(id, cauHoiId, request));
        }

        // DELETE: api/AdminKhaoSat/{id}/CauHoi/{cauHoiId} - Xóa câu hỏi
        [HttpDelete("{id}/CauHoi/{cauHoiId}")]
        public async Task<IActionResult> DeleteCauHoi(string id, string cauHoiId)
        {
            return this.ToActionResult(await _adminKhaoSatService.XoaCauHoiAsync(id, cauHoiId));
        }

        // ── TÙY CHỌN CÂU HỎI ────────────────────────────────────────────────

        // PUT: api/AdminKhaoSat/{id}/CauHoi/{cauHoiId}/TuyChon/{tuyChonId} - Sửa chữ của tùy chọn
        [HttpPut("{id}/CauHoi/{cauHoiId}/TuyChon/{tuyChonId}")]
        public async Task<IActionResult> UpdateTuyChon(string id, string cauHoiId, string tuyChonId, [FromBody] TuyChonUpsertRequest request)
        {
            return this.ToActionResult(await _adminKhaoSatService.SuaTuyChonAsync(id, cauHoiId, tuyChonId, request));
        }

        // ── HỒ SƠ SỞ THÍCH ──────────────────────────────────────────────────

        // GET: api/AdminKhaoSat/SoThich - Mã bộ hồ sơ sở thích (404 nếu chưa tạo)
        [HttpGet("SoThich")]
        public async Task<IActionResult> GetBoSoThich()
        {
            return this.ToActionResult(await _adminKhaoSatService.LayBoSoThichAsync());
        }

        // POST: api/AdminKhaoSat/SoThich - Tạo bộ hồ sơ sở thích nếu chưa có (R1). Có rồi thì trả bộ hiện có.
        [HttpPost("SoThich")]
        public async Task<IActionResult> CreateBoSoThich([FromQuery] string? maNhanVien)
        {
            return this.ToActionResult(await _adminKhaoSatService.TaoBoSoThichAsync(maNhanVien));
        }

        // GET: api/AdminKhaoSat/SoThich/KhachHang - Đáp án mà từng khách đã khai báo (dùng cho lọc đối tượng, phân tích)
        [HttpGet("SoThich/KhachHang")]
        public async Task<IActionResult> GetSoThichKhachHang()
        {
            return Ok(await _adminKhaoSatService.SoThichKhachHangAsync());
        }

        // ── ĐỐI TƯỢNG KHẢO SÁT ──────────────────────────────────────────────
        // Không có dòng DOI_TUONG_KHAO_SAT nào = khảo sát công khai cho tất cả khách hàng.

        // GET: api/AdminKhaoSat/{id}/DoiTuong - Danh sách khách hàng được mời
        [HttpGet("{id}/DoiTuong")]
        public async Task<IActionResult> GetDoiTuong(string id)
        {
            return this.ToActionResult(await _adminKhaoSatService.DoiTuongAsync(id));
        }

        // GET: api/AdminKhaoSat/{id}/NguoiDaTraLoi - Mã các khách đã nộp phiếu (lấy từ PHIEU_TRA_LOI, kể cả khi khảo sát công khai)
        [HttpGet("{id}/NguoiDaTraLoi")]
        public async Task<IActionResult> GetNguoiDaTraLoi(string id)
        {
            return this.ToActionResult(await _adminKhaoSatService.NguoiDaTraLoiAsync(id));
        }

        // PUT: api/AdminKhaoSat/{id}/DoiTuong - Thay toàn bộ danh sách đối tượng. Danh sách rỗng = tất cả khách hàng.
        [HttpPut("{id}/DoiTuong")]
        public async Task<IActionResult> SetDoiTuong(string id, [FromBody] DoiTuongUpdateRequest request)
        {
            return this.ToActionResult(await _adminKhaoSatService.DatDoiTuongAsync(id, request));
        }

        // ── THỐNG KÊ ─────────────────────────────────────────────────────────

        // GET: api/AdminKhaoSat/{id}/results - Thống kê: số phiếu, số lượt chọn + tỷ lệ từng tùy chọn, câu trả lời tự luận
        [HttpGet("{id}/results")]
        public async Task<IActionResult> GetResults(string id)
        {
            return this.ToActionResult(await _adminKhaoSatService.KetQuaAsync(id));
        }
    }
}
