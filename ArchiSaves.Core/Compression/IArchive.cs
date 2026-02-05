using ArchiSaves.Core.Games;
using ArchiSaves.Core.HashValues;
using ArchiSaves.Core.Models.ArchiveMetadata;
using System.Security.Cryptography;

namespace ArchiSaves.Core.Compression;

public interface IArchive
{
    void WithArchiveReader(Action<IArchiveReader> action);
    HashValue WithArchiveWriter(Action<IArchiveWriter> action, HashAlgorithm hash);
    void WithReadStream(Action<Stream> action);
    void WithWriteStream(Action<Stream> action);

    string FileExtension { get; }
    SaveId SaveId { get; }
    ArchiveFileInformationSchema[] Files { get; }

    string GetFinalArchiveName(int slot) => $"Slot{slot:000}.{FileExtension}";
}
