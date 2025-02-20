namespace ArchiSaves.Core.Models;

public class UserSaveArchiveDetailsV1 : IVersionedDataStructure
{
    public int Version => 1;

    public ArchiveFileInformation[] FileList { get; set; }
}
