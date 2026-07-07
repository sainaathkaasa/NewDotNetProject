using System.Security.Cryptography;
using System.Text;

namespace NewDotNetRandomProject.Services;

public sealed class PasswordHasher : IPasswordHasher
{
    public string CreateSalt()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }

    public string HashPassword(string salt, string password)
    {
        var bytes = SHA256.HashData(Encoding.Unicode.GetBytes(salt + password));
        return Convert.ToHexString(bytes);
    }

    public bool Verify(string salt, string password, string expectedHash)
    {
        var actualHash = HashPassword(salt, password);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(actualHash),
            Encoding.UTF8.GetBytes(expectedHash));
    }
}
