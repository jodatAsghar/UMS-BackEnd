using System;
using System.Security.Cryptography;
using System.Text;

namespace UserManag.Utils
{
    public interface IHashingUtil
    {
        string GetHashSalt();
        string GetHashedString(string payload, string salt);
    }
    public class HashingUtil : IHashingUtil
    {
        public string GetHashedString(string payload, string salt)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in GetHash(payload))
                sb.Append(b.ToString("X2"));

            return sb.ToString();
        }

        public string GetHashSalt()
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            return new string(Enumerable.Repeat(chars, 12)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private byte[] GetHash(string payload)
        {
            using (HashAlgorithm algorithm = SHA256.Create())
                return algorithm.ComputeHash(Encoding.UTF8.GetBytes(payload));
        }

    }
}
