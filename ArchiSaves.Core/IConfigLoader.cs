namespace ArchiSaves.Core;

public interface IConfigLoader<TConfig>
{
    TConfig Get();
}
