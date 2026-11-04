namespace FitnessCenter.Api.Dto.Booking;

public sealed class ScheduleEntry
{
    public string SlotId { get; set; } = "";
    public string WorkoutId { get; set; } = "";
    public string DirectionId { get; set; } = "";
    public string Direction { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string TrainerId { get; set; } = "";
    public string Trainer { get; set; } = "";
    public string Hall { get; set; } = "";
    public int DurationMinutes { get; set; }
    public string Level { get; set; } = "";
    public string Audience { get; set; } = "";
    public string Gear { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public int Capacity { get; set; }
    public int FreeSeats { get; set; }
}
