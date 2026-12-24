using System.Security.Cryptography;
using System.Text;

namespace DisKlinigiStokTakip.Helpers
{
    public static class SecurityHelper
    {
        public static string Sha256Hash(string metin)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(metin);
            byte[] hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}