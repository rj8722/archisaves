namespace ArchiSaves.Core.Models;

public class UserLinkedAccount
{
    public int AccountType { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public string AccountDisplayName { get; set; } = string.Empty;
}
