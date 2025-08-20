using System.Text.Json.Serialization;

namespace ArchiSaves.Core.Models.DeviceConfigJson;

[JsonDerivedType(typeof(LocalDiskStorageSchema), "LocalDisk")]
public class BaseStorageSchema
{
}
