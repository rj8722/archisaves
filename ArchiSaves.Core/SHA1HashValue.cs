namespace ArchiSaves.Core;

public class SHA1HashValue
{
    private readonly string value;

    public SHA1HashValue(string value)
    {
        this.value = value;
    }

    public override bool Equals(object? obj)
    {
#pragma warning disable CS0253 // Possible unintended reference comparison; right hand side needs cast
        if (this == obj)
#pragma warning restore CS0253 // Possible unintended reference comparison; right hand side needs cast
            return true;

        if (obj == null || obj.GetType() != typeof(SHA1HashValue))
            return false;

        return value.Equals((obj as SHA1HashValue).value);
    }

    public override int GetHashCode() => value.GetHashCode();

    public override string ToString() => value;

    public static bool operator ==(SHA1HashValue left, SHA1HashValue right) => left.Equals(right);
    public static bool operator !=(SHA1HashValue left, SHA1HashValue right) => !left.Equals(right);
}
