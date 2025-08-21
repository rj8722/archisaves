namespace ArchiSaves.Core.Models.UserConfig;

public class UserConfigSchema
{
    public BaseStorageSchema? Storage { get; set; }
    public LinkedAccountSchema[] LinkedAccounts { get; set; } = [];
}
