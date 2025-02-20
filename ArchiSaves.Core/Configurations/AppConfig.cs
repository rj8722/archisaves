using System.Text;

namespace ArchiSaves.Core.Configurations;

public class AppConfig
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

    public GameInstallationsConfig GameInstallationsConfig { get; }

    public AppConfig(IEnvironmentPathsResolver environmentPathsResolver, IFileSelector fileSelector, SteamConfig steamConfig, IUplayConfig uplayConfig, IGogConfig gogConfig)
    {
        Platform = OSPlatform.Windows;

        UserProfile = environmentPathsResolver.GetPath(EnvironmentPath.UserHome);
        UserDocuments = environmentPathsResolver.GetPath(EnvironmentPath.UserDocuments);
        UserAppData = environmentPathsResolver.GetPath(EnvironmentPath.UserAppData);
        UserAppDataLocal = environmentPathsResolver.GetPath(EnvironmentPath.UserAppDataLocal);
        UserAppDataLocalLow = environmentPathsResolver.GetPath(EnvironmentPath.UserAppDataLocalLow);

        AppDataFolder = environmentPathsResolver.GetPath(EnvironmentPath.SaveSyncApplicationData);
        Directory.CreateDirectory(AppDataFolder);

        SteamConfig = steamConfig;
        UplayConfig = uplayConfig;
        GogConfig = gogConfig;

        try
        {
            GameInstallationsConfig = new GameInstallationsConfig(File.ReadAllLines(Path.Combine(AppDataFolder, "gamedirs.dat"), Encoding.UTF8), fileSelector);
        }
        catch (FileNotFoundException)
        {
            GameInstallationsConfig = new GameInstallationsConfig(new string[] { }, fileSelector);
        }
    }

    public void Save()
    {
        File.WriteAllLines(Path.Combine(AppDataFolder, "gamedirs.dat"), GameInstallationsConfig.Serialize(), Encoding.UTF8);
    }

}
