using System;
using System.Security.Cryptography;

namespace Lab09
{
    public static class PasswordHelper
    {
        // Stored format is  salt:hash
        public static string Hash(string password)
        {
            byte[] salt = new byte[16];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }
            return Convert.ToBase64String(salt) + ":" + Compute(password, salt);
        }

        public static bool Verify(string password, string stored)
        {
            string[] parts = stored.Split(':');
            return Compute(password, Convert.FromBase64String(parts[0])) == parts[1];
        }

        private static string Compute(string password, byte[] salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }
    }
}
