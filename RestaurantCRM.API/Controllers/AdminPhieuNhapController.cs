using RestaurantCRM.Shared;
using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [YeuCauQuyen(MaQuyen.ImportView)]
    // Phiếu nhập: chỉ lập và xem. Lập phiếu là cộng kho; phiếu không sửa / hủy được.
    // Nhập sai thì điều chỉnh tồn bằng kiểm kê (api/AdminKho/KiemKe).
    public class AdminPhieuNhapController : ControllerBase
    {
        private readonly IPhieuNhapService _phieuNhapService;

        public AdminPhieuNhapController(IPhieuNhapService phieuNhapService)
        {
            _phieuNhapService = phieuNhapService;
        }

        // GET: api/AdminPhieuNhap - Lấy danh sách phiếu nhập (chỉ đọc)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _phieuNhapService.DanhSachAsync());
        }

        // GET: api/AdminPhieuNhap/{id} - Lấy chi tiết phiếu nhập
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            return this.ToActionResult(await _phieuNhapService.ChiTietAsync(id));
        }

        // POST: api/AdminPhieuNhap - Lập phiếu nhập và cộng tồn kho nguyên liệu (qua sổ kho)
        [HttpPost]
        public async Task<IActionResult> Create(PhieuNhapCreateRequest request)
        {
            // Bỏ qua MaNhanVien từ body, luôn lấy đúng nhân viên đang đăng nhập từ JWT
            request.MaNhanVien = User.MaNguoiDung();
            var kq = await _phieuNhapService.LapPhieuAsync(request);
            if (kq.Loai == KetQuaLoai.Created)
            {
                return CreatedAtAction(nameof(GetById), new { id = kq.DuLieu!.MaPhieuNhap }, kq.DuLieu);
            }
            return this.ToActionResult(kq);
        }
    }
}
