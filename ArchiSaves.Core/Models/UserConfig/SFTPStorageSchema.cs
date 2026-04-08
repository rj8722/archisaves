namespace ArchiSaves.Core.Models.UserConfig;

public class SFTPStorageSchema : BaseStorageSchema
{
    public required string Server { get; set; }

    public required string Username { get; set; }

    public required string Password { get; set; }

    public required string Path { get; set; }
}
