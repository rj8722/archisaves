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

    // Not using a constructor for dependency injection so that subclasses are not forced to declare a constructor
    public void Initialize(EnvironmentConfig environmentConfig, DeviceConfig deviceConfig, UserConfig userConfig)
    {
        this.environmentConfig = environmentConfig;
        this.deviceConfig = deviceConfig;
        this.userConfig = userConfig;

        OnInitialized(this.environmentConfig, this.deviceConfig, this.userConfig);
    }

    // Allow common save handlers access to the private config variables.
    private protected virtual void OnInitialized(EnvironmentConfig environmentConfig, DeviceConfig deviceConfig, UserConfig userConfig) { }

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

    private protected override void OnInitialized(EnvironmentConfig environmentConfig, DeviceConfig deviceConfig, UserConfig userConfig)
    {
        if (environmentConfig.Paths is not P paths)
        {
            throw new InvalidOperationException($"{GetType().Name} requires {typeof(P)}, but received {environmentConfig.Paths.GetType().Name}");
        }

        Paths = paths;
    }
}