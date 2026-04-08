using System.IO.Compression;

namespace ArchiSaves.Core.Compression;

public class MemoryZipReader(Stream inputStream) : IArchiveReader, IDisposable
{
    private readonly System.IO.Compression.ZipArchive archive = new(inputStream, ZipArchiveMode.Read, true);

    public void Extract(string directoryPath)
    {
        ArgumentNullException.ThrowIfNull(directoryPath);

        var directoryInfo = Directory.CreateDirectory(directoryPath);
        var destFullPath = directoryInfo.FullName;

        foreach (var entry in archive.Entries)
        {
            var entryFullPath = Path.GetFullPath(Path.Combine(destFullPath, entry.FullName));

            if (!entryFullPath.StartsWith(destFullPath, StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException("Archive contains an invalid entry.");
            }

            if (Path.GetFileName(entryFullPath).Length == 0)
            {
                if (entry.Length != 0L)
                {
                    throw new IOException("Archive is invalid.");
                }
                Directory.CreateDirectory(entryFullPath);
            }
            else
            {
                Directory.CreateDirectory(Path.GetDirectoryName(entryFullPath)!);
                entry.ExtractToFile(entryFullPath, overwrite: true);
            }
        }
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
