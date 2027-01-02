using System.Runtime.InteropServices;

namespace ArchiSaves.Core.NonPortable.Windows;

public class EnvironmentPaths : IWindowsEnvironmentPaths
{
    public string ArchiSavesApplicationData => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ArchiSaves");

    public string UserHome => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public string UserDocuments => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

    public string UserAppData => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

    public string UserAppDataLocal => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    public string UserAppDataLocalLow => GetKnownFolderPath(new Guid("A520A1A4-1780-4FF6-BD18-167343C5AF16"));

    private static string GetKnownFolderPath(Guid knownFolderId)
    {
        nint pszPath = nint.Zero;
        try
        {
            int hr = SHGetKnownFolderPath(knownFolderId, 0, nint.Zero, out pszPath);
            if (hr >= 0)
                return Marshal.PtrToStringAuto(pszPath)!;
            throw Marshal.GetExceptionForHR(hr)!;
        }
        finally
        {
            if (pszPath != nint.Zero)
                Marshal.FreeCoTaskMem(pszPath);
        }
    }

    [DllImport("shell32.dll")]
    private static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid rfid, uint dwFlags, nint hToken, out nint pszPath);
}