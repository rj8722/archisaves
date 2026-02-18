using System.Text.Json.Serialization;

namespace ArchiSaves.Core.HashValues;

public class SHA1HashValue : HashValue
{
    [JsonIgnore]
    public override string AlgorithmName => "SHA1";

    public SHA1HashValue(string value) : base(value)
    {
    }
}
