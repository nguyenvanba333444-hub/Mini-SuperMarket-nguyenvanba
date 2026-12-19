using System.Security.Cryptography;
using System.Text;

namespace MiniSupermarket.API.Helpers
{
    // Băm mật khẩu bằng PBKDF2-SHA256.
    // Lưu ý (đồ án môn học): salt được sinh từ tên đăng nhập để kết quả băm ổn định,
    // giúp Data Seeding (HasData) tạo ra cùng một giá trị mỗi lần chạy Migration.
    // Hệ thống thực tế nên dùng salt ngẫu nhiên cho từng tài khoản.
    public static class PasswordHasher
    {
        private const int Iterations = 10000;

        public static string Hash(string password, string username)
        {
            var salt = Encoding.UTF8.GetBytes("MiniMart|" + username.Trim().ToLowerInvariant());
            var bytes = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(bytes);
        }

        public static bool Verify(string password, string username, string storedHash)
        {
            var computed = Encoding.UTF8.GetBytes(Hash(password, username));
            var stored = Encoding.UTF8.GetBytes(storedHash ?? string.Empty);
            return CryptographicOperations.FixedTimeEquals(computed, stored);
        }
    }
}
