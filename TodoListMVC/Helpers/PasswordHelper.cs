using System.Security.Cryptography;
using System.Text;

namespace TodoListMVC.Helpers
{
    /// <summary>
    /// Băm mật khẩu bằng SHA256 có "salt" (chuỗi ngẫu nhiên riêng cho từng tài khoản):
    /// Password = SHA256(Salt + mật khẩu), lưu dạng hex 64 ký tự chữ thường.
    /// Nhờ salt, hai người cùng đặt mật khẩu "123456" vẫn có chuỗi băm khác nhau.
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>Tạo salt ngẫu nhiên 16 byte (32 ký tự hex)</summary>
        public static string CreateSalt()
        {
            var bytes = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }
            return ToHex(bytes).ToUpperInvariant();
        }

        public static string Hash(string password, string salt)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes((salt ?? string.Empty) + (password ?? string.Empty)));
                return ToHex(bytes);
            }
        }

        /// <summary>
        /// So sánh mật khẩu người dùng nhập với chuỗi băm lưu trong database.
        /// </summary>
        public static bool Verify(string password, string salt, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            string inputHash = Hash(password, salt);
            string saved = storedHash.Trim().ToLowerInvariant();
            if (inputHash.Length != saved.Length)
            {
                return false;
            }

            // So sánh với thời gian không đổi (tránh dò mật khẩu theo thời gian phản hồi)
            int diff = 0;
            for (int i = 0; i < inputHash.Length; i++)
            {
                diff |= inputHash[i] ^ saved[i];
            }
            return diff == 0;
        }

        /// <summary>Mật khẩu tạm 8 ký tự (dùng khi quản trị viên đặt lại mật khẩu)</summary>
        public static string CreateTemporaryPassword()
        {
            const string chars = "abcdefghjkmnpqrstuvwxyz23456789";
            var bytes = new byte[8];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }
            var builder = new StringBuilder(8);
            foreach (byte b in bytes)
            {
                builder.Append(chars[b % chars.Length]);
            }
            return builder.ToString();
        }

        private static string ToHex(byte[] bytes)
        {
            var builder = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
