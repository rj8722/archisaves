using ArchiSaves.Core.Exceptions;
using ArchiSaves.Core.Models.UserConfig;

namespace ArchiSaves.Core.Configurations;

public class SteamConfig(bool isInstalled, string installPath, string[] libraryFolders)
{
    public bool IsInstalled { get; } = isInstalled;
    public string InstallPath { get; } = installPath;
    public string[] LibraryFolders { get; } = libraryFolders;

    public string GetSteamCloudFolder(string userId, string appId) => Path.Combine(InstallPath, "userdata", userId, appId, "remote");

    public string GetSteamUserdataLocalFolder(string userId, string appId) => Path.Combine(InstallPath, "userdata", userId, appId, "local");

    public string GetInstallDirectoryFor(string appId)
    {
        foreach (var library in LibraryFolders)
        {
            var gameManifestFile = Path.Combine(library, $"appmanifest_{appId}.acf");

            if (!File.Exists(gameManifestFile)) continue;

            var rootKey = new VDFDocument(gameManifestFile).Load();
            var appStateKey = rootKey["AppState"] as Dictionary<string, object> ?? throw new InvalidOperationException("Error while reading AppState key.");

            return Path.Combine(library, "common", appStateKey["installdir"] as string ?? throw new InvalidOperationException("Error while reading installdir."));
        }

        throw new SteamGameInstallNotFoundException("Game installation directory could not be found.");
    }

    public LinkedAccountSchema[] FindLinkableAccounts()
    {
        var offset = 76561197960265728L;
        var accountsRootKey = new VDFDocument(Path.Combine(InstallPath, "config", "loginusers.vdf")).Load();
        var accounts = accountsRootKey["users"] as Dictionary<string, object>;

        return accounts?.Select(a =>
        {
            var details = a.Value as Dictionary<string, object>;
            return new LinkedAccountSchema()
            {
                AccountType = LinkedAccountType.Steam,
                AccountId = (long.Parse(a.Key) - offset).ToString(),
                AccountDisplayName = details?["AccountName"] as string ?? string.Empty
            };
        }).ToArray() ?? [];
    }

    public static SteamConfig Empty => new(false, string.Empty, []);
}