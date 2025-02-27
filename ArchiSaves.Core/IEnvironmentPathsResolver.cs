namespace ArchiSaves.Core;

public interface IEnvironmentPathsResolver
{
    string GetPath(EnvironmentPath path);
}

public enum EnvironmentPath
{
    ArchiSavesApplicationData,
    UserHome,
    UserDocuments,
    UserAppData,
    UserAppDataLocal,
    UserAppDataLocalLow
}