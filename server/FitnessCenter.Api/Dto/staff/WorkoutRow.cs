namespace FitnessCenter.Api.Dto.Staff;

public sealed class WorkoutRow
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string TrainerId { get; set; } = "";
    public string Trainer { get; set; } = "";
    public string DirectionId { get; set; } = "";
    public string Hall { get; set; } = "";
    public int DurationMinutes { get; set; }
    public string Level { get; set; } = "";
    public string Audience { get; set; } = "";
    public string Gear { get; set; } = "";
    public string ImageUrl { get; set; } = "";
}
