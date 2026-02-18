using System.Text.Json.Serialization;

namespace ArchiSaves.Core.HashValues;

public class MD5HashValue : HashValue
{
    [JsonIgnore]
    public override string AlgorithmName => "MD5";

    public MD5HashValue(string value) : base(value)
    {
    }
}
