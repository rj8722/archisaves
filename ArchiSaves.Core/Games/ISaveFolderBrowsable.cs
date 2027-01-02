namespace ArchiSaves.Core.Games;

// For opening folder in explorer/finder
public interface ISaveFolderBrowsable
{
    string SaveFolderPath { get; }
}
