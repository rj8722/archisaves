using ArchiSaves.Core.Games;
using ArchiSaves.Core.HashValues;
using ArchiSaves.Core.Models.ArchiveMetadata;
using System.Security.Cryptography;

namespace ArchiSaves.Core.Compression;

public class ZipArchive(SaveId saveId, string backupArchivesPath) : IArchive
{
    public SaveId SaveId => saveId;
    public string FileExtension => "zip";

    public ArchiveFileInformationSchema[] Files { get; private set; } = [];

    public void WithArchiveReader(Action<IArchiveReader> action)
    {
        using var bufferStream = new MemoryStream();

        WithReadStream(reader =>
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

        using (var archive = new MemoryZipWriter(bufferStream, true))
        {
            action(archive);

            Files = archive.GetArchiveDetails();
        }
        bufferStream.Seek(0, SeekOrigin.Begin);

        using var hashReader = new CryptoStream(bufferStream, hash, CryptoStreamMode.Read);

        WithWriteStream(hashReader.CopyTo);

        return HashValue.Create(hash);
    }

    public void WithReadStream(Action<Stream> action)
    {
        using var fileStream = File.OpenRead(GetZipPath());

        action(fileStream);
    }

    public void WithWriteStream(Action<Stream> action)
    {
        using var fileStream = File.OpenWrite(GetZipPath());

        action(fileStream);
    }

    private string GetZipPath() => Path.Combine(backupArchivesPath, $"{SaveId}.{FileExtension}");
}
