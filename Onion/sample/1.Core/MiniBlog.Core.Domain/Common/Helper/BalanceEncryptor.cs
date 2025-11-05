using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Core.Domain.Common.Helper
{
    public class BalanceEncryptor
    {
        private readonly string _secretKey;

        public BalanceEncryptor(IConfiguration configuration)
        {
            // سعی کن از Environment Variable یا Secrets بخوانی
            _secretKey = configuration["BalanceEncryption:Key"]
                         ?? Environment.GetEnvironmentVariable("BalanceEncryption__Key")
                         ?? throw new InvalidOperationException("Balance encryption key not configured!");
        }

        // 🔒 رمزگذاری موجودی
        public string Encrypt(decimal balance)
        {
            var plainText = balance.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
            using var aes = Aes.Create();

            aes.Key = DeriveKey(_secretKey, aes.KeySize / 8);
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            var plainBytes = Encoding.UTF8.GetBytes(plainText);
            var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            // ترکیب IV + داده رمزگذاری‌شده
            var combined = new byte[aes.IV.Length + cipherBytes.Length];
            Array.Copy(aes.IV, 0, combined, 0, aes.IV.Length);
            Array.Copy(cipherBytes, 0, combined, aes.IV.Length, cipherBytes.Length);

            return Convert.ToBase64String(combined);
        }

        // 🔓 رمزگشایی موجودی
        public decimal Decrypt(string encryptedBalance)
        {
            if (string.IsNullOrWhiteSpace(encryptedBalance))
                return 0m;
            var combined = Convert.FromBase64String(encryptedBalance);
            using var aes = Aes.Create();

            aes.Key = DeriveKey(_secretKey, aes.KeySize / 8);

            // جدا کردن IV از داده
            var iv = new byte[aes.BlockSize / 8];
            var cipherBytes = new byte[combined.Length - iv.Length];
            Array.Copy(combined, iv, iv.Length);
            Array.Copy(combined, iv.Length, cipherBytes, 0, cipherBytes.Length);
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
            var plainText = Encoding.UTF8.GetString(plainBytes);

            return decimal.Parse(plainText, System.Globalization.CultureInfo.InvariantCulture);
        }

        // کلید از رمز متنی گرفته می‌شود (با Hash)
        private static byte[] DeriveKey(string secret, int keySize)
        {
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(secret));
            var key = new byte[keySize];
            Array.Copy(hash, key, keySize);
            return key;
        }
    }
}
