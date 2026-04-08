using System.Runtime.InteropServices;

namespace ArchiSaves.Core.NonPortable.Windows;

public class EnvironmentPathsResolver : IEnvironmentPathsResolver
{
    public string GetPath(EnvironmentPath path) => path switch
    {
        EnvironmentPath.ArchiSavesApplicationData => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ArchiSaves"),
        EnvironmentPath.UserHome => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        EnvironmentPath.UserDocuments => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        EnvironmentPath.UserAppData => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        EnvironmentPath.UserAppDataLocal => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        EnvironmentPath.UserAppDataLocalLow => GetKnownFolderPath(new Guid("A520A1A4-1780-4FF6-BD18-167343C5AF16")),
        _ => throw new NotImplementedException()
    };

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