using ArchiSaves.Core.Models.ArchiveMetadata;

namespace ArchiSaves.Core.Compression;

public class ArchiveDetailsCollector : BaseArchiveWriter
{
    private readonly List<ArchiveFileInformationSchema> files = [];

    public override void AddFile(string filePath, string entryName)
    {
        var fileInfo = new FileInfo(filePath);

        files.Add(new ArchiveFileInformationSchema()
        {
            Path = entryName,
            LastModified = fileInfo.LastWriteTimeUtc,
            Size = fileInfo.Length
        });
    }

    public ArchiveMetadataSchema GetArchiveDetails() => new ArchiveMetadataSchema()
    {
        Files = files.ToArray()
    };
}
