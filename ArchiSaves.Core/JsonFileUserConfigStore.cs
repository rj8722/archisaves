using System.Text.Json;
using ArchiSaves.Core.Models.UserConfig;

namespace ArchiSaves.Core;

public class JsonFileUserConfigStore : IUserConfigStore
{
    private static readonly JsonSerializerOptions jsonOptions = new() { WriteIndented = true };
    private readonly string configFilePath;

    public JsonFileUserConfigStore(IEnvironmentPaths paths)
    {
        configFilePath = Path.Combine(paths.ArchiSavesApplicationData, "userconfig.json");
    }

    public UserConfigSchema? Load()
    {
        try
        {
            using var stream = File.OpenRead(configFilePath);
            return JsonSerializer.Deserialize<UserConfigSchema>(stream, jsonOptions);
        }
        catch (Exception) { }

        return null;
    }

    public void Save(UserConfigSchema userConfigSchema)
    {
        using var stream = File.Create(configFilePath);
        JsonSerializer.Serialize(stream, userConfigSchema, jsonOptions);
    }
}
