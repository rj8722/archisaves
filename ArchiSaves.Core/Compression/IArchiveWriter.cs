using ArchiSaves.Core.Models.ArchiveMetadata;

namespace ArchiSaves.Core.Compression;

public interface IArchiveWriter
{
    void AddDirectory(string directoryPath, Func<FileInfo, bool> filter);
    void AddDirectory(string directoryPath, Func<FileInfo, bool> filter, bool topLevelOnly);
    void AddFile(string filePath, string entryName);
    ArchiveFileInformationSchema[] GetArchiveDetails();
}
