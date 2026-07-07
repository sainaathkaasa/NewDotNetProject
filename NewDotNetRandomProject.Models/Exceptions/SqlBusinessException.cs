namespace NewDotNetRandomProject.Exceptions;

public sealed class SqlBusinessException : AppException
{
    public SqlBusinessException(string message)
        : base(message, 400)
    {
    }
}
