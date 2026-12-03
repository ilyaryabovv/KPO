using FitnessCenter.Api.Dto.Auth;
using FitnessCenter.Api.Services;

namespace FitnessCenter.Api.Controllers;

public static class AuthController
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/api/auth/login", (LoginRequest request, AuthService auth) => auth.Login(request));
        app.MapPost("/api/auth/register", (RegisterRequest request, AuthService auth) => auth.Register(request));
    }
}
