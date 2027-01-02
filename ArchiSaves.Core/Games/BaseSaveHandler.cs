using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Configurations;
using ArchiSaves.Core.Games.SaveDetails;
using ArchiSaves.Core.Models.UserConfig;

namespace ArchiSaves.Core.Games;

public abstract class BaseSaveHandler
{
    private EnvironmentConfig environmentConfig = default!;
    private DeviceConfig deviceConfig = default!;
    private UserConfig userConfig = default!;

    public void Initialize(EnvironmentConfig environmentConfig, DeviceConfig deviceConfig, UserConfig userConfig)
    {
        this.environmentConfig = environmentConfig;
        this.deviceConfig = deviceConfig;
        this.userConfig = userConfig;

        OnInitialized(this.environmentConfig);
    }

    protected virtual void OnInitialized(EnvironmentConfig environmentConfig) { }

    public string GameId => GetType().DeclaringType!.Name;

    public string VersionId => GetType().Name;

    public SaveId SaveId => new(GameId, VersionId, OperatingSystem);

    public string GameName => (Attribute.GetCustomAttribute(GetType().DeclaringType!, typeof(SaveHandlerAttribute)) as SaveHandlerAttribute)!.Name;

    public OS OperatingSystem => (Attribute.GetCustomAttribute(GetType().DeclaringType!, typeof(SaveHandlerAttribute)) as SaveHandlerAttribute)!.OperatingSystem;

    public abstract void Backup(IArchiveWriter archiveWriter);
    public abstract void Restore(IArchiveReader archiveReader);

    public virtual void CheckRequirements() { }

    public virtual ISaveDetails GetDetailedSaveInformation() => new NullDetails();

    protected void ZipFileSimple(IArchiveWriter archiveWriter, string filePath)
    {
        var fileInfo = new FileInfo(filePath);
        archiveWriter.AddFile(fileInfo.FullName, fileInfo.Name);
    }

    protected void ZipFolderSimple(IArchiveWriter archiveWriter, string directoryPath, Func<FileInfo, bool> filter, bool topLevelOnly)
    {
        archiveWriter.AddDirectory(directoryPath, filter, topLevelOnly);
    }

    protected void UnzipFolderSimple(IArchiveReader archiveReader, string directoryPath)
    {
        archiveReader.Extract(directoryPath);
    }

    protected void EnsureDirectoryExists(string directory)
    {
        if (!Directory.Exists(directory))
            throw new Exception("Save folder doesn't exist.");
    }

    protected string SteamCloudFolder(string steamAppId) => environmentConfig.SteamConfig.GetSteamCloudFolder(userConfig.LinkedAccounts[LinkedAccountType.Steam].Id, steamAppId);

    protected string SteamLocalFolder(string steamAppId) => environmentConfig.SteamConfig.GetSteamUserdataLocalFolder(userConfig.LinkedAccounts[LinkedAccountType.Steam].Id, steamAppId);

    protected string SteamGameInstallationFolder(string steamAppId) => environmentConfig.SteamConfig.GetInstallDirectoryFor(steamAppId);

    protected string GogGameInstallationFolder(string gogAppId) => environmentConfig.GogConfig?.GetInstallDirectoryFor(gogAppId) ?? string.Empty;

    protected string UplaySaveFolder(string uplayAppId) => environmentConfig.UplayConfig.GetUserSaveDirectory(userConfig.LinkedAccounts[LinkedAccountType.Uplay].Id, uplayAppId);

    protected void EnsureLinkedAccount(Store store)
    {
        switch (store)
        {
            case Store.Steam:
                userConfig.RequiresSteamAccountLinked();
                break;
            case Store.Gog:
                throw new NotImplementedException();
            case Store.Uplay:
                userConfig.RequiresUplayAccountLinked();
                break;
        }
    }

    protected bool IsApplicationInstalled(Store store)
    {
        switch (store)
        {
            case Store.Steam:
                return environmentConfig.SteamConfig.IsInstalled;
            case Store.Gog:
                throw new NotImplementedException();
            case Store.Uplay:
                throw new NotImplementedException();
            default:
                return false;
        }
    }

    protected bool TryGetManualGameInstallation(string gameId, out string gameInstallationDirectory)
    {
        if (deviceConfig.GameInstallationsConfig.Exists(gameId))
        {
            gameInstallationDirectory = deviceConfig.GameInstallationsConfig.Get(gameId);
            return true;
        }

        gameInstallationDirectory = string.Empty;
        return false;
    }

    protected bool CheckForManualGameInstallation(string gameId) => deviceConfig.GameInstallationsConfig.PromptUserForGameDirectoryIfNecessary(gameId);

    protected enum Store
    {
        Steam,
        Gog,
        Uplay
    }
}

public abstract class BaseSaveHandler<P> : BaseSaveHandler where P : class, IEnvironmentPaths
{
    protected P Paths { get; private set; } = default!;

    protected override void OnInitialized(EnvironmentConfig environmentConfig)
    {
        if (environmentConfig.Paths is not P paths)
        {
            throw new InvalidOperationException($"{GetType().Name} requires {typeof(P)}, but received {environmentConfig.Paths.GetType().Name}");
        }

        Paths = paths;
    }
}