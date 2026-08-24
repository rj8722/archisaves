using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.MacOS;

[SaveHandler(Name = "Test Game (macOS)", OperatingSystem = OS.MacOS)]
public class _TestGame : GameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(UserDocuments, @"Test Game Saves");
    }
}
