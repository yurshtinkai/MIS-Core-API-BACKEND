using System.Security.Cryptography;

namespace MIS_Core_API.Helpers
{
    public static class PasswordHelper
    {
        public const byte SaltByteSize = 0x10;
        public const byte HashByteSize = 0x20;
        public const int HashingIterationsCount = 0x3e8;

        public static string HashPassword(string password)
        {
            byte[] salt;
            byte[] buffer;
            var byteLength = (SaltByteSize + HashByteSize) + 1;

            ArgumentNullException.ThrowIfNull(password, "An error was encountered while processing the request.");
            using (Rfc2898DeriveBytes bytes = new(password, SaltByteSize, HashingIterationsCount, HashAlgorithmName.SHA512))
            {
                salt = bytes.Salt;
                buffer = bytes.GetBytes(HashByteSize);
            }

            byte[] dst = new byte[byteLength];
            Buffer.BlockCopy(salt, 0, dst, 1, SaltByteSize);
            Buffer.BlockCopy(buffer, 0, dst, (SaltByteSize + 1), HashByteSize);

            return Convert.ToBase64String(dst);
        }

        public static bool VerifyPasswordHash(string hashedPassword, string password)
        {
            byte[] passwordHashBytes;
            var byteLength = (SaltByteSize + HashByteSize) + 1;

            if (hashedPassword == null)
                return false;

            ArgumentNullException.ThrowIfNull(password, "An error was encountered while processing the request.");

            byte[] src = Convert.FromBase64String(hashedPassword);

            if ((src.Length != byteLength) || (src[0] != 0))
                return false;

            byte[] dst = new byte[SaltByteSize];
            Buffer.BlockCopy(src, 1, dst, 0, SaltByteSize);
            byte[] currentHashBytes = new byte[HashByteSize];
            Buffer.BlockCopy(src, (SaltByteSize + 1), currentHashBytes, 0, HashByteSize);
            using (Rfc2898DeriveBytes bytes = new(password, dst, HashingIterationsCount, HashAlgorithmName.SHA512))
            {
                passwordHashBytes = bytes.GetBytes(HashByteSize);
            }

            return ByteArraysEqual(currentHashBytes, passwordHashBytes);
        }

        private static bool ByteArraysEqual(byte[] byteA, byte[] byteB)
        {
            if (byteA == null && byteB == null)
                return true;

            if (byteA == null || byteB == null || byteA.Length != byteB.Length)
                return false;

            var areSame = true;
            for (var i = 0; i < byteA.Length; i++)
            {
                areSame &= (byteA[i] == byteB[i]);
            }

            return areSame;
        }
    }
}