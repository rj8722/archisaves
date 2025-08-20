using System.Security.Cryptography;

namespace ArchiSaves.Core.HashValues;

public abstract class HashValue
{
    protected readonly string value;

    protected HashValue(string value) => this.value = value;

    public override bool Equals(object? obj)
    {
#pragma warning disable CS0253 // Possible unintended reference comparison; right hand side needs cast
        if (this == obj)
#pragma warning restore CS0253 // Possible unintended reference comparison; right hand side needs cast
            return true;

        if (obj == null || obj.GetType() != GetType())
            return false;

        return value.Equals((obj as HashValue).value);
    }

    public override int GetHashCode() => value.GetHashCode();

    public override string ToString() => value;

    public static bool operator ==(HashValue left, HashValue right) => left.Equals(right);
    public static bool operator !=(HashValue left, HashValue right) => !left.Equals(right);

    public static HashValue Create(HashAlgorithm algorithm) => algorithm switch
    {
        MD5 md5 => new MD5HashValue(string.Join("", md5.Hash.Select(x => x.ToString("x2")))),
        SHA1 sha1 => new SHA1HashValue(string.Join("", sha1.Hash.Select(x => x.ToString("x2")))),
        _ => throw new NotImplementedException()
    };
}
