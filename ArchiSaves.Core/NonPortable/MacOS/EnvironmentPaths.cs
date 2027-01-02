namespace ArchiSaves.Core.NonPortable.MacOS;

public class EnvironmentPaths : IMacOSEnvironmentPaths
{
    public string ArchiSavesApplicationData => Path.Combine(ApplicationSupport, "ArchiSaves");

    public string UserHome => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public string UserDocuments => Path.Combine(UserHome, "Documents");

    public string Library => Path.Combine(UserHome, "Library");

    public string ApplicationSupport => Path.Combine(Library, "Application Support");
}