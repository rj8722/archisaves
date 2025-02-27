using System.Text;

namespace ArchiSaves.Core.Configurations;

public class EnvironmentConfig
{
    public OSPlatform Platform { get; }
    public string AppDataFolder { get; }

    public string UserProfile { get; }
    public string UserDocuments { get; }
    public string UserAppData { get; }
    public string UserAppDataLocal { get; }
    public string UserAppDataLocalLow { get; }

    public SteamConfig SteamConfig { get; }
    public IUplayConfig UplayConfig { get; }
    public IGogConfig GogConfig { get; }

    public EnvironmentConfig(IEnvironmentPathsResolver environmentPathsResolver, SteamConfig steamConfig, IUplayConfig uplayConfig, IGogConfig gogConfig)
    {
        Platform = OSPlatform.Windows;

        UserProfile = environmentPathsResolver.GetPath(EnvironmentPath.UserHome);
        UserDocuments = environmentPathsResolver.GetPath(EnvironmentPath.UserDocuments);
        UserAppData = environmentPathsResolver.GetPath(EnvironmentPath.UserAppData);
        UserAppDataLocal = environmentPathsResolver.GetPath(EnvironmentPath.UserAppDataLocal);
        UserAppDataLocalLow = environmentPathsResolver.GetPath(EnvironmentPath.UserAppDataLocalLow);

        AppDataFolder = environmentPathsResolver.GetPath(EnvironmentPath.ArchiSavesApplicationData);
        Directory.CreateDirectory(AppDataFolder);

        SteamConfig = steamConfig;
        UplayConfig = uplayConfig;
        GogConfig = gogConfig;
    }
}
