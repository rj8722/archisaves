using ArchiSaves.Core.Compression;
using ArchiSaves.Core.HashValues;

namespace ArchiSaves.Core.Storage;

public interface IStorage
{
    void Store(IArchive archive, int slot, HashValue hashValue);
    void Retrieve(IArchive archive, int slot);
}
