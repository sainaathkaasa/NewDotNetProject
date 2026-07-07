using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Repositories;

public interface IUserRepository
{
    Task<AuthenticatedUser?> GetForLoginAsync(string userName);
}
