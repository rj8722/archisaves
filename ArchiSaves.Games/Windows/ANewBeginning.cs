using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "A New Beginning - Final Cut", OperatingSystem = OS.Windows)]
public class ANewBeginning : WindowsGameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(Paths.UserAppDataLocal, @"Daedalic Entertainment\A New Beginning - Final Cut\Savegames");
    }
}
