namespace FitnessCenter.Api.Dto.Auth;

public sealed class AuthResponse
{
    public string Token { get; set; } = "";
    public string UserId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public string TrainerId { get; set; } = "";

    public AuthResponse()
    {
    }

    public AuthResponse(string token, string userId, string name, string email, string role, string trainerId)
    {
        Token = token;
        UserId = userId;
        Name = name;
        Email = email;
        Role = role;
        TrainerId = trainerId;
    }
}
