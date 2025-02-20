namespace ArchiSaves.Core.Compression;

public interface ISaveHandlerStreamFactory
{
    SHA1HashValue WithCompressionStream(string gameId, Action<Stream> action);
    void WithDecompressionStream(string gameId, Action<Stream> action);
    void WithReadStream(string gameId, Action<Stream> action);
    void WithWriteStream(string gameId, Action<Stream> action);
}
