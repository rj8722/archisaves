using ArchiSaves.Core.HashValues;

namespace ArchiSaves.Core.Models.ArchiveMetadata;

public class ArchiveMetadataSchema
{
    public required HashValue HashValue { get; set; }
    public required ArchiveFileInformationSchema[] Files { get; set; }
}
