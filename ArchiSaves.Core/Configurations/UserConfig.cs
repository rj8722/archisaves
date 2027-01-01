using System.Collections.Frozen;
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

        var linkedAccounts = userConfigSchema.LinkedAccounts.ToFrozenDictionary(a => a.AccountType, a => new LinkedAccount(a.AccountId, a.AccountDisplayName));

        return new UserConfig(storage, linkedAccounts);
    }

    public IStorage Storage { get; }

    public FrozenDictionary<LinkedAccountType, LinkedAccount> LinkedAccounts { get; }

    public UserConfig(IStorage storage, FrozenDictionary<LinkedAccountType, LinkedAccount> linkedAccounts)
    {
        Storage = storage;
        LinkedAccounts = linkedAccounts;
    }

    public void RequiresSteamAccountLinked()
    {
        if (!LinkedAccounts.ContainsKey(LinkedAccountType.Steam)) throw new Exception("Steam account missing.");
    }

    public void RequiresUplayAccountLinked()
    {
        if (!LinkedAccounts.ContainsKey(LinkedAccountType.Uplay)) throw new Exception("Uplay account missing.");
    }

    public class LinkedAccount(string id, string name)
    {
        public string Id { get; } = id;
        public string Name { get; } = name;
    }
}
