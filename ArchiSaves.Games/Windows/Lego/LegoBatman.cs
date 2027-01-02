using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.Lego;

[SaveHandler(Name = "LEGO Batman: The Videogame", OperatingSystem = OS.Windows)]
public class LegoBatman : WindowsGameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(Paths.UserAppDataLocal, @"Warner Bros. Interactive Entertainment\LEGO Batman\Saved Games");
    }
}
