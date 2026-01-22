using ArchiSaves.Core.HashValues;

namespace ArchiSaves.Core.Models.ArchiveMetadata;

public class ArchiveMetadataSchema
{
    public HashValue HashValue { get; set; }
    public ArchiveFileInformationSchema[] Files { get; set; }
}
