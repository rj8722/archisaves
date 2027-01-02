namespace ArchiSaves.Core.Games;

public abstract class UplayGameSaveHandler<P> : StandardFolderSaveHandler<P> where P : class, IEnvironmentPaths
{
    public override void CheckRequirements()
    {
        EnsureLinkedAccount(Store.Uplay);
    }
}
