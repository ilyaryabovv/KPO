namespace FitnessCenter.Api.Dto.Catalog;

public sealed class TrainerPage
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string RoleTitle { get; set; } = "";
    public string Bio { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public IReadOnlyList<ScheduleEntryLite> Upcoming { get; set; } = [];

    public TrainerPage()
    {
    }

    public TrainerPage(
        string id,
        string name,
        string roleTitle,
        string bio,
        string imageUrl,
        IReadOnlyList<ScheduleEntryLite> upcoming)
    {
        Id = id;
        Name = name;
        RoleTitle = roleTitle;
        Bio = bio;
        ImageUrl = imageUrl;
        Upcoming = upcoming;
    }
}
