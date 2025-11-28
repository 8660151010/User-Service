using System.Security.Cryptography;
using System.Text;
using User.Domain.Interfaces;

namespace User.Application
{
    public class PasswordHasher : IPasswordHasher
    {
        public (string Salt, string Hash) CreatePasswordHash(string password)
        {
            var saltBytes = RandomNumberGenerator.GetBytes(16);
            var salt = Convert.ToBase64String(saltBytes);
            var hash = HashPassword(password, salt);
            return (salt, hash);
        }

        public string HashPassword(string password, string salt)
        {
            var combined = password + salt;
            using var sha512 = SHA512.Create();
            byte[] hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(combined));
            return BitConverter.ToString(hashBytes).Replace("-", "");
        }

        public string ComputePHash(string password, string salt)
        {
            string trimmedPassword = password.Trim();
            string input = trimmedPassword + salt;

            using var sha512 = SHA512.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            byte[] hash = sha512.ComputeHash(bytes);

            StringBuilder sb = new StringBuilder(hash.Length * 2);
            foreach (byte b in hash)
                sb.AppendFormat("{0:X2}", b);

            return sb.ToString();
        }
    }
}
