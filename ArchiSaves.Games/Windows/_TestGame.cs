using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "Test Game", OperatingSystem = OS.Windows)]
public class _TestGame : WindowsGameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(Paths.UserDocuments, @"Test Game Saves");
    }
}
