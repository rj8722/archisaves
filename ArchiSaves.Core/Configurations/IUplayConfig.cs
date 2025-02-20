namespace ArchiSaves.Core.Configurations;

public interface IUplayConfig
{
    string InstallPath { get; }
    bool IsInstalled { get; }

    string GetUserSaveDirectory(string userId, string gameId);
}
