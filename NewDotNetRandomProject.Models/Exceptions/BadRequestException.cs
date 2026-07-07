namespace NewDotNetRandomProject.Exceptions;

public sealed class BadRequestException : AppException
{
    public BadRequestException(string message)
        : base(message, 400)
    {
    }
}
