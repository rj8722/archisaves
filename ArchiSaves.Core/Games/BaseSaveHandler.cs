using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Configurations;
using ArchiSaves.Core.Games.SaveDetails;

namespace ArchiSaves.Core.Games;

public abstract class BaseSaveHandler
{
    private AppConfig? appConfig;
    private UserConfig? userConfig;

    public void Initialize(AppConfig appConfig, UserConfig userConfig)
    {
        this.appConfig = appConfig;
        this.userConfig = userConfig;
    }

    public string GameId => GetType().DeclaringType!.Name;

    public string GameName => (Attribute.GetCustomAttribute(GetType().DeclaringType!, typeof(SaveHandlerAttribute)) as SaveHandlerAttribute).Name;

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

    protected string SaveSyncAppData => appConfig.AppDataFolder;

    // Folder Locations
    protected string UserDocuments => appConfig.UserDocuments;

    protected string UserAppData => appConfig.UserAppData;

    protected string UserAppDataLocal => appConfig.UserAppDataLocal;

    protected string UserAppDataLocalLow => appConfig.UserAppDataLocalLow;

    protected string UserHome => appConfig.UserProfile;

    protected string SteamCloudFolder(string steamAppId) => appConfig.SteamConfig.GetSteamCloudFolder(userConfig.SteamAccount.Id, steamAppId);

    protected string SteamLocalFolder(string steamAppId) => appConfig.SteamConfig.GetSteamUserdataLocalFolder(userConfig.SteamAccount.Id, steamAppId);

    protected string SteamGameInstallationFolder(string steamAppId) => appConfig.SteamConfig.GetInstallDirectoryFor(steamAppId);

    protected string GogGameInstallationFolder(string gogAppId) => appConfig.GogConfig.GetInstallDirectoryFor(gogAppId);

    protected string UplaySaveFolder(string uplayAppId) => appConfig.UplayConfig.GetUserSaveDirectory(userConfig.UplayAccount.Id, uplayAppId);

    // Public API for usage of appConfig and userConfig for save handler implementations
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
                return appConfig.SteamConfig.IsInstalled;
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
        if (appConfig.GameInstallationsConfig.Exists(gameId))
        {
            gameInstallationDirectory = appConfig.GameInstallationsConfig.Get(gameId);
            return true;
        }

        gameInstallationDirectory = string.Empty;
        return false;
    }

    protected bool CheckForManualGameInstallation(string gameId, string gameExeName) => appConfig.GameInstallationsConfig.PromptUserForGameDirectoryIfNecessary(gameId, gameExeName);

    protected enum Store
    {
        Steam,
        Gog,
        Uplay
    }
}
