namespace NewDotNetRandomProject.Caching;

public sealed class CacheOptions
{
    public string Provider { get; init; } = "Memory";
    public string RedisConnectionString { get; init; } = "localhost:6379";
    public string InstanceName { get; init; } = "StudentManagement:";
    public int DefaultExpirationMinutes { get; init; } = 15;
}
