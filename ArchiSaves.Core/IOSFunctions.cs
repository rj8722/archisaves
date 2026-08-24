namespace ArchiSaves.Core;

public interface IOSFunctions
{
    OS Current { get; }
    void OpenFolder(string folderPath);
}
