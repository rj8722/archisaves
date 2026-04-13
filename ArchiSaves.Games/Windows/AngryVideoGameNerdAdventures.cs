using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "Angry Video Game Nerd Adventures", OperatingSystem = OS.Windows)]
public class AngryVideoGameNerdAdventures : GameSaveDefinitions
{
    private class Retail : StandardFileSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(UserAppData, "MMFApplications");
        protected override string FileName => "avgn.ini";
    }
}
