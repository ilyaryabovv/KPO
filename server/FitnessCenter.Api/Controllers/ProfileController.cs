using System.Security.Claims;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Services;

namespace FitnessCenter.Api.Controllers;

public static class ProfileController
{
    public static void MapProfileEndpoints(this WebApplication app)
    {
        var profile = app.MapGroup("/api/profile").RequireAuthorization();
        profile.MapPut("/", (NameInput input, ClaimsPrincipal user, ProfileService profiles) =>
            profiles.UpdateName(input, user));
    }
}
