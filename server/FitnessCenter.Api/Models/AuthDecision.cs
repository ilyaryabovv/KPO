namespace FitnessCenter.Api.Models;

public sealed class AuthDecision
{
    public bool Accepted { get; set; }
    public AuthError Error { get; set; }
    public UserProfile? User { get; set; }

    public AuthDecision()
    {
    }

    public AuthDecision(bool accepted, AuthError error, UserProfile? user)
    {
        Accepted = accepted;
        Error = error;
        User = user;
    }
}
