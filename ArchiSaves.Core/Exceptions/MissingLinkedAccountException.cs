namespace ArchiSaves.Core.Exceptions;

public class MissingLinkedAccountException : Exception
{
    public MissingLinkedAccountException()
    {
    }

    public MissingLinkedAccountException(string message) : base(message)
    {
    }

    public MissingLinkedAccountException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
