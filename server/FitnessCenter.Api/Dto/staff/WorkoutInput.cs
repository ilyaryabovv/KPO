namespace FitnessCenter.Api.Dto.Staff;

public sealed class WorkoutInput
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Hall { get; set; } = "";
    public int DurationMinutes { get; set; }
    public string DirectionId { get; set; } = "";
    public string? Level { get; set; }
    public string? Audience { get; set; }
    public string? Gear { get; set; }
    public string? ImageUrl { get; set; }

    public WorkoutInput()
    {
    }

    public WorkoutInput(
        string title,
        string description,
        string hall,
        int durationMinutes,
        string directionId,
        string? level = null,
        string? audience = null,
        string? gear = null,
        string? imageUrl = null)
    {
        Title = title;
        Description = description;
        Hall = hall;
        DurationMinutes = durationMinutes;
        DirectionId = directionId;
        Level = level;
        Audience = audience;
        Gear = gear;
        ImageUrl = imageUrl;
    }
}
