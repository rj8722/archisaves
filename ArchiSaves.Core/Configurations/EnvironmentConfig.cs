using System.Text;

namespace ArchiSaves.Core.Configurations;

public class EnvironmentConfig
{
    public IEnvironmentPaths Paths { get; }

    public SteamConfig SteamConfig { get; }
    public UplayConfig UplayConfig { get; }
    public IGogConfig? GogConfig { get; }

    public EnvironmentConfig(IEnvironmentPaths paths, SteamConfig steamConfig, UplayConfig uplayConfig, IGogConfig? gogConfig)
    {
        Paths = paths;
        Directory.CreateDirectory(Paths.ArchiSavesApplicationData);

        SteamConfig = steamConfig;
        UplayConfig = uplayConfig;
        GogConfig = gogConfig;
    }
}
