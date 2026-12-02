using System.Security.Cryptography;
using System.Text;

namespace RestaurantCRM.BusinessLogic.Helpers;

public static class PasswordVerifier
{
    /// <summary>Băm mật khẩu bằng BCrypt (không Trim — giữ nguyên mọi ký tự người dùng nhập).</summary>
    public static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    /// <summary>Trả true nếu chuỗi lưu trong CSDL chưa phải định dạng BCrypt (cần tự nâng cấp khi đăng nhập).</summary>
    public static bool NeedsRehash(string? storedPassword) =>
        string.IsNullOrEmpty(storedPassword) || !storedPassword.StartsWith("$2", StringComparison.Ordinal);

    /// <summary>
    /// Xác thực mật khẩu bằng BCrypt (chuẩn) hoặc MD5 legacy (chỉ cho dữ liệu seed cũ để tự nâng cấp sang BCrypt).
    /// Không còn chấp nhận mật khẩu plaintext.
    /// </summary>
    public static bool Verify(string password, string? storedPassword)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedPassword))
        {
            return false;
        }

        if (storedPassword.StartsWith("$2", StringComparison.Ordinal))
        {
            return BCrypt.Net.BCrypt.Verify(password, storedPassword);
        }

        // Tương thích tạm với hash MD5 32 ký tự hex từ SampleData; AuthService/KhachHangService sẽ tự băm lại sang BCrypt ngay khi đăng nhập.
        if (storedPassword.Length == 32 && storedPassword.All(Uri.IsHexDigit))
        {
            var md5 = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(password))).ToLowerInvariant();
            return CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(md5), Encoding.ASCII.GetBytes(storedPassword.ToLowerInvariant()));
        }

        return false;
    }
}
