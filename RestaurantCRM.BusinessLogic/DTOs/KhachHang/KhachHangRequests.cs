using System;

namespace RestaurantCRM.BusinessLogic.DTOs
{
    public class UpdateProfileRequest
    {
        public string? HoTen { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public DateOnly? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? DiaChi { get; set; }
    }

    public class UpdateAddressRequest
    {
        public string? DiaChi { get; set; }
    }

    public class ChangePasswordRequest
    {
        public string MatKhauCu { get; set; } = null!;
        public string MatKhauMoi { get; set; } = null!;
    }

    public class AdminCreateKhachHangRequest
    {
        public string HoTen { get; set; } = null!;
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public DateOnly? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? DiaChi { get; set; }
        public string? TrangThai { get; set; }
    }

    public class AdminUpdateKhachHangRequest
    {
        public string? HoTen { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public DateOnly? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string? DiaChi { get; set; }
        public string? TrangThai { get; set; }
    }

    public class AdminLockKhachHangRequest
    {
        public string TrangThai { get; set; } = null!; // "Active" hoặc "Locked"
    }

    public class AdminDoiMatKhauKhachHangRequest
    {
        public string MatKhauMoi { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string EmailOrPhone { get; set; } = null!;
        public string MatKhau { get; set; } = null!;
    }

    public class RegisterRequest
    {
        public string HoTen { get; set; } = null!;
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string MatKhau { get; set; } = null!;
        public DateOnly? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
    }
}
