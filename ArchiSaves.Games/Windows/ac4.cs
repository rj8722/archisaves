using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "Assassin's Creed IV: Black Flag")]
public class ac4 : GameSaveDefinitions
{
    private class Standard : UplayGameSaveHandler
    {
        protected override string GetSavePath() => UplaySaveFolder("273");
    }
}