namespace ArchiSaves.Core.Games;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class SaveHandlerAttribute : Attribute
{
    public string Name { get; set; } = string.Empty;
}
