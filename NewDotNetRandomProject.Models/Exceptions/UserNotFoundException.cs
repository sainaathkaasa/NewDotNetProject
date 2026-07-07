namespace NewDotNetRandomProject.Exceptions;

public sealed class UserNotFoundException : AppException
{
    public UserNotFoundException(string message = "User not found.")
        : base(message, 404)
    {
    }
}
