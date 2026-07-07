namespace NewDotNetRandomProject.Caching;

public interface ICacheService
{
    Task<T> GetOrCreateAsync<T>(
        string key,
        Func<Task<T>> factory,
        TimeSpan? absoluteExpiration = null);

    Task RemoveAsync(string key);
    Task RemoveByPrefixAsync(string prefix);
}
