using ArchiSaves.Core.Configurations;
using ArchiSaves.Core.Models.UserConfig;

namespace ArchiSaves.Core.Games;

public abstract class SteamGameSaveHandler<P> : StandardFolderSaveHandler<P> where P : class, IEnvironmentPaths
{
    private EnvironmentConfig environmentConfig = default!;
    private UserConfig userConfig = default!;

    private protected override void OnInitialized(EnvironmentConfig environmentConfig, DeviceConfig deviceConfig, UserConfig userConfig)
    {
        base.OnInitialized(environmentConfig, deviceConfig, userConfig);

        this.environmentConfig = environmentConfig;
        this.userConfig = userConfig;
    }

    public override void CheckRequirements()
    {
        if (!IsApplicationInstalled(Store.Steam))
        {
            throw new Exception("No steam installation found on this computer.");
        }

        userConfig.RequiresSteamAccountLinked();
    }

    protected string SteamCloudFolder(string steamAppId) => environmentConfig.SteamConfig.GetSteamCloudFolder(userConfig.LinkedAccounts[LinkedAccountType.Steam].Id, steamAppId);

    protected string SteamLocalFolder(string steamAppId) => environmentConfig.SteamConfig.GetSteamUserdataLocalFolder(userConfig.LinkedAccounts[LinkedAccountType.Steam].Id, steamAppId);

}
