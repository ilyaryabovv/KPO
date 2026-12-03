namespace FitnessCenter.Api.Dto.Catalog;

public sealed class TrainerCard
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string RoleTitle { get; set; } = "";
    public string Bio { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public int UpcomingSlots { get; set; }

    public TrainerCard()
    {
    }

    public TrainerCard(string id, string name, string roleTitle, string bio, string imageUrl, int upcomingSlots)
    {
        Id = id;
        Name = name;
        RoleTitle = roleTitle;
        Bio = bio;
        ImageUrl = imageUrl;
        UpcomingSlots = upcomingSlots;
    }
}
