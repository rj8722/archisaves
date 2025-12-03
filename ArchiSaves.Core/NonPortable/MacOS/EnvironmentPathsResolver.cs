namespace ArchiSaves.Core.NonPortable.MacOS;

public class EnvironmentPathsResolver : IEnvironmentPathsResolver
{
    public string GetPath(EnvironmentPath path) => path switch
    {
        EnvironmentPath.ArchiSavesApplicationData => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library/Application Support/ArchiSaves"),
        EnvironmentPath.UserHome => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        EnvironmentPath.UserDocuments => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents"),
        EnvironmentPath.UserAppData => string.Empty,
        EnvironmentPath.UserAppDataLocal => string.Empty,
        EnvironmentPath.UserAppDataLocalLow => string.Empty,
        _ => throw new NotImplementedException()
    };
}