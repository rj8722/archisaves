namespace ArchiSaves.Core.Models.UserConfig;

public class LocalDiskStorageSchema : BaseStorageSchema
{
    public required string Path { get; set; }

    public override string GetStorageTypeName() => "Local Disk";

    public override IEnumerable<(string Label, string Value)> GetValues()
    {
        yield return ("Destination Path", Path);
    }
}
