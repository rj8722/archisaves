using ArchiSaves.Core;
using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Configurations;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.Tasks;
using ArchiSaves.Games.Windows;

namespace ArchiSaves.App;

public class AppService(ConfigurationService configurationService, TaskProcessor taskProcessor)
{
    public TaskProcessor TaskProcessor { get; } = taskProcessor;

    public ConfigurationService ConfigurationService { get; } = configurationService;

    public ImplementedGame[] GetImplementedGames() => GameSaveDefinitions.GetList(typeof(_TestGame).Assembly);

    public void CreateBackup(ImplementedGame game, string version, int slot)
    {
    }
}
