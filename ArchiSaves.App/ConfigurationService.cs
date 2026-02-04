using ArchiSaves.Core;
using ArchiSaves.Core.Configurations;
using ArchiSaves.Core.Models.UserConfig;
using ArchiSaves.Core.Storage;

namespace ArchiSaves.App;

public class ConfigurationService
{
    private readonly IEnvironmentPathsResolver environmentPathsResolver;
    private readonly IFileSelector fileSelector;
    private readonly IConfigLoader<SteamConfig> steamConfigLoader;
    private readonly IConfigLoader<UplayConfig> uplayConfigLoader;

    public EnvironmentConfig EnvironmentConfig { get; private set; }
    public DeviceConfig DeviceConfig { get; private set; }
    public UserConfig? UserConfig { get; private set; }

    public ConfigurationService(IEnvironmentPathsResolver environmentPathsResolver, IFileSelector fileSelector, IConfigLoader<SteamConfig> steamConfigLoader, IConfigLoader<UplayConfig> uplayConfigLoader)
    {
        this.environmentPathsResolver = environmentPathsResolver;
        this.fileSelector = fileSelector;
        this.steamConfigLoader = steamConfigLoader;
        this.uplayConfigLoader = uplayConfigLoader;

        EnvironmentConfig = new EnvironmentConfig(this.environmentPathsResolver, this.steamConfigLoader.Get(), this.uplayConfigLoader.Get(), null);
        DeviceConfig = new DeviceConfig(this.environmentPathsResolver, this.fileSelector);
    }

    private void LoadUserConfig(UserConfigSchema userConfigSchema)
    {
        IStorage storage = userConfigSchema.Storage switch
        {
            LocalDiskStorageSchema storageSchema => new LocalDiskStorage(storageSchema.Path),
            _ => throw new NotImplementedException()
        };

        var projection = userConfigSchema.LinkedAccounts.Select(a => new { a.AccountType, LinkedAccount = new UserConfig.LinkedAccount(a.AccountId, a.AccountDisplayName) });

        UserConfig = new UserConfig(storage, projection.SingleOrDefault(a => a.AccountType == 1)?.LinkedAccount, projection.SingleOrDefault(a => a.AccountType == 2)?.LinkedAccount);
    }
}
