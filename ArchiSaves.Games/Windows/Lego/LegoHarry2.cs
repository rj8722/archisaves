using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.Lego;

[SaveHandler(Name = "LEGO Harry Potter: Years 5-7", OperatingSystem = OS.Windows)]
public class LegoHarry2 : WindowsGameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(Paths.UserAppData, @"WB Games\LEGO Harry Potter 2\SavedGames");
    }
}
