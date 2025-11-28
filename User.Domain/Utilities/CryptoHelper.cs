using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace User.Domain.Utilities
{
    public static class CryptoHelper
    {
        private static byte[] key;
        private static byte[] iv;        

        public static void Initialize(IConfiguration configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            var aesKeyString = configuration["Crypto:AesKey"] ?? throw new ArgumentNullException("Crypto:AesKey not configured");
            var aesIVString = configuration["Crypto:AesIV"] ?? throw new ArgumentNullException("Crypto:AesIV not configured");

            key = Encoding.UTF8.GetBytes(aesKeyString);
            iv = Encoding.UTF8.GetBytes(aesIVString);

            if (key.Length != 16 && key.Length != 24 && key.Length != 32)
                throw new ArgumentException("Key must be 16, 24, or 32 bytes.", nameof(key));
            if (iv.Length != 16)
                throw new ArgumentException("IV must be 16 bytes.", nameof(iv));
        }
        public static string DecryptAes(string encryptedBase64)
        {
            if (string.IsNullOrWhiteSpace(encryptedBase64))
                throw new ArgumentException("Encrypted text must not be null or empty.", nameof(encryptedBase64));
            if (key == null || (key.Length != 16 && key.Length != 24 && key.Length != 32))
                throw new ArgumentException("Key must be 16, 24, or 32 bytes.", nameof(key));
            if (iv == null || iv.Length != 16)
                throw new ArgumentException("IV must be 16 bytes.", nameof(iv));

            var cipherBytes = Convert.FromBase64String(encryptedBase64);

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
            {
                cs.Write(cipherBytes, 0, cipherBytes.Length);
                cs.FlushFinalBlock();
            }

            byte[] decryptedBytes = ms.ToArray();
            return Encoding.UTF8.GetString(decryptedBytes);
        }
        public static string EncryptAes(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Plain text must not be null or empty.", nameof(plainText));
            if (key == null || (key.Length != 16 && key.Length != 24 && key.Length != 32))
                throw new ArgumentException("Key must be 16, 24, or 32 bytes.", nameof(key));
            if (iv == null || iv.Length != 16)
                throw new ArgumentException("IV must be 16 bytes.", nameof(iv));

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            {
                var plainBytes = Encoding.UTF8.GetBytes(plainText);
                cs.Write(plainBytes, 0, plainBytes.Length);
                cs.FlushFinalBlock();
            }

            var encryptedBytes = ms.ToArray();
            return Convert.ToBase64String(encryptedBytes);
        }
    }
}
