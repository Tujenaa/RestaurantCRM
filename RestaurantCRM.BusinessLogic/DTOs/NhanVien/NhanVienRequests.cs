using System.Collections.Generic;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    public class CreateNhanVienRequest
    {
        public string MaVaiTro { get; set; } = null!;
        public string TenDangNhap { get; set; } = null!;
        public string MatKhau { get; set; } = null!;
        public string HoTen { get; set; } = null!;
        public string? TrangThai { get; set; } = "Active";
    }

    public class UpdateNhanVienRequest
    {
        public string MaVaiTro { get; set; } = null!;
        public string HoTen { get; set; } = null!;
        public string? TrangThai { get; set; }
    }

    public class NhanVienChangePasswordRequest
    {
        public string? MatKhauCu { get; set; }
        public string MatKhauMoi { get; set; } = null!;
    }

    public class SaveVaiTroRequest
    {
        public string MaVaiTro { get; set; } = null!;
        public string TenVaiTro { get; set; } = null!;
        public string? MoTa { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();
    }

    public class AdminLoginRequest
    {
        public string TenDangNhap { get; set; } = null!;
        public string MatKhau { get; set; } = null!;
    }
}
