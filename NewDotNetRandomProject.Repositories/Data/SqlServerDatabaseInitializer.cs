using Dapper;
using Microsoft.Extensions.Logging;

namespace NewDotNetRandomProject.Data;


public sealed class SqlServerDatabaseInitializer(
    IDbConnectionFactory connectionFactory,
    ILogger<SqlServerDatabaseInitializer> logger) : IDatabaseInitializer
{
    public async Task InitializeAsync()
    {
        using var masterConnection = connectionFactory.CreateMasterConnection();

        await masterConnection.ExecuteAsync("""
            IF DB_ID(N'NewDotNetDB') IS NULL
            BEGIN
                CREATE DATABASE [NewDotNetDB];
            END
            """);

        using var appConnection = connectionFactory.CreateConnection();

        foreach (var batch in DatabaseScripts.AllBatches)
        {
            await appConnection.ExecuteAsync(batch);
        }

        logger.LogInformation("Database NewDotNetDB and Student Management schema are ready.");
    }
}
