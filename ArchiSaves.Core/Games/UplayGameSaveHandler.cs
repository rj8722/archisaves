using ArchiSaves.Core.Configurations;
using ArchiSaves.Core.Models.UserConfig;

namespace ArchiSaves.Core.Games;

public abstract class UplayGameSaveHandler<P> : StandardFolderSaveHandler<P> where P : class, IEnvironmentPaths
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
        userConfig.RequiresUplayAccountLinked();
    }

    protected string UplaySaveFolder(string uplayAppId) => environmentConfig.UplayConfig.GetUserSaveDirectory(userConfig.LinkedAccounts[LinkedAccountType.Uplay].Id, uplayAppId);

}
