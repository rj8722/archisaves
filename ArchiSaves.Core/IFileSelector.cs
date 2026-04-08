namespace ArchiSaves.Core;

public interface IFileSelector
{
    string? PromptUserForGameDirectory();
    string? BrowseForFolder();
}
