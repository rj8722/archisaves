using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.Lego;

[SaveHandler(Name = "LEGO DC Super-Villains", OperatingSystem = OS.Windows)]
public class LegoDCSuperVillains : WindowsGameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(Paths.UserAppData, @"Warner Bros. Interactive Entertainment\LEGO DC Super-villains\SAVEDGAMES");
    }
}
