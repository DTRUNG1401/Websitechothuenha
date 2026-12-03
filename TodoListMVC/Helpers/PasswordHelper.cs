using System.Security.Cryptography;
using System.Text;

namespace TodoListMVC.Helpers
{
    public static class PasswordHelper
    {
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

            int diff = 0;
            for (int i = 0; i < inputHash.Length; i++)
            {
                diff |= inputHash[i] ^ saved[i];
            }
            return diff == 0;
        }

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
