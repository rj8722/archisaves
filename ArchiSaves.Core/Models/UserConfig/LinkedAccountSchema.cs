namespace ArchiSaves.Core.Models.UserConfig;

public class LinkedAccountSchema
{
    public int AccountType { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public string AccountDisplayName { get; set; } = string.Empty;

    public string GetPlatformName() => AccountType switch
    {
        1 => "Steam",
        2 => "Ubisoft",
        _ => $"Platform #{AccountType}"
    };

    public string GetAccountName() =>
        string.IsNullOrWhiteSpace(AccountDisplayName) ?
        AccountId :
        $"{AccountDisplayName} ({AccountId})";

}
