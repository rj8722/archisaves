using System.Text;

namespace ArchiSaves.Core.Configurations;

public class DeviceConfig
{
    private readonly string appDataFolder;

    public GameInstallationsConfig GameInstallationsConfig { get; }

    public DeviceConfig(IEnvironmentPaths paths, IFileSelector fileSelector)
    {
        appDataFolder = paths.ArchiSavesApplicationData;

        try
        {
            GameInstallationsConfig = new GameInstallationsConfig(File.ReadAllLines(Path.Combine(appDataFolder, "gamedirs.dat"), Encoding.UTF8), fileSelector);
        }
        catch (FileNotFoundException)
        {
            GameInstallationsConfig = new GameInstallationsConfig([], fileSelector);
        }
    }

    public void Save()
    {
        File.WriteAllLines(Path.Combine(appDataFolder, "gamedirs.dat"), GameInstallationsConfig.Serialize(), Encoding.UTF8);
    }
}
