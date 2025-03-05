
using ArchiSaves.Core.Compression;

namespace ArchiSaves.Core.Storage;

public class LocalDiskStorage(string backupFolder) : IStorage
{
    public void Retrieve(IArchive archive, int slot)
    {
        throw new NotImplementedException();
    }

    public void Store(IArchive archive, int slot, SHA1HashValue hashValue)
    {
        var filePath = Path.Combine(backupFolder, GetFinalArchiveName(archive, slot));
        using var fileStream = File.Create(filePath);

        archive.WithReadStream(reader => reader.CopyTo(fileStream));
    }

    private string GetFinalArchiveName(IArchive archive, int slot) => $"{archive.SaveId}-Slot{slot}.{archive.FileExtension}";
}
