using System.Text.Json.Serialization;

namespace ArchiSaves.Core.Models.UserConfig;

[JsonDerivedType(typeof(LocalDiskStorageSchema), "LocalDisk")]
public class BaseStorageSchema
{
    public virtual string GetStorageTypeName() => "Unknown";

    public virtual IEnumerable<(string Label, string Value)> GetValues() => [];
}
