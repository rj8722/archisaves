using ArchiSaves.Core.Compression;
using ArchiSaves.Core.HashValues;

namespace ArchiSaves.Core.Storage;

public class LocalDiskStorage(string backupFolder) : IStorage
{
    public void Retrieve(IArchive archive, int slot)
    {
        throw new NotImplementedException();
    }

    public void Store(IArchive archive, int slot, HashValue hashValue)
    {
        var filePath = Path.Combine(backupFolder, GetFinalArchiveName(archive, slot, hashValue));
        using var fileStream = File.Create(filePath);

        archive.WithReadStream(reader => reader.CopyTo(fileStream));
    }

    private string GetFinalArchiveName(IArchive archive, int slot, HashValue hashValue) => $"{archive.SaveId}-Slot{slot}-{hashValue}.{archive.FileExtension}";
}
