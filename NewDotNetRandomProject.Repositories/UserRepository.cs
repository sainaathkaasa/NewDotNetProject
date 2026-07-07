using System.Data;
using Dapper;
using NewDotNetRandomProject.Data;
using NewDotNetRandomProject.Models;

namespace NewDotNetRandomProject.Repositories;

public sealed class UserRepository(IDbConnectionFactory connectionFactory) : IUserRepository
{
    public async Task<AuthenticatedUser?> GetForLoginAsync(string userName)
    {
        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<AuthenticatedUser>(
            "dbo.usp_AuthenticateUser",
            new { UserName = userName },
            commandType: CommandType.StoredProcedure);
    }
}
