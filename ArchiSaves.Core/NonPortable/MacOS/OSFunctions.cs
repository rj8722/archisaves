using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ArchiSaves.Core.NonPortable.MacOS;

public class OSFunctions : IOSFunctions
{
    public void OpenFolder(string folderPath)
    {
        Process.Start("open", $"\"{folderPath}\"");
    }
}
