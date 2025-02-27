
using SharpCompress.Compressors.LZMA;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace ArchiSaves.Core.Compression;

public class ZipLzArchive(string saveId, string backupArchivesPath) : IArchive
{
    public string SaveId => saveId;
    public string FileExtension => "zip.lz";

    public void WithArchiveReader(Action<IArchiveReader> action)
    {
        using var bufferStream = new MemoryStream();

        WithDecompressionStream(reader =>
        {
            reader.CopyTo(bufferStream);
        });
        bufferStream.Seek(0, SeekOrigin.Begin);

        using var archive = new MemoryZipReader(bufferStream);

        action(archive);
    }

    public void WithArchiveWriter(Action<IArchiveWriter> action)
    {
        using var bufferStream = new MemoryStream();

        using (var archive = new MemoryZipWriter(bufferStream, false))
        {
            action(archive);
        }
        bufferStream.Seek(0, SeekOrigin.Begin);

        var sha1Hash = WithCompressionStream(bufferStream.CopyTo);
    }

    public void WithReadStream(Action<Stream> action)
    {
        using var fileStream = File.OpenRead(GetZipLzPath());

        action(fileStream);
    }

    public void WithWriteStream(Action<Stream> action)
    {
        using var fileStream = File.OpenWrite(GetZipLzPath());

        action(fileStream);
    }

    private SHA1HashValue WithCompressionStream(Action<Stream> action)
    {
        var filePath = GetZipLzPath();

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

    private void WithDecompressionStream(Action<Stream> action)
    {
        using var fileStream = File.OpenRead(GetZipLzPath());
        using var lzipStream = new LZipStream(fileStream, SharpCompress.Compressors.CompressionMode.Decompress);

        action(lzipStream);
    }

    private string GetZipLzPath() => Path.Combine(backupArchivesPath, $"{SaveId}.{FileExtension}");
}
