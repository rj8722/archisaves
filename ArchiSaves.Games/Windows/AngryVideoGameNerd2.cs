using ArchiSaves.Core.Games;

namespace ArchiSaves.Games.Windows;

[SaveHandler(Name = "Angry Video Game Nerd II: ASSimilation", OperatingSystem = OS.Windows)]
public class AngryVideoGameNerd2 : GameSaveDefinitions
{
    private class Retail : StandardFileSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(UserAppDataLocalLow, @"ScrewAttackGames\AVGN2");
        protected override string FileName => "playerInfo.dat";
    }
}
