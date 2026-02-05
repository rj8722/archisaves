using System.Text.RegularExpressions;

namespace ArchiSaves.Core.Models;

public class StoredArchiveModel
{
    public int Slot { get; set; }
    public required string Format { get; set; }
    public DateTime LastUpdated { get; set; }

    private static readonly Regex archivePattern = new(@"Slot(?<slot>\d+)(?<ext>\..*)");
    public static StoredArchiveModel ParseFileInfo(FileInfo file)
    {
        if (archivePattern.Match(file.Name) is { Success: true } match)
        {
            return new StoredArchiveModel
            {
                Slot = int.Parse(match.Groups["slot"].Value),
                Format = match.Groups["ext"].Value,
                LastUpdated = file.LastWriteTime
            };
        }

        return new StoredArchiveModel { Format = string.Empty };
    }
}
