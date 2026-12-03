namespace FitnessCenter.Api.Dto.Catalog;

public sealed class ScheduleEntryLite
{
    public string SlotId { get; set; } = "";
    public string Title { get; set; } = "";
    public string DirectionId { get; set; } = "";
    public string TrainerId { get; set; } = "";
    public string Trainer { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public int FreeSeats { get; set; }
    public int Capacity { get; set; }
}
