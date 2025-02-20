namespace ArchiSaves.Core.Exceptions;

public class SteamGameInstallNotFoundException : Exception
{
    public SteamGameInstallNotFoundException()
    {
    }

    public SteamGameInstallNotFoundException(string message) : base(message)
    {
    }

    public SteamGameInstallNotFoundException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
