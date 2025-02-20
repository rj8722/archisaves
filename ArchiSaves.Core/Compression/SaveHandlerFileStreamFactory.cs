using System.Security.Cryptography;
using SharpCompress.Compressors.LZMA;

namespace ArchiSaves.Core.Compression;

public class SaveHandlerFileStreamFactory : ISaveHandlerStreamFactory
{
    private readonly string backupArchivesPath;

    public SaveHandlerFileStreamFactory(string appDataFolder)
    {
        backupArchivesPath = Path.Combine(appDataFolder, "Backups");

        if (!Directory.Exists(backupArchivesPath))
        {
            Directory.CreateDirectory(backupArchivesPath);
        }
    }

    public SHA1HashValue WithCompressionStream(string gameId, Action<Stream> action)
    {
        var filePath = GetZipLzPath(gameId);

        if (File.Exists(filePath)) File.Delete(filePath);

        using var fileStream = File.Create(filePath);
        using var sha1Hash = SHA1.Create();
        using var hashWriter = new CryptoStream(fileStream, sha1Hash, CryptoStreamMode.Write);
        using var lzipStream = new LZipStream(hashWriter, SharpCompress.Compressors.CompressionMode.Compress);

        action(lzipStream);

        lzipStream.Close();
        hashWriter.FlushFinalBlock();

        var sha1String = string.Join("", sha1Hash.Hash.Select(x => x.ToString("x2")));
        return new SHA1HashValue(sha1String);
    }

    public void WithDecompressionStream(string gameId, Action<Stream> action)
    {
        using var fileStream = File.OpenRead(GetZipLzPath(gameId));
        using var lzipStream = new LZipStream(fileStream, SharpCompress.Compressors.CompressionMode.Decompress);

        action(lzipStream);
    }

    public void WithReadStream(string gameId, Action<Stream> action)
    {
        using var fileStream = File.OpenRead(GetZipLzPath(gameId));

        action(fileStream);
    }

    public void WithWriteStream(string gameId, Action<Stream> action)
    {
        using var fileStream = File.OpenWrite(GetZipLzPath(gameId));

        action(fileStream);
    }

    private string GetZipLzPath(string gameId) => Path.Combine(backupArchivesPath, $"{gameId}.zip.lz");
}
