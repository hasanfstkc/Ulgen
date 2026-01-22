using System.Security.Cryptography;
using System.Text;
namespace Ulgen.Core.Application.Services
{
    public sealed class ContentHashService
    {
        public string ComputeSha256Hex(string content, string? salt)
        {
            var input = string.IsNullOrEmpty(salt) ? content : (content + salt);
            var bytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = SHA256.HashData(bytes);
            var sb = new StringBuilder(hashBytes.Length * 2);
            foreach (var b in hashBytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}