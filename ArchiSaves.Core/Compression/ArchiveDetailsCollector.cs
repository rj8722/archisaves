using ArchiSaves.Core.Models;

namespace ArchiSaves.Core.Compression;

public class ArchiveDetailsCollector : BaseArchiveWriter
{
    private readonly List<ArchiveFileInformation> files = [];

    public override void AddFile(string filePath, string entryName)
    {
        var fileInfo = new FileInfo(filePath);

        files.Add(new ArchiveFileInformation()
        {
            Path = entryName,
            LastModified = fileInfo.LastWriteTimeUtc,
            Size = fileInfo.Length
        });
    }

    public UserSaveArchiveDetailsV1 GetArchiveDetails() => new UserSaveArchiveDetailsV1()
    {
        FileList = files.ToArray()
    };
}
