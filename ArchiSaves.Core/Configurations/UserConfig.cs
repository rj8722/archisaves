using ArchiSaves.Core.Models.UserConfig;
using ArchiSaves.Core.Storage;

namespace ArchiSaves.Core.Configurations;

public class UserConfig
{
    public IStorage Storage { get; private set; }

    public LinkedAccount? SteamAccount { get; }
    public LinkedAccount? UplayAccount { get; }

    public UserConfig(LinkedAccount? steamAccount, LinkedAccount? uplayAccount)
    {
        SteamAccount = steamAccount;
        UplayAccount = uplayAccount;

        Storage = new LocalDiskStorage(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Desktop", "Test Backups"));
    }

    public void RequiresSteamAccountLinked()
    {
        if (SteamAccount == null) throw new Exception("Steam account missing.");
    }

    public void RequiresUplayAccountLinked()
    {
        if (UplayAccount == null) throw new Exception("Uplay account missing.");
    }

    public class LinkedAccount
    {
        public string Id { get; }
        public string Name { get; }

        public LinkedAccount(string id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    public static UserConfig Load(IEnumerable<LinkedAccountSchema> linkedAccounts)
    {
        var projection = linkedAccounts.Select(a => new { a.AccountType, LinkedAccount = new LinkedAccount(a.AccountId, a.AccountDisplayName) });

        return new UserConfig(
            projection.SingleOrDefault(a => a.AccountType == 1)?.LinkedAccount,
            projection.SingleOrDefault(a => a.AccountType == 2)?.LinkedAccount
        );
    }
}
