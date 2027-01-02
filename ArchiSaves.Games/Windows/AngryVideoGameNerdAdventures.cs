using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "Angry Video Game Nerd Adventures", OperatingSystem = OS.Windows)]
public class AngryVideoGameNerdAdventures : WindowsGameSaveDefinitions
{
    private class Retail : StandardFileSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(Paths.UserAppData, "MMFApplications");
        protected override string FileName => "avgn.ini";
    }
}
