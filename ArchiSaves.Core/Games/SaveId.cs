namespace ArchiSaves.Core.Games;

public class SaveId
{
    public string GameId { get; }
    public string VersionId { get; }
    public OS OperatingSystem { get; }

    public SaveId(string gameId, string versionId, OS operatingSystem)
    {
        GameId = gameId;
        VersionId = versionId;
        OperatingSystem = operatingSystem;
    }

    public SaveId(string value)
    {
        GameId = string.Empty;
        VersionId = string.Empty;
        OperatingSystem = OS.Unknown;

        if (value.Split('-') is [var gameId, var versionId, var operationSystem])
        {
            GameId = gameId;
            VersionId = versionId;
            OperatingSystem = Enum.TryParse(operationSystem, out OS os) ? os : OS.Unknown;
        }
    }

    public override string ToString() => $"{GameId}-{VersionId}-{OperatingSystem}";
}
