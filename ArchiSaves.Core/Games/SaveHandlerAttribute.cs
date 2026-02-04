namespace ArchiSaves.Core.Games;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class SaveHandlerAttribute : Attribute
{
    public required string Name { get; set; }
    public required OS OperatingSystem { get; set; }
}
