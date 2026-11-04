namespace FitnessCenter.Api.Database.Models;

public sealed class UserDocument
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public string Role { get; set; } = global::FitnessCenter.Api.Database.DemoData.ClientRole;

    public string TrainerId { get; set; } = "";
}

public sealed class TrainerDocument
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    public string RoleTitle { get; set; } = "";

    public string Bio { get; set; } = "";

    public string ImageUrl { get; set; } = "";
}

public sealed class DirectionDocument
{
    public string Id { get; set; } = "";

    public string Title { get; set; } = "";

    public string Summary { get; set; } = "";

    public string DefaultAudience { get; set; } = "";

    public string DefaultGear { get; set; } = "";

    public string ImageUrl { get; set; } = "";
}

public sealed class WorkoutDocument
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

public sealed class VisitDocument
{
    public string Id { get; set; } = "";

    public string SlotId { get; set; } = "";

    public string ClientId { get; set; } = "";
}
