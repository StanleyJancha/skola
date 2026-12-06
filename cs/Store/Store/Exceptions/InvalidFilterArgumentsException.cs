namespace Store;

public class InvalidFilterArgumentsException:Exception
{
    public InvalidFilterArgumentsException(string? message) : base(message)
    {
    }
}