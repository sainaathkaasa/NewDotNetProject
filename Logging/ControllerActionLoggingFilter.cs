using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NewDotNetRandomProject.Logging;

public sealed class ControllerActionLoggingFilter(ILogger<ControllerActionLoggingFilter> logger)
    : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var actionName = context.ActionDescriptor.DisplayName ?? context.ActionDescriptor.RouteValues["action"] ?? "UnknownAction";
        var httpContext = context.HttpContext;
        var stopwatch = Stopwatch.StartNew();

        logger.LogInformation("Entering controller action {ActionName} for {Method} {Path}.",
            actionName,
            httpContext.Request.Method,
            httpContext.Request.Path);

        var executedContext = await next();

        stopwatch.Stop();

        if (executedContext.Exception is not null && !executedContext.ExceptionHandled)
        {
            logger.LogError(executedContext.Exception,
                "Controller action {ActionName} failed after {ElapsedMilliseconds} ms.",
                actionName,
                stopwatch.ElapsedMilliseconds);
            return;
        }

        logger.LogInformation("Exiting controller action {ActionName} with status {StatusCode} in {ElapsedMilliseconds} ms.",
            actionName,
            httpContext.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }
}
