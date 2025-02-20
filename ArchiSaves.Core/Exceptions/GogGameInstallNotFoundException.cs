namespace ArchiSaves.Core.Exceptions;

public class GogGameInstallNotFoundException : Exception
{
    public GogGameInstallNotFoundException()
    {
    }

    public GogGameInstallNotFoundException(string message) : base(message)
    {
    }

    public GogGameInstallNotFoundException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
