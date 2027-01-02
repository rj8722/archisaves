using ArchiSaves.Core.Configurations;
using ArchiSaves.Core.Exceptions;

namespace ArchiSaves.Core.Games;

public abstract class SmartGameInstallSaveHandler<P> : StandardFolderSaveHandler<P> where P : class, IEnvironmentPaths
{
    private EnvironmentConfig environmentConfig = default!;
    private DeviceConfig deviceConfig = default!;

    private protected override void OnInitialized(EnvironmentConfig environmentConfig, DeviceConfig deviceConfig, UserConfig userConfig)
    {
        base.OnInitialized(environmentConfig, deviceConfig, userConfig);

        this.environmentConfig = environmentConfig;
        this.deviceConfig = deviceConfig;
    }

    protected virtual string? SteamAppId => null;

    protected virtual string AdjustSteamGameInstallPath(string steamGameRootDirectory) => steamGameRootDirectory;

    protected virtual string? GogAppId => null;

    protected virtual string AdjustGogGameInstallPath(string gogGameRootDirectory) => gogGameRootDirectory;

    protected string? DetectInstallPath()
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
            if (CheckForManualGameInstallation(GameId) == false)
                throw new Exception("No game installation folder was selected.");
        }
    }

    private string SteamGameInstallationFolder(string steamAppId) => environmentConfig.SteamConfig.GetInstallDirectoryFor(steamAppId);

    private string GogGameInstallationFolder(string gogAppId) => environmentConfig.GogConfig?.GetInstallDirectoryFor(gogAppId) ?? string.Empty;

    private bool TryGetManualGameInstallation(string gameId, out string gameInstallationDirectory)
    {
        if (deviceConfig.GameInstallationsConfig.Exists(gameId))
        {
            gameInstallationDirectory = deviceConfig.GameInstallationsConfig.Get(gameId);
            return true;
        }

        gameInstallationDirectory = string.Empty;
        return false;
    }

    private bool CheckForManualGameInstallation(string gameId) => deviceConfig.GameInstallationsConfig.PromptUserForGameDirectoryIfNecessary(gameId);
}
