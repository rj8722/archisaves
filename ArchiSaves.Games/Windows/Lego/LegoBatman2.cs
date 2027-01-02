using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.Lego;

[SaveHandler(Name = "LEGO Batman 2: DC Super Heroes", OperatingSystem = OS.Windows)]
public class LegoBatman2 : WindowsGameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(Paths.UserAppData, @"Warner Bros. Interactive Entertainment\LEGO Batman 2\SavedGames");
    }
}
