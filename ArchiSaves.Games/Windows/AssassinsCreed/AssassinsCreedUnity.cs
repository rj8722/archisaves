using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.AssassinsCreed;

[SaveHandler(Name = "Assassin's Creed Unity")]
public class AssassinsCreedUnity : GameSaveDefinitions
{
    private class Steam : UplayGameSaveHandler
    {
        protected override string GetSavePath() => UplaySaveFolder("857");
    }

    private class Uplay : UplayGameSaveHandler
    {
        protected override string GetSavePath() => UplaySaveFolder("720");
    }
}