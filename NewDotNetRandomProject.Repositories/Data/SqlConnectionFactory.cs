using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace NewDotNetRandomProject.Data;

public sealed class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    public IDbConnection CreateConnection()
    {
        return new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
    }

    public IDbConnection CreateMasterConnection()
    {
        return new SqlConnection(configuration.GetConnectionString("MasterConnection"));
    }
}
