namespace ArchiSaves.Core.Models.UserConfig;

public enum LinkedAccountType
{
    Steam = 1,
    Uplay = 2
}

public class LinkedAccountSchema
{
    public LinkedAccountType AccountType { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public string AccountDisplayName { get; set; } = string.Empty;

    public string GetPlatformName() => AccountType switch
    {
        LinkedAccountType.Steam => "Steam",
        LinkedAccountType.Uplay => "Ubisoft",
        _ => $"Platform #{AccountType}"
    };

    public string GetAccountName() =>
        string.IsNullOrWhiteSpace(AccountDisplayName) ?
        AccountId :
        $"{AccountDisplayName} ({AccountId})";

}
