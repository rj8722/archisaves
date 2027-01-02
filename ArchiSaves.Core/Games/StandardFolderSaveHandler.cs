using ArchiSaves.Core.Compression;
using System.Text.RegularExpressions;

namespace ArchiSaves.Core.Games;

public abstract class StandardFolderSaveHandler<P> : BaseSaveHandler<P>, ISaveFolderBrowsable where P : class, IEnvironmentPaths
{
    protected abstract string GetSavePath();

    protected virtual string? RegexFilter => null;

    protected virtual string[]? ExtensionsFilter => null;

    protected virtual bool TopLevelOnly => false;

    protected virtual bool CleanupBeforeRestore => false;

    protected Func<FileInfo, bool> GetFileNameFilter()
    {
        if (RegexFilter != null)
        {
            return file => Regex.IsMatch(file.Name, RegexFilter);
        }

        if (ExtensionsFilter != null)
        {
            return file => ExtensionsFilter.Any(ext => ext == file.Extension.ToLower());
        }

        return file => true;
    }

    public override void Backup(IArchiveWriter archiveWriter)
    {
        var savePath = GetSavePath();

        EnsureDirectoryExists(savePath);

        ZipFolderSimple(archiveWriter, savePath, GetFileNameFilter(), TopLevelOnly);
    }

    public override void Restore(IArchiveReader archiveReader)
    {
        var savePath = GetSavePath();

        if (CleanupBeforeRestore && Directory.Exists(savePath))
        {
            Cleanup(new DirectoryInfo(savePath), GetFileNameFilter());
        }

        UnzipFolderSimple(archiveReader, savePath);
    }

    private void Cleanup(DirectoryInfo currentDirectory, Func<FileInfo, bool> filter)
    {
        if (!TopLevelOnly)
        {
            foreach (var directory in currentDirectory.GetDirectories())
                Cleanup(directory, filter);
        }

        foreach (var file in currentDirectory.GetFiles().Where(filter))
            file.Delete();
    }

    public string SaveFolderPath => GetSavePath();
}
