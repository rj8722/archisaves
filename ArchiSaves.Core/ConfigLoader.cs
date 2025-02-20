using ArchiSaves.Core.Configurations;
using Microsoft.Win32;

namespace ArchiSaves.Core;

public static class ConfigLoader
{
    public static SteamConfig GetSteamConfig(IEnvironmentPathsResolver environmentPathsResolver)
    {
        if (OperatingSystem.IsWindows())
        {
            var isInstalled = false;
            var installPath = string.Empty;
            var libraryFolders = new List<string>();

            using (var HKLM32 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
            {
                var steamRegistryKey = HKLM32.OpenSubKey(@"Software\Valve\Steam", false);
                if (steamRegistryKey != null)
                {
                    isInstalled = true;
                    installPath = steamRegistryKey.GetValue("InstallPath") as string;
                    steamRegistryKey.Close();

                    libraryFolders.Add(Path.Combine(installPath, "steamapps"));

                    var libraryFoldersRootKey =
                        new VDFDocument(Path.Combine(installPath, @"steamapps\libraryfolders.vdf")).Load();
                    var folders = libraryFoldersRootKey["libraryfolders"] as Dictionary<string, object>;

                    libraryFolders.AddRange(
                        folders.Where(p => int.TryParse(p.Key, out int _)).Select(p =>
                            Path.Combine(((p.Value as Dictionary<string, object>)["path"] as string).Replace(@"\\", @"\"),
                                "steamapps"))
                    );
                }
            }

            return new SteamConfig(isInstalled, installPath, libraryFolders.ToArray());
        }

        if (OperatingSystem.IsMacOS())
        {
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

        return new SteamConfig(false, string.Empty, []);
    }
}