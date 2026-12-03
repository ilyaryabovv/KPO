namespace FitnessCenter.Api.Dto.Catalog;

public sealed class DirectionCard
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string DefaultAudience { get; set; } = "";
    public string DefaultGear { get; set; } = "";
    public int UpcomingSlots { get; set; }

    public DirectionCard()
    {
    }

    public DirectionCard(
        string id,
        string title,
        string summary,
        string imageUrl,
        string defaultAudience,
        string defaultGear,
        int upcomingSlots)
    {
        Id = id;
        Title = title;
        Summary = summary;
        ImageUrl = imageUrl;
        DefaultAudience = defaultAudience;
        DefaultGear = defaultGear;
        UpcomingSlots = upcomingSlots;
    }
}
