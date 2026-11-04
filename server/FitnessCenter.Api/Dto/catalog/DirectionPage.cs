using FitnessCenter.Api.Dto.Staff;

namespace FitnessCenter.Api.Dto.Catalog;

public sealed class DirectionPage
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string DefaultAudience { get; set; } = "";
    public string DefaultGear { get; set; } = "";
    public IReadOnlyList<WorkoutRow> Workouts { get; set; } = [];
    public IReadOnlyList<ScheduleEntryLite> Upcoming { get; set; } = [];

    public DirectionPage()
    {
    }

    public DirectionPage(
        string id,
        string title,
        string summary,
        string imageUrl,
        string defaultAudience,
        string defaultGear,
        IReadOnlyList<WorkoutRow> workouts,
        IReadOnlyList<ScheduleEntryLite> upcoming)
    {
        Id = id;
        Title = title;
        Summary = summary;
        ImageUrl = imageUrl;
        DefaultAudience = defaultAudience;
        DefaultGear = defaultGear;
        Workouts = workouts;
        Upcoming = upcoming;
    }
}
