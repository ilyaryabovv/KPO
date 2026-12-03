namespace FitnessCenter.Api.Dto.Auth;

public sealed class RegisterRequest
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";

    public RegisterRequest()
    {
    }

    public RegisterRequest(string name, string email, string password)
    {
        Name = name;
        Email = email;
        Password = password;
    }
}
