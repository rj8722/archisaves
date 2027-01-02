namespace ArchiSaves.Core.Games;

public abstract class SteamGameSaveHandler<P> : StandardFolderSaveHandler<P> where P : class, IEnvironmentPaths
{
    public override void CheckRequirements()
    {
        if (!IsApplicationInstalled(Store.Steam))
        {
            throw new Exception("No steam installation found on this computer.");
        }

        EnsureLinkedAccount(Store.Steam);
    }
}
