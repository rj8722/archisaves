namespace ArchiSaves.Core.Models.UserConfig;

public class LinkedAccountSchema
{
    public int AccountType { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public string AccountDisplayName { get; set; } = string.Empty;
}
