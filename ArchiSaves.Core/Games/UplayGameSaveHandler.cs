namespace ArchiSaves.Core.Games;

public abstract class UplayGameSaveHandler : StandardFolderSaveHandler
{
    public override void CheckRequirements()
    {
        EnsureLinkedAccount(Store.Uplay);
    }
}
