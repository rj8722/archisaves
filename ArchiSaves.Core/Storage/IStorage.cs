using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.HashValues;
using ArchiSaves.Core.Models;
using ArchiSaves.Core.Models.ArchiveMetadata;

namespace ArchiSaves.Core.Storage;

public interface IStorage
{
    Task Store(IArchive archive, int slot, HashValue hashValue);
    Task Retrieve(IArchive archive, int slot);
    Task Delete(SaveId saveId, int? slot);

    Task<SaveId[]> GetList();
    Task<StoredArchiveModel[]> GetStoredArchives(SaveId saveId);
    Task<ArchiveMetadataSchema> GetStoredArchiveMetadata(SaveId saveId, int slot);
}
