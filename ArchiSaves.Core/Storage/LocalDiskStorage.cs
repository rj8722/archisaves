using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.HashValues;
using ArchiSaves.Core.Models;
using ArchiSaves.Core.Models.ArchiveMetadata;
using System.Text.Json;

namespace ArchiSaves.Core.Storage;

public class LocalDiskStorage : IStorage
{
    private static readonly JsonSerializerOptions jsonOptions = new() { WriteIndented = true };

    private readonly string backupFolder;

    private readonly Func<SaveId[]> getListFunc;
    private Lazy<SaveId[]> listCache;

    public LocalDiskStorage(string backupFolder)
    {
        this.backupFolder = backupFolder;

        getListFunc = () => [.. new DirectoryInfo(backupFolder).GetDirectories().Select(d => new SaveId(d.Name))];
        listCache = new(getListFunc);
    }

    public Task Retrieve(IArchive archive, int slot)
    {
        throw new NotImplementedException();
    }

    public Task Store(IArchive archive, int slot, HashValue hashValue)
    {
        var saveFolderPath = Directory.CreateDirectory(Path.Combine(backupFolder, archive.SaveId.ToString()));

        var filePath = Path.Combine(saveFolderPath.FullName, archive.GetFinalArchiveName(slot));
        using var fileStream = File.Create(filePath);

        archive.WithReadStream(reader => reader.CopyTo(fileStream));

        var metadataFilePath = $"{filePath}.json";
        var archiveMetadata = new ArchiveMetadataSchema
        {
            HashValue = hashValue,
            Files = archive.Files
        };

        File.WriteAllText(metadataFilePath, JsonSerializer.Serialize(archiveMetadata, jsonOptions));

        ResetCache();

        return Task.CompletedTask;
    }

    public Task<SaveId[]> GetList() => Task.FromResult(listCache.Value);

    public Task<StoredArchiveModel[]> GetStoredArchives(SaveId saveId) =>
        Task.FromResult(new DirectoryInfo(Path.Combine(backupFolder, saveId.ToString()))
            .EnumerateFiles()
            .Where(f => !f.Name.EndsWith(".json", StringComparison.InvariantCultureIgnoreCase))
            .Select(StoredArchiveModel.ParseFileInfo)
            .ToArray());

    private void ResetCache()
    {
        listCache = new(getListFunc);
    }
}
