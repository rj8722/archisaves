using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "Assassin's Creed Syndicate")]
public class AssassinsCreedSyndicate : GameSaveDefinitions
{
    private class Steam : UplayGameSaveHandler
    {
        protected override string GetSavePath() => UplaySaveFolder("1957");
    }

    private class Uplay : UplayGameSaveHandler
    {
        protected override string GetSavePath() => UplaySaveFolder("1875");
    }
}