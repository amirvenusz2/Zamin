using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Core.Domain.Common.Helper
{
    public static class CryptoHelper
    {
        private const int KeySize = 256;   // AES-256
        private const int BlockSize = 128; // استاندارد AES
        private const int SaltSize = 16;   // 128 بیت
        private const int Iterations = 100_000; // PBKDF2 iterations

        /// <summary>
        /// Encrypts plain text using AES-256-CBC with PBKDF2 key derivation.
        /// Output format: Base64(salt + IV + cipher)
        /// </summary>
        public static string EncryptString(string plainText, string password)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentNullException(nameof(plainText));

            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password));

            var plainBytes = Encoding.UTF8.GetBytes(plainText);

            using var aes = Aes.Create();
            aes.KeySize = KeySize;
            aes.BlockSize = BlockSize;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            // Generate random salt and IV
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            aes.GenerateIV();

            // Derive key from password + salt
            using var keyGen = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            aes.Key = keyGen.GetBytes(aes.KeySize / 8);

            using var ms = new MemoryStream();

            // Write salt + IV to beginning of stream
            ms.Write(salt, 0, salt.Length);
            ms.Write(aes.IV, 0, aes.IV.Length);

            // Encrypt
            using (var cryptoStream = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            {
                cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                cryptoStream.FlushFinalBlock();
            }

            return Convert.ToBase64String(ms.ToArray());
        }

        /// <summary>
        /// Decrypts Base64(salt + IV + cipher) using same password.
        /// </summary>
        public static string DecryptString(string cipherTextBase64, string password)
        {
            if (string.IsNullOrEmpty(cipherTextBase64))
                throw new ArgumentNullException(nameof(cipherTextBase64));

            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password));

            var fullCipher = Convert.FromBase64String(cipherTextBase64);

            // Read salt and IV
            var salt = new byte[SaltSize];
            var iv = new byte[16];
            Array.Copy(fullCipher, 0, salt, 0, SaltSize);
            Array.Copy(fullCipher, SaltSize, iv, 0, iv.Length);

            var cipher = new byte[fullCipher.Length - SaltSize - iv.Length];
            Array.Copy(fullCipher, SaltSize + iv.Length, cipher, 0, cipher.Length);

            using var aes = Aes.Create();
            aes.KeySize = KeySize;
            aes.BlockSize = BlockSize;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            // Derive key
            using var keyGen = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            aes.Key = keyGen.GetBytes(aes.KeySize / 8);
            aes.IV = iv;

            using var ms = new MemoryStream();
            using (var cryptoStream = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
            {
                cryptoStream.Write(cipher, 0, cipher.Length);
                cryptoStream.FlushFinalBlock();
            }

            return Encoding.UTF8.GetString(ms.ToArray());
        }
    }
}
