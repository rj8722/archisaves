using ArchiSaves.Core.Models.UserConfig;

namespace ArchiSaves.Core;

public interface IUserConfigStore
{
    UserConfigSchema? Load();
    void Save(UserConfigSchema userConfigSchema);
}