using ArchiSaves.Core.Configurations;
using System.Reflection;

namespace ArchiSaves.Core.Games;

public abstract class GameSaveDefinitions
{
    public string[] Versions => GetType().GetNestedTypes(BindingFlags.NonPublic).Select(t => t.Name).ToArray();

    public BaseSaveHandler GetVersionInstance(string version, EnvironmentConfig environmentConfig, DeviceConfig deviceConfig, UserConfig userConfig)
    {
        var versionClassType = GetType().GetNestedType(version, BindingFlags.NonPublic);
        var instance = (BaseSaveHandler)Activator.CreateInstance(versionClassType!)!;
        instance.Initialize(environmentConfig, deviceConfig, userConfig);
        return instance;
    }

    public static ImplementedGame[] GetList(Assembly assembly, OS operatingSystem)
    {
        return [.. assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(GameSaveDefinitions))).Select(t => new ImplementedGame(t)).Where(t => t.OperatingSystem == operatingSystem)];
    }
}

public class ImplementedGame(Type gameSaveDefinitionType)
{
    public readonly string Id = gameSaveDefinitionType.Name;
    public readonly string Name = gameSaveDefinitionType.GetCustomAttribute<SaveHandlerAttribute>()?.Name ?? string.Empty;
    public readonly OS OperatingSystem = gameSaveDefinitionType.GetCustomAttribute<SaveHandlerAttribute>()?.OperatingSystem ?? OS.Unknown;
    public readonly string[] Versions = [.. gameSaveDefinitionType.GetNestedTypes(BindingFlags.NonPublic).Select(t => t.Name)];

    public GameSaveDefinitions Instance => (GameSaveDefinitions)Activator.CreateInstance(gameSaveDefinitionType)!;
}