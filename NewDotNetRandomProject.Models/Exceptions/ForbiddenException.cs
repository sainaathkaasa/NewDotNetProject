namespace NewDotNetRandomProject.Exceptions;

public sealed class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Access denied.")
        : base(message, 403)
    {
    }
}
