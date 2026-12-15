using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Application.Services;

public static class EmailVerificationTokens
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(24);

    public static string Generate()
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    }

    public static string Hash(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new ArgumentException("Token cannot be null or empty.", nameof(token));

        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(token.Trim()))
        );
    }
}
