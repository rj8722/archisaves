using ArchiSaves.Core.Models.UserConfig;
using ArchiSaves.Core.Storage;

namespace ArchiSaves.Core.Configurations;

public class UserConfig
{
    public IStorage Storage { get; }

    public LinkedAccount? SteamAccount { get; }
    public LinkedAccount? UplayAccount { get; }

    public UserConfig(IStorage storage, LinkedAccount? steamAccount, LinkedAccount? uplayAccount)
    {
        SteamAccount = steamAccount;
        UplayAccount = uplayAccount;

        Storage = storage;
    }

    public void RequiresSteamAccountLinked()
    {
        if (SteamAccount == null) throw new Exception("Steam account missing.");
    }

    public void RequiresUplayAccountLinked()
    {
        if (UplayAccount == null) throw new Exception("Uplay account missing.");
    }

    public class LinkedAccount(string id, string name)
    {
        public string Id { get; } = id;
        public string Name { get; } = name;
    }
}
