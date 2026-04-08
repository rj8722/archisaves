using ArchiSaves.Core.Configurations;
using Microsoft.Win32;

namespace ArchiSaves.Core.NonPortable.Windows;

public class UplayConfigLoader : IConfigLoader<UplayConfig>
{
    public UplayConfig Get()
    {
        if (!OperatingSystem.IsWindows())
        {
            return UplayConfig.Empty;
        }

        var isInstalled = false;
        var installPath = string.Empty;

        using (var HKLM32 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
        {
            var uplayRegistryKey = HKLM32.OpenSubKey(@"Software\Ubisoft\Launcher");

            if (uplayRegistryKey != null && uplayRegistryKey.GetValue("InstallDir") is string path)
            {
                isInstalled = true;
                installPath = path;
                uplayRegistryKey.Close();
            }
        }

        return new UplayConfig(isInstalled, installPath);
    }
}
