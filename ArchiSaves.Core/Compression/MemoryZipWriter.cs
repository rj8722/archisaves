using System.IO.Compression;

namespace ArchiSaves.Core.Compression;

public class MemoryZipWriter(MemoryStream inputStream, bool useCompression) : BaseArchiveWriter, IDisposable
{
    private readonly System.IO.Compression.ZipArchive archive = new(inputStream, ZipArchiveMode.Create, true);
    private readonly CompressionLevel compressionLevel = useCompression ? CompressionLevel.SmallestSize : CompressionLevel.NoCompression;

    public override void AddFile(string filePath, string entryName)
    {
        base.AddFile(filePath, entryName);

        _ = archive.CreateEntryFromFile(filePath, entryName, compressionLevel);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            archive.Dispose();
        }
    }
}
