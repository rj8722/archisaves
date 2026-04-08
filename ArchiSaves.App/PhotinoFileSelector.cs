using ArchiSaves.Core;
using Photino.NET;

namespace ArchiSaves.App;

public class PhotinoFileSelector(PhotinoWindow window) : IFileSelector
{
    public string? PromptUserForGameDirectory()
    {
        return window.ShowOpenFile(multiSelect: false, filters: [("Game executable file", ["exe"])]).FirstOrDefault();
    }

    public string? BrowseForFolder()
    {
        return window.ShowOpenFolder().FirstOrDefault();
    }
}
