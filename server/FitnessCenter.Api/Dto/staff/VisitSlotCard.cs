namespace FitnessCenter.Api.Dto.Staff;

public sealed class VisitSlotCard
{
    public string SlotId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Direction { get; set; } = "";
    public string Trainer { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public int Booked { get; set; }
    public int Visited { get; set; }

    public VisitSlotCard()
    {
    }

    public VisitSlotCard(
        string slotId,
        string title,
        string direction,
        string trainer,
        string date,
        string time,
        int booked,
        int visited)
    {
        SlotId = slotId;
        Title = title;
        Direction = direction;
        Trainer = trainer;
        Date = date;
        Time = time;
        Booked = booked;
        Visited = visited;
    }
}
