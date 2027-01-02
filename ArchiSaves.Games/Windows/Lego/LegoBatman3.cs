using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows.Lego;

[SaveHandler(Name = "LEGO Batman 3: Beyond Gotham", OperatingSystem = OS.Windows)]
public class LegoBatman3 : WindowsGameSaveDefinitions
{
    private class Steam : SteamGameSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(SteamCloudFolder("313690"), "savedgames");
    }
}
