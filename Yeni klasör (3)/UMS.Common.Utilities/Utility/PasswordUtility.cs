using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMS.Common.Utilities.Utility
{
    public static class PasswordUtility
    {
        public static int ComputeHash(this string input)
        {
            // Use uint internally, then cast to int (you'll get the full 32-bit space)
            unchecked
            {
                const uint FNV_OFFSET_BASIS = 0x811C9DC5;  // 2166136261
                const uint FNV_PRIME = 0x01000193;  // 16777619

                uint hash = FNV_OFFSET_BASIS;
                byte[] data = Encoding.UTF8.GetBytes(input);

                for (int i = 0; i < data.Length; i++)
                {
                    hash ^= data[i];
                    hash *= FNV_PRIME;
                }

                return (int)hash;
            }
        }

        public static string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }

        public static bool VerifyPassword(string hash, string password)
        {
            return hash == HashPassword(password);
        }
    }
}
