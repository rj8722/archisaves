using System.Diagnostics;

namespace ArchiSaves.Core.NonPortable.Windows;

public class OSFunctions : IOSFunctions
{
    public void OpenFolder(string folderPath)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = folderPath,
            UseShellExecute = true,
            Verb = "open"
        });
    }
}
