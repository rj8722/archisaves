using ArchiSaves.Core.Compression;

namespace ArchiSaves.Core.Storage;

public interface IStorage
{
    void Store(IArchive archive, int slot, SHA1HashValue hashValue);
    void Retrieve(IArchive archive, int slot);
}
