using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RestaurantCRM.App.Models.KhachHang;

namespace RestaurantCRM.App.Services
{
    /// <summary>Gọi API quản lý khách hàng (AdminKhachHangController).</summary>
    public class KhachHangService : ApiService
    {
        private const string Base = "api/AdminKhachHang";

        /// <param name="search">Tìm theo mã, tên, số điện thoại, email.</param>
        /// <param name="trangThai">"Active" / "Locked" hoặc null để lấy tất cả.</param>
        public Task<List<KhachHangDto>> GetAllAsync(string search = null, string trangThai = null)
        {
            string url = Base;
            var q = new List<string>();
            if (!string.IsNullOrWhiteSpace(search)) q.Add("search=" + Uri.EscapeDataString(search.Trim()));
            if (!string.IsNullOrWhiteSpace(trangThai)) q.Add("trangThai=" + Uri.EscapeDataString(trangThai));
            if (q.Count > 0) url += "?" + string.Join("&", q);
            return GetListAsync(url);
        }

        private async Task<List<KhachHangDto>> GetListAsync(string url)
        {
            return await GetAsync<List<KhachHangDto>>(url) ?? new List<KhachHangDto>();
        }

        /// <summary>Tra khách theo đúng số điện thoại – chỉ trả mã + họ tên (quyền ORDER_CREATE hoặc CRM_CUSTOMER).</summary>
        public Task<KhachHangTraCuuDto> TraCuuTheoSdtAsync(string sdt)
        {
            return GetAsync<KhachHangTraCuuDto>(Base + "/TraCuuSdt?sdt=" + Uri.EscapeDataString((sdt ?? "").Trim()));
        }

        /// <summary>Danh sách nhẹ khách hàng Active cho popup nút "..." ở form tạo đơn (quyền ORDER_CREATE hoặc CRM_CUSTOMER).</summary>
        public async Task<List<KhachHangTraCuuItemDto>> TraCuuNhanhAsync(string search = null)
        {
            string url = Base + "/TraCuu";
            if (!string.IsNullOrWhiteSpace(search))
                url += "?search=" + Uri.EscapeDataString(search.Trim());
            return await GetAsync<List<KhachHangTraCuuItemDto>>(url) ?? new List<KhachHangTraCuuItemDto>();
        }

        public Task<KhachHangChiTietDto> GetByIdAsync(string maKhachHang)
        {
            return GetAsync<KhachHangChiTietDto>(Base + "/" + Uri.EscapeDataString(maKhachHang));
        }

        /// <summary>Sở thích khách tự khai báo, nhóm theo câu hỏi (câu dị ứng đứng đầu).</summary>
        public Task<RestaurantCRM.App.Models.KhaoSat.SoThichCuaKhachDto> GetSoThichAsync(string maKhachHang)
        {
            return GetAsync<RestaurantCRM.App.Models.KhaoSat.SoThichCuaKhachDto>(Base + "/" + Uri.EscapeDataString(maKhachHang) + "/SoThich");
        }

        public Task<ApiResult> CreateAsync(KhachHangRequest req)
        {
            return PostAsync(Base, req, "Thêm khách hàng thành công.");
        }

        public Task<ApiResult> UpdateAsync(string maKhachHang, KhachHangRequest req)
        {
            return PutAsync(Base + "/" + Uri.EscapeDataString(maKhachHang), req, "Cập nhật khách hàng thành công.");
        }

        /// <param name="khoa">true = khóa tài khoản, false = mở khóa.</param>
        public Task<ApiResult> SetLockedAsync(string maKhachHang, bool khoa)
        {
            return PutAsync(Base + "/" + Uri.EscapeDataString(maKhachHang) + "/Status",
                new { TrangThai = khoa ? "Locked" : "Active" },
                khoa ? "Đã khóa tài khoản khách hàng." : "Đã mở khóa tài khoản khách hàng.");
        }

        public Task<ApiResult> DeleteAsync(string maKhachHang)
        {
            return DeleteAsync(Base + "/" + Uri.EscapeDataString(maKhachHang), "Đã xóa khách hàng.");
        }

        public Task<ApiResult> ChangePasswordAsync(string maKhachHang, string matKhauMoi)
        {
            return PutAsync(Base + "/" + Uri.EscapeDataString(maKhachHang) + "/DoiMatKhau",
                new { MatKhauMoi = matKhauMoi },
                "Đổi mật khẩu khách hàng thành công.");
        }
    }
}