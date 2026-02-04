using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.Lego;

[SaveHandler(Name = "LEGO Harry Potter: Years 1-4", OperatingSystem = OS.Windows)]
public class LegoHarry : GameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(UserAppData, @"WB Games\LEGO® Harry Potter™\SavedGames");
    }
}
