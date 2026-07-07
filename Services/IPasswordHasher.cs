namespace NewDotNetRandomProject.Services;

public interface IPasswordHasher
{
    string CreateSalt();
    string HashPassword(string salt, string password);
    bool Verify(string salt, string password, string expectedHash);
}
