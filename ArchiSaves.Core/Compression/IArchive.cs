namespace ArchiSaves.Core.Compression;

public interface IArchive
{
    void WithArchiveReader(Action<IArchiveReader> action);
    void WithArchiveWriter(Action<IArchiveWriter> action);
    void WithReadStream(Action<Stream> action);
    void WithWriteStream(Action<Stream> action);

    string FileExtension { get; }
    string SaveId { get; }
}
