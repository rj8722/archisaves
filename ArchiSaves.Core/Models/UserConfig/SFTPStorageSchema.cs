namespace ArchiSaves.Core.Models.UserConfig;

public class SFTPStorageSchema : BaseStorageSchema
{
    public required string Server { get; set; }

    public required string Username { get; set; }

    public required string Password { get; set; }

    public required string Path { get; set; }

    public override string GetStorageTypeName() => "SFTP Server";

    public override IEnumerable<(string Label, string Value)> GetValues()
    {
        yield return ("Server", Server);
        yield return ("Username", Username);
        yield return ("Password", new string('*', Password.Length));
        yield return ("Remote Path", Path);
    }
}
