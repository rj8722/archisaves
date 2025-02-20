namespace ArchiSaves.Core.Configurations;

public sealed class OSPlatform
{
    private readonly int value;
    private readonly string name;

    public string Namespace => char.ToUpper(name[0]) + name.Substring(1);

    private OSPlatform(int value, string name)
    {
        this.value = value;
        this.name = name;

        platforms.Add(this);
    }

    private static List<OSPlatform> platforms = new List<OSPlatform>();

    public override string ToString() => name;

    public static readonly OSPlatform Unknown = new OSPlatform(0, "unknown");
    public static readonly OSPlatform Windows = new OSPlatform(1, "windows");
    public static readonly OSPlatform MacOSX = new OSPlatform(2, "macosx");
    public static readonly OSPlatform Linux = new OSPlatform(3, "linux");

    public static OSPlatform Parse(string name) => platforms.SingleOrDefault(p => p.name == name);
}
