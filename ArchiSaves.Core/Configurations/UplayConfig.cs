namespace ArchiSaves.Core.Configurations;

public class UplayConfig(bool isInstalled, string installPath)
{
    public bool IsInstalled { get; } = isInstalled;
    public string InstallPath { get; } = installPath;

    public string GetUserSaveDirectory(string userId, string gameId) => Path.Combine(InstallPath, "savegames", userId, gameId);

    public static UplayConfig Empty => new(false, string.Empty);
}