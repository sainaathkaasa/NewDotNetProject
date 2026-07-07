namespace NewDotNetRandomProject.Logging;

public static class LoggedServiceRegistrationExtensions
{
    public static IServiceCollection AddLoggedScoped<TInterface, TImplementation>(
        this IServiceCollection services)
        where TInterface : class
        where TImplementation : class, TInterface   
    {
        services.AddScoped<TImplementation>();
        services.AddScoped<TInterface>(provider =>
        {
            var implementation = provider.GetRequiredService<TImplementation>();
            var logger = provider.GetRequiredService<ILogger<TInterface>>();
            return MethodLoggingProxy<TInterface>.Create(implementation, logger);
        });

        return services;
    }

    public static IServiceCollection AddLoggedTransient<TInterface, TImplementation>(
        this IServiceCollection services)
        where TInterface : class
        where TImplementation : class, TInterface
    {
        services.AddTransient<TImplementation>();
        services.AddTransient<TInterface>(provider =>
        {
            var implementation = provider.GetRequiredService<TImplementation>();
            var logger = provider.GetRequiredService<ILogger<TInterface>>();
            return MethodLoggingProxy<TInterface>.Create(implementation, logger);
        });

        return services;
    }
}
