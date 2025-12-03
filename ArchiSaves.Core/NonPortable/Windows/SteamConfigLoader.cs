using ArchiSaves.Core.Configurations;
using Microsoft.Win32;

namespace ArchiSaves.Core.NonPortable.Windows;

public class SteamConfigLoader : IConfigLoader<SteamConfig>
{
    public SteamConfig Get()
    {
        if (!OperatingSystem.IsWindows())
        {
            return SteamConfig.Empty;
        }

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
}
