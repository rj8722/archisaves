using ArchiSaves.Core.Compression;
using ArchiSaves.Core.HashValues;
using ArchiSaves.Core.Models.ArchiveMetadata;
using System.Text.Json;

namespace ArchiSaves.Core.Storage;

public class LocalDiskStorage(string backupFolder) : IStorage
{
    private static readonly JsonSerializerOptions jsonOptions = new() { WriteIndented = true };

    public void Retrieve(IArchive archive, int slot)
    {
        throw new NotImplementedException();
    }

    public void Store(IArchive archive, int slot, HashValue hashValue)
    {
        var saveFolderPath = Directory.CreateDirectory(Path.Combine(backupFolder, archive.SaveId));

        var filePath = Path.Combine(saveFolderPath.FullName, GetFinalArchiveName(archive, slot));
        using var fileStream = File.Create(filePath);

        archive.WithReadStream(reader => reader.CopyTo(fileStream));

        var metadataFilePath = $"{filePath}.json";
        var archiveMetadata = new ArchiveMetadataSchema
        {
            HashValue = hashValue,
            Files = archive.Files
        };

        File.WriteAllText(metadataFilePath, JsonSerializer.Serialize(archiveMetadata, jsonOptions));
    }

    private static string GetFinalArchiveName(IArchive archive, int slot) => $"Slot{slot:000}.{archive.FileExtension}";
}
