using System.Text.Json;

namespace ArchiSaves.Core.Games.SaveDetails;

public class MultislotStandardDetails : ISaveDetails
{
    private readonly List<SlotDetails> slots = [];

    public void Add(int slotNumber, string name, DateTime dateTime, double completion)
    {
        slots.Add(new SlotDetails(slotNumber, name, dateTime, completion));
    }

    public string ToJson()
    {
        return JsonSerializer.Serialize(slots);
    }

    private class SlotDetails(int slotNumber, string name, DateTime dateTime, double completion)
    {
        public int SlotNumber { get; } = slotNumber;
        public string Name { get; } = name;
        public DateTime DateTime { get; } = dateTime;
        public double Completion { get; } = completion;
    }
}
