using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "Alice: Madness Returns", OperatingSystem = OS.Windows)]
public class AliceMadnessReturns : WindowsGameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(Paths.UserDocuments, @"My Games\Alice Madness Returns\AliceGame\CheckPoint");
    }
}
