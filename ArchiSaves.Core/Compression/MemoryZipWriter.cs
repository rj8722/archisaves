using System.IO.Compression;

namespace ArchiSaves.Core.Compression;

public class MemoryZipWriter(MemoryStream inputStream) : BaseArchiveWriter, IDisposable
{
    public event EventHandler<MemoryZipWriterEntryAddedEventArgs>? EntryAdded;

    private readonly ZipArchive archive = new(inputStream, ZipArchiveMode.Create, true);

    public override void AddFile(string filePath, string entryName)
    {
        var entry = archive.CreateEntryFromFile(filePath, entryName, CompressionLevel.NoCompression);

        EntryAdded?.Invoke(this, new MemoryZipWriterEntryAddedEventArgs(entry));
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

public class MemoryZipWriterEntryAddedEventArgs(ZipArchiveEntry archiveEntry) : EventArgs
{
    public ZipArchiveEntry ArchiveEntry { get; } = archiveEntry;
}
