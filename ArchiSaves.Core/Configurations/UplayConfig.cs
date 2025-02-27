using Microsoft.Win32;

namespace ArchiSaves.Core.Configurations;

public class UplayConfig : IUplayConfig
{
    public bool IsInstalled { get; }
    public string InstallPath { get; }

    public UplayConfig(bool isInstalled, string installPath)
    {
        IsInstalled = isInstalled;
        InstallPath = installPath;
    }

    public string GetUserSaveDirectory(string userId, string gameId) => Path.Combine(InstallPath, "savegames", userId, gameId);

    public static UplayConfig Load()
    {
        var isInstalled = false;
        var installPath = string.Empty;

        using (var HKLM32 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
        {
            var uplayRegistryKey = HKLM32.OpenSubKey(@"Software\Ubisoft\Launcher");

            if (uplayRegistryKey != null)
            {
                isInstalled = true;
                installPath = uplayRegistryKey.GetValue("InstallDir") as string;
                uplayRegistryKey.Close();
            }
        }

        return new UplayConfig(isInstalled, installPath);
    }
}