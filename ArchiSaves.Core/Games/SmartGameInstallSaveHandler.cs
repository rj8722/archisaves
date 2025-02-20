using ArchiSaves.Core.Exceptions;

namespace ArchiSaves.Core.Games;

public abstract class SmartGameInstallSaveHandler : StandardFolderSaveHandler
{
    protected abstract string GameExeName { get; }

    protected virtual string SteamAppId => null;

    protected virtual string AdjustSteamGameInstallPath(string steamGameRootDirectory) => steamGameRootDirectory;

    protected virtual string GogAppId => null;

    protected virtual string AdjustGogGameInstallPath(string gogGameRootDirectory) => gogGameRootDirectory;

    protected string DetectInstallPath()
    {
        if (IsApplicationInstalled(Store.Steam) && SteamAppId != null)
        {
            try {
                return AdjustSteamGameInstallPath(SteamGameInstallationFolder(SteamAppId));
            } catch (SteamGameInstallNotFoundException) { }
        }

        if (GogAppId != null)
        {
            try {
                return AdjustGogGameInstallPath(GogGameInstallationFolder(GogAppId));
            } catch (GogGameInstallNotFoundException) { }
        }

        if (TryGetManualGameInstallation(GameId, out var gameInstallationDirectory))
        {
            return gameInstallationDirectory;
        }

        return null;
    }

    public override void CheckRequirements()
    {
        if (DetectInstallPath() == null)
        {
            if (CheckForManualGameInstallation(GameId, GameExeName) == false)
                throw new Exception("No game installation folder was selected.");
        }
    }
}
