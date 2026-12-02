using System.Security.Cryptography;
using System.Text;

namespace TemplateDotNetProject.Domain.Abstractions;

public static class TokenHasher
{
    public static string Hash(string value)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    public static string NewVerificationCode()
        => RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString("D6");

    public static string NewRefreshToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
}
