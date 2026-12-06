using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    /// <summary>
    /// Quản lý phản hồi / góp ý của khách hàng.
    /// CSDL đã bỏ bảng PHAN_HOI: phản hồi của khách chính là DANH_GIA, nhân viên trả lời lưu ở TRA_LOI_DANH_GIA.
    /// Trạng thái xử lý: "Chưa xử lý" / "Đã xử lý" theo cột DANH_GIA.daXuLy.
    /// Gửi trả lời tự chuyển sang Đã xử lý; admin có thể đổi trạng thái bất cứ lúc nào (kể cả chưa trả lời).
    /// Ẩn / hiện trên website là thông tin riêng (DANH_GIA.trangThai). Mỗi phản hồi chỉ trả lời 1 lần.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AdminDanhGiaController : ControllerBase
    {
        private readonly IAdminDanhGiaService _adminDanhGiaService;

        public AdminDanhGiaController(IAdminDanhGiaService adminDanhGiaService)
        {
            _adminDanhGiaService = adminDanhGiaService;
        }

        // GET: api/AdminDanhGia/PhanTichMon - Tổng hợp đánh giá theo món ăn.
        [HttpGet("PhanTichMon")]
        [YeuCauQuyen(MaQuyen.CrmReview, MaQuyen.CrmAnalytics)]
        public async Task<IActionResult> GetPhanTichMon()
        {
            return Ok(await _adminDanhGiaService.PhanTichMonAsync());
        }

        // GET: api/AdminDanhGia?search=&trangThai=&soSao=
        //   trangThai: (bỏ trống) = chỉ phản hồi Hiển thị (giữ như cũ cho Dashboard)
        //              TatCa | ChuaXuLy | DaXuLy | DaAn  (ChuaTraLoi / DaTraLoi giữ để tương thích)
        //   search: tìm theo mã, tên khách hàng, tên món, nội dung
        [HttpGet]
        [YeuCauQuyen(MaQuyen.CrmReview, MaQuyen.CrmAnalytics)]
        public async Task<IActionResult> GetAllDanhGia([FromQuery] string? search, [FromQuery] string? trangThai, [FromQuery] int? soSao)
        {
            return this.ToActionResult(await _adminDanhGiaService.DanhSachAsync(search, trangThai, soSao));
        }

        // POST: api/AdminDanhGia/{id}/Reply - Nhân viên trả lời phản hồi
        [HttpPost("{id}/Reply")]
        [YeuCauQuyen(MaQuyen.CrmReview)]
        public async Task<IActionResult> CreateReply(string id, ReplyRequest request)
        {
            request.NguoiGuiId = User.MaNguoiDung() ?? "";
            return this.ToActionResult(await _adminDanhGiaService.TraLoiAsync(id, request));
        }

        // PUT: api/AdminDanhGia/{id}/Reply/{maTraLoi} - Sửa câu trả lời (dùng khi khách đã sửa đánh giá sau phản hồi).
        // ngayGui = lúc sửa, người trả lời = người sửa; đánh giá chuyển sang "Đã xử lý". Không đổi ngayCapNhat của đánh giá.
        [HttpPut("{id}/Reply/{maTraLoi}")]
        [YeuCauQuyen(MaQuyen.CrmReview)]
        public async Task<IActionResult> UpdateReply(string id, string maTraLoi, ReplyRequest request)
        {
            request.NguoiGuiId = User.MaNguoiDung() ?? "";
            return this.ToActionResult(await _adminDanhGiaService.SuaTraLoiAsync(id, maTraLoi, request));
        }

        // PUT: api/AdminDanhGia/{id}/XuLy - Admin đổi trạng thái xử lý (Chưa xử lý <-> Đã xử lý), không cần trả lời
        [HttpPut("{id}/XuLy")]
        [YeuCauQuyen(MaQuyen.CrmReview)]
        public async Task<IActionResult> CapNhatXuLy(string id, CapNhatXuLyRequest request)
        {
            return this.ToActionResult(await _adminDanhGiaService.CapNhatXuLyAsync(id, request?.DaXuLy));
        }

        public class CapNhatXuLyRequest
        {
            public bool DaXuLy { get; set; }
        }

        // DELETE: api/AdminDanhGia/{id}/Reply/{maTraLoi} - Xóa một câu trả lời gửi nhầm
        [HttpDelete("{id}/Reply/{maTraLoi}")]
        [YeuCauQuyen(MaQuyen.CrmReview)]
        public async Task<IActionResult> DeleteReply(string id, string maTraLoi)
        {
            return this.ToActionResult(await _adminDanhGiaService.XoaTraLoiAsync(id, maTraLoi));
        }

        // PUT: api/AdminDanhGia/{id}/TrangThai - Ẩn / hiện phản hồi trên website
        [HttpPut("{id}/TrangThai")]
        [YeuCauQuyen(MaQuyen.CrmReview)]
        public async Task<IActionResult> UpdateTrangThai(string id, PhanHoiTrangThaiRequest request)
        {
            return this.ToActionResult(await _adminDanhGiaService.CapNhatHienThiAsync(id, request));
        }
    }
}
