namespace ArchiSaves.Core;

public interface IEnvironmentPathsResolver
{
    string GetPath(EnvironmentPath path);
}

public enum EnvironmentPath
{
    SaveSyncApplicationData,
    UserHome,
    UserDocuments,
    UserAppData,
    UserAppDataLocal,
    UserAppDataLocalLow
}