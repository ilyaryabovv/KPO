namespace FitnessCenter.Api.Data;

public sealed class UserDocument
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public string Role { get; set; } = DemoData.ClientRole;
}

public sealed class WorkoutDocument
{
    public string Id { get; set; } = "";

    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    public string Trainer { get; set; } = "";

    public string Hall { get; set; } = "";

    public int DurationMinutes { get; set; }
}

public sealed class SlotDocument
{
    public string Id { get; set; } = "";

    public string WorkoutId { get; set; } = "";

    public string Date { get; set; } = "";

    public string Time { get; set; } = "";

    public int Capacity { get; set; }

    public int FreeSeats { get; set; }
}

public sealed class BookingDocument
{
    public string Id { get; set; } = "";

    public string SlotId { get; set; } = "";

    public string ClientId { get; set; } = "";
}
