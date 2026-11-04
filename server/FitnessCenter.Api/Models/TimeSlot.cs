namespace FitnessCenter.Api.Models;

public sealed class TimeSlot
{
    public string Id { get; set; } = "";
    public int FreeSeats { get; set; }

    public TimeSlot()
    {
    }

    public TimeSlot(string id, int freeSeats)
    {
        Id = id;
        FreeSeats = freeSeats;
    }
}
