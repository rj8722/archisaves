using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace ArchiSaves.Core.HashValues;

[JsonDerivedType(typeof(MD5HashValue), "MD5")]
[JsonDerivedType(typeof(SHA1HashValue), "SHA1")]
public abstract class HashValue
{
    [JsonIgnore]
    public abstract string AlgorithmName { get; }

    public string Value { get; init; }

    protected HashValue(string value) => Value = value;

    public override bool Equals(object? obj)
    {
#pragma warning disable CS0253 // Possible unintended reference comparison; right hand side needs cast
        if (this == obj)
#pragma warning restore CS0253 // Possible unintended reference comparison; right hand side needs cast
            return true;

        if (obj == null || obj.GetType() != GetType())
            return false;

        return Value.Equals((obj as HashValue).Value);
    }

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value;

    public static bool operator ==(HashValue left, HashValue right) => left.Equals(right);
    public static bool operator !=(HashValue left, HashValue right) => !left.Equals(right);

    public static HashValue Create(HashAlgorithm algorithm) => algorithm switch
    {
        MD5 md5 => new MD5HashValue(string.Join("", md5.Hash.Select(x => x.ToString("x2")))),
        SHA1 sha1 => new SHA1HashValue(string.Join("", sha1.Hash.Select(x => x.ToString("x2")))),
        _ => throw new NotImplementedException()
    };
}
