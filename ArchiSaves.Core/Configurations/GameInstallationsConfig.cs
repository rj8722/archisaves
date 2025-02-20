namespace ArchiSaves.Core.Configurations;

public class GameInstallationsConfig
{
    private readonly Dictionary<string, string> gameInstallations;

    private readonly IFileSelector fileSelector;

    public GameInstallationsConfig(string[] keyValuePairs, IFileSelector fileSelector)
    {
        gameInstallations = new Dictionary<string, string>();

        foreach (var keyValue in keyValuePairs)
        {
            var parts = keyValue.Split('=');
            gameInstallations.Add(parts[0], parts[1]);
        }

        this.fileSelector = fileSelector;
    }

    public IReadOnlyDictionary<string, string> Get() => gameInstallations;

    public string Get(string gameId) => gameInstallations[gameId];

    public void Remove(string gameId) => gameInstallations.Remove(gameId);

    public void Add(string gameId, string installationDirectory) => gameInstallations[gameId] = installationDirectory;

    public bool Exists(string gameId) => gameInstallations.ContainsKey(gameId);

    public string[] Serialize() => gameInstallations.Select((key, value) => $"{key}={value}").ToArray();

    public bool PromptUserForGameDirectoryIfNecessary(string gameId, string gameExeName)
    {
        if (Exists(gameId) && Directory.Exists(Get(gameId))) return true;

        var selectedFolder = fileSelector.PromptUserForGameDirectory(gameExeName);
        if (selectedFolder != null)
        {
            Add(gameId, selectedFolder);
            return true;
        }

        return false;
    }
}
