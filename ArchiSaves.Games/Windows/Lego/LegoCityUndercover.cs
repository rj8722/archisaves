using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.Lego;

[SaveHandler(Name = "LEGO City Undercover", OperatingSystem = OS.Windows)]
public class LegoCityUndercover : WindowsGameSaveDefinitions
{
    private class Steam : SteamGameSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(SteamCloudFolder("578330"), "savedgames");
    }
}
