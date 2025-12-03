using ArchiSaves.Core;
using ArchiSaves.Core.Configurations;

namespace ArchiSaves.App;

public class ConfigurationService
{
    private readonly IEnvironmentPathsResolver environmentPathsResolver;
    private readonly IFileSelector fileSelector;
    private readonly IConfigLoader<SteamConfig> steamConfigLoader;
    private readonly IConfigLoader<UplayConfig> uplayConfigLoader;

    public EnvironmentConfig EnvironmentConfig { get; private set; }
    public DeviceConfig DeviceConfig { get; private set; }

    public ConfigurationService(IEnvironmentPathsResolver environmentPathsResolver, IFileSelector fileSelector, IConfigLoader<SteamConfig> steamConfigLoader, IConfigLoader<UplayConfig> uplayConfigLoader)
    {
        this.environmentPathsResolver = environmentPathsResolver;
        this.fileSelector = fileSelector;
        this.steamConfigLoader = steamConfigLoader;
        this.uplayConfigLoader = uplayConfigLoader;

        EnvironmentConfig = new EnvironmentConfig(this.environmentPathsResolver, this.steamConfigLoader.Get(), this.uplayConfigLoader.Get(), null);
        DeviceConfig = new DeviceConfig(this.environmentPathsResolver, this.fileSelector);
    }
}
