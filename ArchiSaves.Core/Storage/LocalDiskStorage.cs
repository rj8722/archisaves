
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
        throw new NotImplementedException();
    }
}
