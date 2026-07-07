using System.Data;

namespace NewDotNetRandomProject.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
    IDbConnection CreateMasterConnection();
}
