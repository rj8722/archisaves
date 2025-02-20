namespace ArchiSaves.Core.Games.SaveDetails;

public class NullDetails : ISaveDetails
{
    public string ToJson()
    {
        throw new InvalidOperationException("Save details is null.");
    }
}
