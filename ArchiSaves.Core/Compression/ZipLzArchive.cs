using ArchiSaves.Core.Games;
using ArchiSaves.Core.HashValues;
using ArchiSaves.Core.Models.ArchiveMetadata;
using SharpCompress.Compressors.LZMA;
using System.Security.Cryptography;

namespace ArchiSaves.Core.Compression;

public class ZipLzArchive(SaveId saveId, string backupArchivesPath) : IArchive
{
    public SaveId SaveId => saveId;
    public string FileExtension => "zip.lz";

    public ArchiveFileInformationSchema[] Files { get; private set; } = [];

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

    public HashValue WithArchiveWriter(Action<IArchiveWriter> action, HashAlgorithm hash)
    {
        using var bufferStream = new MemoryStream();

        using (var archive = new MemoryZipWriter(bufferStream, false))
        {
            action(archive);

            Files = archive.GetArchiveDetails();
        }
        bufferStream.Seek(0, SeekOrigin.Begin);

        return WithCompressionStream(bufferStream.CopyTo, hash);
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

    private HashValue WithCompressionStream(Action<Stream> action, HashAlgorithm hash)
    {
        var filePath = GetZipLzPath();

        if (File.Exists(filePath)) File.Delete(filePath);

        using var fileStream = File.Create(filePath);
        using var hashWriter = new CryptoStream(fileStream, hash, CryptoStreamMode.Write);
        using var lzipStream = LZipStream.Create(hashWriter, SharpCompress.Compressors.CompressionMode.Compress);

        action(lzipStream);

        lzipStream.Close();
        hashWriter.FlushFinalBlock();

        return HashValue.Create(hash);
    }

    private void WithDecompressionStream(Action<Stream> action)
    {
        using var fileStream = File.OpenRead(GetZipLzPath());
        using var lzipStream = LZipStream.Create(fileStream, SharpCompress.Compressors.CompressionMode.Decompress);

        action(lzipStream);
    }

    private string GetZipLzPath() => Path.Combine(backupArchivesPath, $"{SaveId}.{FileExtension}");
}
