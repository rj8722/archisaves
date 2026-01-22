using ArchiSaves.Core.Models.ArchiveMetadata;

namespace ArchiSaves.Core.Compression;

public abstract class BaseArchiveWriter : IArchiveWriter
{
    private readonly List<ArchiveFileInformationSchema> files = [];

    public void AddDirectory(string directoryPath, Func<FileInfo, bool> filter) => AddDirectory(directoryPath, filter, false);

    public void AddDirectory(string directoryPath, Func<FileInfo, bool> filter, bool topLevelOnly)
    {
        var rootDirectory = new DirectoryInfo(directoryPath);
        AddDirectory(rootDirectory, rootDirectory, filter, topLevelOnly);
    }

    private void AddDirectory(DirectoryInfo currentDirectory, DirectoryInfo rootDirectory, Func<FileInfo, bool> filter, bool topLevelOnly)
    {
        if (!topLevelOnly)
        {
            foreach (var directory in currentDirectory.GetDirectories())
                AddDirectory(directory, rootDirectory, filter, topLevelOnly);
        }

        foreach (var file in currentDirectory.GetFiles().Where(filter).Where(f => f.Name != "steam_autocloud.vdf"))
            AddFile(file.FullName, file.FullName.Substring(rootDirectory.FullName.Length + 1));
    }

    public virtual void AddFile(string filePath, string entryName)
    {
        var fileInfo = new FileInfo(filePath);

        files.Add(new ArchiveFileInformationSchema()
        {
            Path = entryName,
            LastModified = fileInfo.LastWriteTimeUtc,
            Size = fileInfo.Length
        });
    }

    public ArchiveFileInformationSchema[] GetArchiveDetails() => files.ToArray();
}
