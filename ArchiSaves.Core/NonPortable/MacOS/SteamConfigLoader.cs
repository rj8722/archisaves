using ArchiSaves.Core.Configurations;

namespace ArchiSaves.Core.NonPortable.MacOS;

public class SteamConfigLoader(IEnvironmentPathsResolver environmentPathsResolver) : IConfigLoader<SteamConfig>
{
    public SteamConfig Get()
    {
        if (!OperatingSystem.IsMacOS())
        {
            return SteamConfig.Empty;
        }

        var installPath = Path.Combine(environmentPathsResolver.GetPath(EnvironmentPath.UserHome),
            "Library/Application Support/Steam");
        var isInstalled = Directory.Exists(installPath);
        var libraryFolders = new List<string>();

        if (isInstalled)
        {
            var libraryFoldersRootKey =
                new VDFDocument(Path.Combine(installPath, "config/libraryfolders.vdf")).Load();
            var folders = libraryFoldersRootKey["libraryfolders"] as Dictionary<string, object>;

            libraryFolders.AddRange(
                folders.Where(p => int.TryParse(p.Key, out int _)).Select(p =>
                    Path.Combine(((p.Value as Dictionary<string, object>)["path"] as string), "steamapps"))
            );
        }

        return new SteamConfig(isInstalled, installPath, libraryFolders.ToArray());
    }
}
