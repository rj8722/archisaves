
namespace ArchiSaves.Core.Compression;

public class ZipArchive(string saveId, string backupArchivesPath) : IArchive
{
    public string SaveId => saveId;
    public string FileExtension => "zip";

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

    public void WithArchiveWriter(Action<IArchiveWriter> action)
    {
        using var bufferStream = new MemoryStream();

        using (var archive = new MemoryZipWriter(bufferStream, true))
        {
            action(archive);
        }
        bufferStream.Seek(0, SeekOrigin.Begin);

        WithWriteStream(bufferStream.CopyTo);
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

    private string GetZipLzPath() => Path.Combine(backupArchivesPath, $"{SaveId}.{FileExtension}");
}
