namespace ArchiSaves.Core;

public interface IEnvironmentPaths
{
    string ArchiSavesApplicationData { get; }
    string UserHome { get; }
    string UserDocuments { get; }
}

public interface IWindowsEnvironmentPaths : IEnvironmentPaths
{
    string UserAppData { get; }
    string UserAppDataLocal { get; }
    string UserAppDataLocalLow { get; }
}

public interface IMacOSEnvironmentPaths : IEnvironmentPaths
{
    string Library { get; }
    string ApplicationSupport { get; }
}
