namespace FitnessCenter.Api.Models;

public enum AuthError
{
    None = 0,
    Invalid = 1,
    DuplicateEmail = 2,
    WeakPassword = 3,
    EmptyName = 4,
}
