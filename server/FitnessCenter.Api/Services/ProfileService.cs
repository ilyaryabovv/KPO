using System.Security.Claims;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Repositories.Interfaces;

namespace FitnessCenter.Api.Services;

public sealed class ProfileService(IUserRepository users)
{
    public async Task<IResult> UpdateName(NameInput input, ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Results.Unauthorized();
        }

        var decision = await users.UpdateName(userId, input.Name);
        return decision.Accepted
            ? Results.Ok(decision.User)
            : Results.BadRequest(new { error = decision.Error.ToString() });
    }
}
