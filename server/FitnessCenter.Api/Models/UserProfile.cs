namespace FitnessCenter.Api.Models;

public sealed class UserProfile
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public string TrainerId { get; set; } = "";

    public UserProfile()
    {
    }

    public UserProfile(string id, string name, string email, string role, string trainerId)
    {
        Id = id;
        Name = name;
        Email = email;
        Role = role;
        TrainerId = trainerId;
    }
}
