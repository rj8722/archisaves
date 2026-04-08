using System.Text.Json.Serialization;

namespace ArchiSaves.Core.HashValues;

public class EmptyHashValue : HashValue
{
    [JsonIgnore]
    public override string AlgorithmName => "Empty";

    public EmptyHashValue() : base(string.Empty)
    {
    }
}
