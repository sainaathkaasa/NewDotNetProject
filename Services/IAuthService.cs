using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
