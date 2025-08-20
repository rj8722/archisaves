using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.Lego;

[SaveHandler(Name = "LEGO Batman 2: DC Super Heroes")]
public class LegoBatman2 : GameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(UserAppData, @"Warner Bros. Interactive Entertainment\LEGO Batman 2\SavedGames");
    }
}
