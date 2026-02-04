using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.HashValues;

namespace ArchiSaves.Core.Storage;

public interface IStorage
{
    Task Store(IArchive archive, int slot, HashValue hashValue);
    Task Retrieve(IArchive archive, int slot);

    Task<SaveId[]> GetList();
}
