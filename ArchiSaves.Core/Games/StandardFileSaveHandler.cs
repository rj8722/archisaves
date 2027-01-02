using ArchiSaves.Core.Compression;

namespace ArchiSaves.Core.Games;

public abstract class StandardFileSaveHandler<P> : BaseSaveHandler<P> where P : class, IEnvironmentPaths
{
    protected abstract string GetSavePath();
    protected abstract string FileName { get; }

    public override void Backup(IArchiveWriter archiveWriter)
    {
        EnsureDirectoryExists(GetSavePath());

        ZipFileSimple(archiveWriter, Path.Combine(GetSavePath(), FileName));
    }

    public override void Restore(IArchiveReader archiveReader)
    {
        UnzipFolderSimple(archiveReader, GetSavePath());
    }
}
