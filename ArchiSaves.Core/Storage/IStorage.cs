using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.HashValues;
using ArchiSaves.Core.Models;

namespace ArchiSaves.Core.Storage;

public interface IStorage
{
    Task Store(IArchive archive, int slot, HashValue hashValue);
    Task Retrieve(IArchive archive, int slot);

    Task<SaveId[]> GetList();
    Task<StoredArchiveModel[]> GetStoredArchives(SaveId saveId);
}
