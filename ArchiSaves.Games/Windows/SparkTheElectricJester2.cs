using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "Spark the Electric Jester 2", OperatingSystem = OS.Windows)]
public class SparkTheElectricJester2 : WindowsGameSaveDefinitions
{
    private class Retail : WindowsRegistrySaveHandler
    {
        protected override string RegistryKey => @"HKCU\SOFTWARE\Feperd Games\Spark the Electric Jester 2";
    }
}
