namespace FitnessCenter.Api.Auth;

public enum AuthError
{
    None = 0,
    Invalid = 1,
    DuplicateEmail = 2,
    WeakPassword = 3,
    EmptyName = 4,
}

public sealed record UserProfile(string Id, string Name, string Email, string Role);

public sealed record AuthDecision(bool Accepted, AuthError Error, UserProfile? User);

public sealed record LoginRequest(string Email, string Password);

public sealed record RegisterRequest(string Name, string Email, string Password);

public sealed record AuthResponse(string Token, string UserId, string Name, string Email, string Role);

public sealed record SlotRequest(string SlotId);
