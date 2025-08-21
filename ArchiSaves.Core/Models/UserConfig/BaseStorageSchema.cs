using System.Text.Json.Serialization;

namespace ArchiSaves.Core.Models.UserConfig;

[JsonDerivedType(typeof(LocalDiskStorageSchema), "LocalDisk")]
public class BaseStorageSchema
{
}
