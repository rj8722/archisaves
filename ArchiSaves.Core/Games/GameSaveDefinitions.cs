namespace ArchiSaves.Core.Games;

public interface IGameSaveDefinitions;

public abstract class GameSaveDefinitions<P> : IGameSaveDefinitions where P : class, IEnvironmentPaths
{
    protected abstract class BaseSaveHandler : BaseSaveHandler<P>;
    protected abstract class StandardFileSaveHandler : StandardFileSaveHandler<P>;
    protected abstract class StandardFolderSaveHandler : StandardFolderSaveHandler<P>;
    protected abstract class SmartGameInstallSaveHandler : SmartGameInstallSaveHandler<P>;
    protected abstract class SteamGameSaveHandler : SteamGameSaveHandler<P>;
    protected abstract class UplayGameSaveHandler : UplayGameSaveHandler<P>;
}

public abstract class WindowsGameSaveDefinitions : GameSaveDefinitions<IWindowsEnvironmentPaths>
{
    protected abstract class WindowsRegistrySaveHandler : WindowsRegistrySaveHandler<IWindowsEnvironmentPaths>;
}

public abstract class MacOSGameSaveDefinitions : GameSaveDefinitions<IMacOSEnvironmentPaths>
{
}