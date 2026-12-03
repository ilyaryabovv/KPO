using FitnessCenter.Api.Dto.Auth;
using FitnessCenter.Api.Infrastructure;
using FitnessCenter.Api.Models;
using FitnessCenter.Api.Repositories.Interfaces;

namespace FitnessCenter.Api.Services;

public sealed class AuthService(IUserRepository users, JwtTokenService tokens)
{
    public async Task<IResult> Login(LoginRequest request)
    {
        var decision = await users.Login(request.Email, request.Password);
        return decision.Accepted && decision.User is not null
            ? Results.Ok(tokens.Create(decision.User))
            : Results.Json(new { error = decision.Error.ToString() }, statusCode: StatusCodes.Status401Unauthorized);
    }

    public async Task<IResult> Register(RegisterRequest request)
    {
        var decision = await users.Register(request.Name, request.Email, request.Password);
        if (decision.Accepted && decision.User is not null)
        {
            return Results.Ok(tokens.Create(decision.User));
        }

        var status = decision.Error == AuthError.DuplicateEmail
            ? StatusCodes.Status409Conflict
            : StatusCodes.Status400BadRequest;
        return Results.Json(new { error = decision.Error.ToString() }, statusCode: status);
    }
}
