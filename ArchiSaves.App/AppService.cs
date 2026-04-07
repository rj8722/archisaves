using ArchiSaves.Core;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.Tasks;
using ArchiSaves.Games.Windows;
using Microsoft.JSInterop;
using System.Collections.Concurrent;

namespace ArchiSaves.App;

public class AppService(ConfigurationService configurationService, TaskProcessor taskProcessor, IOSFunctions osFunctions, ProviderRegistry providerRegistry)
{
    private string currentTheme = "light";

    private readonly ConcurrentDictionary<OS, Lazy<ImplementedGame[]>> implementedGamesCache = new();

    public TaskProcessor TaskProcessor { get; } = taskProcessor;

    public ConfigurationService ConfigurationService { get; } = configurationService;

    public ImplementedGame[] GetImplementedGames(OS operatingSystem) => implementedGamesCache.GetOrAdd(operatingSystem, new Lazy<ImplementedGame[]>(() => GameSaveDefinitions.GetList(typeof(_TestGame).Assembly, operatingSystem))).Value;

    public ImplementedGame GetImplementedGame(string gameId, OS operatingSystem) => GetImplementedGames(operatingSystem).Single(g => g.Id == gameId);

    public void CreateBackup(ImplementedGame game, string version, int slot, string archiveFormat, string hashAlgorithmName)
    {
        var saveHandler = game.Instance.GetVersionInstance(version, ConfigurationService.EnvironmentConfig, ConfigurationService.DeviceConfig, ConfigurationService.UserConfig!);
        TaskProcessor.Add(new BackupTask(saveHandler, providerRegistry.CreateHashAlgorithm(hashAlgorithmName), null, providerRegistry.CreateArchive(archiveFormat, saveHandler.SaveId), ConfigurationService.UserConfig!.Storage, slot));
    }

    public void OpenFolder(string folderPath)
    {
        osFunctions.OpenFolder(folderPath);
    }

    public void OpenSaveFolder(ImplementedGame game, string version)
    {
        var saveHandler = game.Instance.GetVersionInstance(version, ConfigurationService.EnvironmentConfig, ConfigurationService.DeviceConfig, ConfigurationService.UserConfig!);

        if (saveHandler is StandardFolderSaveHandler standardSaveHandler)
        {
            OpenFolder(standardSaveHandler.SaveFolderPath);
        }
    }

    public async Task ToggleTheme(IJSRuntime JS)
    {
        currentTheme = currentTheme == "dark" ? "light" : "dark";

        await JS.InvokeVoidAsync("setTheme", currentTheme);
    }

    public void CreateTestTask()
    {
        TaskProcessor.Add(new TestTask());
    }
}
