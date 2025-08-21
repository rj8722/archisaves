namespace ArchiSaves.Core.Models.UserConfig;

public class LocalDiskStorageSchema : BaseStorageSchema
{
    public required string Path { get; set; }
}
