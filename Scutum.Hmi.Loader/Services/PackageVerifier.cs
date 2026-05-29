using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Scutum.Hmi.Loader.Services
{
    internal static class PackageVerifier
    {
        public static string ComputeSha256(string filePath)
        {
            using (var stream = File.OpenRead(filePath))
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(stream);
                return BytesToHex(hash);
            }
        }

        public static bool VerifyFile(string filePath, string expectedSha256, long expectedSize)
        {
            if (!File.Exists(filePath))
                return false;

            if (expectedSize > 0)
            {
                var info = new FileInfo(filePath);
                if (info.Length != expectedSize)
                    return false;
            }

            if (string.IsNullOrWhiteSpace(expectedSha256))
                return true;

            var actual = ComputeSha256(filePath);
            return string.Equals(actual, expectedSha256.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private static string BytesToHex(byte[] bytes)
        {
            var builder = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }
    }
}
