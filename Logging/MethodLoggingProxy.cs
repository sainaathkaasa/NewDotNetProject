using System.Diagnostics;
using System.Reflection;

namespace NewDotNetRandomProject.Logging;

public class MethodLoggingProxy<TService> : DispatchProxy
    where TService : class
{
    private TService _decorated = default!;
    private ILogger<TService> _logger = default!;

    public static TService Create(TService decorated, ILogger<TService> logger)
    {
        var proxy = Create<TService, MethodLoggingProxy<TService>>();
        var loggingProxy = (MethodLoggingProxy<TService>)(object)proxy;
        loggingProxy._decorated = decorated;
        loggingProxy._logger = logger;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod is null)
        {
            return null;
        }

        var methodName = $"{typeof(TService).Name}.{targetMethod.Name}";
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Starting {MethodName}.", methodName);

        try
        {
            var result = targetMethod.Invoke(_decorated, args);

            if (result is Task task)
            {
                return targetMethod.ReturnType.IsGenericType
                    ? InterceptGenericTask(result, targetMethod.ReturnType.GenericTypeArguments[0], stopwatch, methodName)
                    : InterceptTaskAsync(task, stopwatch, methodName);
            }

            stopwatch.Stop();
            _logger.LogInformation("Completed {MethodName} in {ElapsedMilliseconds} ms.",
                methodName,
                stopwatch.ElapsedMilliseconds);

            return result;
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            stopwatch.Stop();
            _logger.LogError(ex.InnerException, "Failed {MethodName} after {ElapsedMilliseconds} ms.",
                methodName,
                stopwatch.ElapsedMilliseconds);
            throw ex.InnerException;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Failed {MethodName} after {ElapsedMilliseconds} ms.",
                methodName,
                stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    private object InterceptGenericTask(
        object task,
        Type resultType,
        Stopwatch stopwatch,
        string methodName)
    {
        var method = typeof(MethodLoggingProxy<TService>)
            .GetMethod(nameof(InterceptTaskAsyncGeneric), BindingFlags.Instance | BindingFlags.NonPublic)!
            .MakeGenericMethod(resultType);

        return method.Invoke(this, [task, stopwatch, methodName])!;
    }

    private async Task InterceptTaskAsync(Task task, Stopwatch stopwatch, string methodName)
    {
        try
        {
            await task;
            stopwatch.Stop();
            _logger.LogInformation("Completed {MethodName} in {ElapsedMilliseconds} ms.",
                methodName,
                stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Failed {MethodName} after {ElapsedMilliseconds} ms.",
                methodName,
                stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    private async Task<TResult> InterceptTaskAsyncGeneric<TResult>(
        Task<TResult> task,
        Stopwatch stopwatch,
        string methodName)
    {
        try
        {
            var result = await task;
            stopwatch.Stop();
            _logger.LogInformation("Completed {MethodName} in {ElapsedMilliseconds} ms.",
                methodName,
                stopwatch.ElapsedMilliseconds);
            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Failed {MethodName} after {ElapsedMilliseconds} ms.",
                methodName,
                stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}
