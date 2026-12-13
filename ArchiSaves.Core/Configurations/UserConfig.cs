using ArchiSaves.Core.Models.UserConfig;
using ArchiSaves.Core.Storage;

namespace ArchiSaves.Core.Configurations;

public class UserConfig
{
    public static UserConfig Load(UserConfigSchema userConfigSchema)
    {
        IStorage storage = userConfigSchema.Storage switch
        {
            LocalDiskStorageSchema storageSchema => new LocalDiskStorage(storageSchema.Path),
            _ => throw new NotImplementedException()
        };

        var projection = userConfigSchema.LinkedAccounts.Select(a => new { a.AccountType, LinkedAccount = new LinkedAccount(a.AccountId, a.AccountDisplayName) });

        return new UserConfig(storage, projection.SingleOrDefault(a => a.AccountType == 1)?.LinkedAccount, projection.SingleOrDefault(a => a.AccountType == 2)?.LinkedAccount);
    }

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
