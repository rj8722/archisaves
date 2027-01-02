using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.AssassinsCreed;

[SaveHandler(Name = "Assassin's Creed Syndicate", OperatingSystem = OS.Windows)]
public class AssassinsCreedSyndicate : WindowsGameSaveDefinitions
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