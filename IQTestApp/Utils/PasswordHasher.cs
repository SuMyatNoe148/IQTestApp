using System;
using System.Text;
using Org.BouncyCastle.Crypto.Digests;

namespace IQTestApp.Utils
{
    /// <summary>
    /// Provides password hashing and verification using SHA-256 with a salt via BouncyCastle.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltLength = 16;

        /// <summary>
        /// Hashes a plain-text password with a randomly generated salt.
        /// Returns a string in the format "salt:hash" (both hex-encoded).
        /// </summary>
        public static string Hash(string password)
        {
            byte[] salt = GenerateSalt();
            byte[] hash = ComputeHash(password, salt);
            return BytesToHex(salt) + ":" + BytesToHex(hash);
        }

        /// <summary>
        /// Verifies a plain-text password against a stored "salt:hash" string.
        /// </summary>
        public static bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash) || !storedHash.Contains(":"))
                return false;

            string[] parts = storedHash.Split(':');
            if (parts.Length != 2) return false;

            byte[] salt = HexToBytes(parts[0]);
            byte[] expectedHash = HexToBytes(parts[1]);
            byte[] actualHash = ComputeHash(password, salt);

            return SlowEquals(expectedHash, actualHash);
        }

        private static byte[] GenerateSalt()
        {
            byte[] salt = new byte[SaltLength];
            var rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            rng.GetBytes(salt);
            return salt;
        }

        private static byte[] ComputeHash(string password, byte[] salt)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] input = new byte[passwordBytes.Length + salt.Length];
            Buffer.BlockCopy(salt, 0, input, 0, salt.Length);
            Buffer.BlockCopy(passwordBytes, 0, input, salt.Length, passwordBytes.Length);

            var digest = new Sha256Digest();
            digest.BlockUpdate(input, 0, input.Length);
            byte[] result = new byte[digest.GetDigestSize()];
            digest.DoFinal(result, 0);
            return result;
        }

        /// <summary>
        /// Constant-time comparison to prevent timing attacks.
        /// </summary>
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }

        private static string BytesToHex(byte[] bytes)
        {
            StringBuilder sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
                sb.AppendFormat("{0:x2}", b);
            return sb.ToString();
        }

        private static byte[] HexToBytes(string hex)
        {
            int length = hex.Length / 2;
            byte[] bytes = new byte[length];
            for (int i = 0; i < length; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }
    }
}
