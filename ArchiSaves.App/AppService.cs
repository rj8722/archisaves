using ArchiSaves.Core;
using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Configurations;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.Tasks;
using ArchiSaves.Games.Windows;

namespace ArchiSaves.App;

public class AppService(EnvironmentConfig environmentConfig, DeviceConfig deviceConfig, TaskProcessor taskProcessor)
{
    public EnvironmentConfig EnvironmentConfig { get; } = environmentConfig;
    public DeviceConfig DeviceConfig { get; } = deviceConfig;
    public TaskProcessor TaskProcessor { get; } = taskProcessor;

    public ImplementedGame[] GetImplementedGames() => GameSaveDefinitions.GetList(typeof(AssassinsCreed4BlackFlag).Assembly);

    public void CreateBackup(ImplementedGame game, string version, int slot)
    {
    }
}
