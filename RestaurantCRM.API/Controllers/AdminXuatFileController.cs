using Microsoft.AspNetCore.Mvc;

using RestaurantCRM.API.Helpers;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Services;

namespace RestaurantCRM.API.Controllers
{
    /// <summary>
    /// Xuất bảng dữ liệu đang hiển thị ở App ra Excel / PDF.
    /// Tiền tố "Admin" → ChiNhanVienConvention: chỉ nhân viên đang hoạt động gọi được.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [RequestSizeLimit(30 * 1024 * 1024)]
    public class AdminXuatFileController : ControllerBase
    {
        private readonly IXuatFileService _xuatFile;

        public AdminXuatFileController(IXuatFileService xuatFile)
        {
            _xuatFile = xuatFile;
        }

        // POST: api/AdminXuatFile/excel - Bảng dữ liệu → file .xlsx
        [HttpPost("excel")]
        public IActionResult XuatExcel([FromBody] BangDuLieu bang)
        {
            return this.ToFileResult(_xuatFile.XuatExcel(bang));
        }

        // POST: api/AdminXuatFile/pdf - Bảng dữ liệu → file .pdf
        [HttpPost("pdf")]
        public IActionResult XuatPdf([FromBody] BangDuLieu bang)
        {
            return this.ToFileResult(_xuatFile.XuatPdf(bang));
        }
    }
}
