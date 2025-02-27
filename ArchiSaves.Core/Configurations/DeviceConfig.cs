using System.Text;

namespace ArchiSaves.Core.Configurations;

public class DeviceConfig
{
    private readonly string appDataFolder;

    public GameInstallationsConfig GameInstallationsConfig { get; }

    public DeviceConfig(string appDataFolder, IFileSelector fileSelector)
    {
        try
        {
            GameInstallationsConfig = new GameInstallationsConfig(File.ReadAllLines(Path.Combine(appDataFolder, "gamedirs.dat"), Encoding.UTF8), fileSelector);
        }
        catch (FileNotFoundException)
        {
            GameInstallationsConfig = new GameInstallationsConfig([], fileSelector);
        }

        this.appDataFolder = appDataFolder;
    }

    public void Save()
    {
        File.WriteAllLines(Path.Combine(appDataFolder, "gamedirs.dat"), GameInstallationsConfig.Serialize(), Encoding.UTF8);
    }
}
