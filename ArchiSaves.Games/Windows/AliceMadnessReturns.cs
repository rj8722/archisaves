using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "Alice: Madness Returns", OperatingSystem = OS.Windows)]
public class AliceMadnessReturns : GameSaveDefinitions
{
    private class Retail : StandardFolderSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(UserDocuments, @"My Games\Alice Madness Returns\AliceGame\CheckPoint");
    }
}
