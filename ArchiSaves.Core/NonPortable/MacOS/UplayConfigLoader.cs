using ArchiSaves.Core.Configurations;

namespace ArchiSaves.Core.NonPortable.MacOS;

public class UplayConfigLoader : IConfigLoader<UplayConfig>
{
    public UplayConfig Get() => UplayConfig.Empty;
}
