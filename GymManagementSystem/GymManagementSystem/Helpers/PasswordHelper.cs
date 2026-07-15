using System.Security.Cryptography;
using System.Text;

namespace GymManagementSystem.Helpers
{
    /// <summary>
    /// Provides password hashing and verification using BCrypt.
    /// Falls back to SHA-256 only if BCrypt is unavailable at runtime
    /// (controlled by the <c>USE_BCRYPT</c> compile symbol, which is
    /// defined by default because BCrypt.Net-Next is referenced).
    /// </summary>
    public static class PasswordHelper
    {
        // ---------------------------------------------------------------
        // Work factor for BCrypt (higher = slower = more secure).
        // 12 is a good balance for desktop apps.
        // ---------------------------------------------------------------
        private const int BcryptWorkFactor = 12;

        // ---------------------------------------------------------------
        // HashPassword
        // ---------------------------------------------------------------
        /// <summary>
        /// Hashes a plain-text password.  Returns a BCrypt hash string.
        /// </summary>
        /// <param name="plainTextPassword">The raw password entered by the user.</param>
        /// <returns>A BCrypt hash safe to store in the database.</returns>
        public static string HashPassword(string plainTextPassword)
        {
            if (string.IsNullOrWhiteSpace(plainTextPassword))
                throw new ArgumentException("Password cannot be empty.", nameof(plainTextPassword));

            // BCrypt.Net-Next generates a salted hash automatically.
            return BCrypt.Net.BCrypt.HashPassword(plainTextPassword, BcryptWorkFactor);
        }

        // ---------------------------------------------------------------
        // VerifyPassword
        // ---------------------------------------------------------------
        /// <summary>
        /// Verifies a plain-text password against a stored BCrypt hash.
        /// </summary>
        /// <param name="plainTextPassword">Password entered by the user at login.</param>
        /// <param name="storedHash">Hash retrieved from the <c>PasswordHash</c> column.</param>
        /// <returns><c>true</c> if the password matches the hash.</returns>
        public static bool VerifyPassword(string plainTextPassword, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(plainTextPassword) ||
                string.IsNullOrWhiteSpace(storedHash))
                return false;

            try
            {
                // BCrypt.Net-Next automatically handles the salt embedded in the hash.
                return BCrypt.Net.BCrypt.Verify(plainTextPassword, storedHash);
            }
            catch
            {
                // If the stored hash is SHA-256 (legacy), fall back.
                return VerifySha256(plainTextPassword, storedHash);
            }
        }

        // ---------------------------------------------------------------
        // SHA-256 fallback (legacy / migration support)
        // ---------------------------------------------------------------
        /// <summary>
        /// Hashes a password using SHA-256.
        /// Use this ONLY for migrating existing SHA-256 hashes to BCrypt.
        /// </summary>
        public static string HashPasswordSha256(string plainTextPassword)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainTextPassword));
            return Convert.ToHexString(bytes).ToLower();
        }

        /// <summary>
        /// Verifies a plain-text password against a stored SHA-256 hex hash.
        /// </summary>
        private static bool VerifySha256(string plainTextPassword, string storedHash)
        {
            string computedHash = HashPasswordSha256(plainTextPassword);
            return string.Equals(computedHash, storedHash,
                                 StringComparison.OrdinalIgnoreCase);
        }
    }
}
