using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using NewDotNetRandomProject.Exceptions;

namespace NewDotNetRandomProject.Middleware;

public static class ExceptionResponseMapper
{
    public static int GetStatusCode(Exception? exception)
    {
        return exception switch
        {
            AppException appException => appException.StatusCode,
            SqlException sqlException when sqlException.Number >= 50000 => StatusCodes.Status400BadRequest,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };
    }

    public static string GetTitle(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest => "Bad request.",
            StatusCodes.Status401Unauthorized => "Unauthorized.",
            StatusCodes.Status403Forbidden => "Forbidden.",
            StatusCodes.Status404NotFound => "Not found.",
            _ => "An unexpected error occurred."
        };
    }

    public static string GetDetail(Exception? exception, int statusCode, bool isDevelopment)
    {
        if (exception is null)
        {
            return "An error occurred.";
        }

        return isDevelopment || statusCode < StatusCodes.Status500InternalServerError
            ? exception.Message
            : "Please contact support.";
    }
}
