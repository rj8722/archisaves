using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.MacOS;

[SaveHandler(Name = "Test Game (macOS)", OperatingSystem = OS.MacOS)]
public class _TestGame : MacOSGameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(Paths.UserDocuments, @"Test Game Saves");
    }
}
