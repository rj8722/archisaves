using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.AssassinsCreed;

[SaveHandler(Name = "Assassin's Creed IV: Black Flag", OperatingSystem = OS.Windows)]
public class AssassinsCreed4BlackFlag : WindowsGameSaveDefinitions
{
    private class Steam : UplayGameSaveHandler
    {
        protected override string GetSavePath() => UplaySaveFolder("437");
    }

    private class Uplay : UplayGameSaveHandler
    {
        protected override string GetSavePath() => UplaySaveFolder("273");
    }
}