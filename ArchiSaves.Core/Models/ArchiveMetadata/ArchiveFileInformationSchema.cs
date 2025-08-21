namespace ArchiSaves.Core.Models.ArchiveMetadata;

public class ArchiveFileInformationSchema
{
    public string Path { get; set; }
    public DateTime LastModified { get; set; }
    public long Size { get; set; }
}
