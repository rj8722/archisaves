using System.Text.Json;
using ArchiSaves.Core;
using ArchiSaves.Core.Configurations;
using ArchiSaves.Core.Models.UserConfig;

namespace ArchiSaves.App;

public class ConfigurationService
{
    private readonly IEnvironmentPathsResolver environmentPathsResolver;
    private readonly IUserConfigStore userConfigStore;
    private readonly IFileSelector fileSelector;
    private readonly IConfigLoader<SteamConfig> steamConfigLoader;
    private readonly IConfigLoader<UplayConfig> uplayConfigLoader;

    public EnvironmentConfig EnvironmentConfig { get; private set; }
    public DeviceConfig DeviceConfig { get; private set; }
    public UserConfig? UserConfig { get; private set; }

    public UserConfigSchema CurrentUserConfigSchema { get; private set; }

    public bool UserConfigExists => UserConfig != null;

    public ConfigurationService(IEnvironmentPathsResolver environmentPathsResolver, IUserConfigStore userConfigStore, IFileSelector fileSelector, IConfigLoader<SteamConfig> steamConfigLoader, IConfigLoader<UplayConfig> uplayConfigLoader)
    {
        this.environmentPathsResolver = environmentPathsResolver;
        this.userConfigStore = userConfigStore;
        this.fileSelector = fileSelector;
        this.steamConfigLoader = steamConfigLoader;
        this.uplayConfigLoader = uplayConfigLoader;

        EnvironmentConfig = new EnvironmentConfig(this.environmentPathsResolver, this.steamConfigLoader.Get(), this.uplayConfigLoader.Get(), null);
        DeviceConfig = new DeviceConfig(this.environmentPathsResolver, this.fileSelector);

        CurrentUserConfigSchema = new();

        LoadUserConfig();
    }

    private void LoadUserConfig()
    {
        var loadedSchema = userConfigStore.Load();

        if (loadedSchema is null) return;

        UserConfig = UserConfig.Load(loadedSchema);
        CurrentUserConfigSchema = loadedSchema;
    }

    public void UpdateUserConfig(Action<UserConfigSchema> mutateAction)
    {
        // Clone schema
        var clonedSchema = JsonSerializer.Deserialize<UserConfigSchema>(
            JsonSerializer.Serialize(CurrentUserConfigSchema)
        ) ?? new();

        // Apply changes
        mutateAction(clonedSchema);

        // Save and reload
        userConfigStore.Save(clonedSchema);
        LoadUserConfig();
    }
}
