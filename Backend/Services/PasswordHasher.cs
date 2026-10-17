using System;
using System.Security.Cryptography;
using System.Text;

namespace Backend.Services
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 10000;

        public static string HashPassword(string password)
        {
            using var algorithm = new Rfc2898DeriveBytes(
                password,
                SaltSize,
                Iterations,
                HashAlgorithmName.SHA256);

            var key = Convert.ToBase64String(algorithm.GetBytes(KeySize));
            var salt = Convert.ToBase64String(algorithm.Salt);

            return $"{Iterations}.{salt}.{key}";
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(hashedPassword) || string.IsNullOrWhiteSpace(password))
                return false;

            try
            {
                var parts = hashedPassword.Split('.', 3);
                if (parts.Length != 3)
                {
                    // Fallback to SHA256 (base64 or hex) or plain comparison
                    using var sha = SHA256.Create();
                    var hashBytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                    var base64Hash = Convert.ToBase64String(hashBytes);
                    var hexHash = Convert.ToHexString(hashBytes);
                    return string.Equals(base64Hash, hashedPassword, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(hexHash, hashedPassword, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(password, hashedPassword, StringComparison.Ordinal);
                }

                var iterations = int.Parse(parts[0]);
                var salt = Convert.FromBase64String(parts[1]);
                var key = Convert.FromBase64String(parts[2]);

                using var algorithm = new Rfc2898DeriveBytes(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256);

                var keyToCheck = algorithm.GetBytes(KeySize);
                return CryptographicOperations.FixedTimeEquals(key, keyToCheck);
            }
            catch
            {
                return false;
            }
        }
    }
}
