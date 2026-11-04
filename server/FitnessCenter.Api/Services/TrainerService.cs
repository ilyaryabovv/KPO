using System.Security.Claims;
using FitnessCenter.Api.Repositories.Interfaces;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Infrastructure;

namespace FitnessCenter.Api.Services;

public sealed class TrainerService(IWorkoutRepository workouts, ISlotRepository slots)
{
    public async Task<IResult> Workouts(ClaimsPrincipal user)
    {
        var trainerId = user.FindFirstValue(JwtTokenService.TrainerIdClaim);
        return string.IsNullOrEmpty(trainerId)
            ? Results.Forbid()
            : Results.Ok(await workouts.Workouts(trainerId));
    }

    public async Task<IResult> SaveWorkout(string? id, WorkoutInput input, ClaimsPrincipal user)
    {
        var trainerId = user.FindFirstValue(JwtTokenService.TrainerIdClaim);
        return string.IsNullOrEmpty(trainerId)
            ? Results.Forbid()
            : StaffResults.Value(await workouts.SaveWorkout(id, input, trainerId));
    }

    public async Task<IResult> DeleteWorkout(string id, ClaimsPrincipal user)
    {
        var trainerId = user.FindFirstValue(JwtTokenService.TrainerIdClaim);
        return string.IsNullOrEmpty(trainerId)
            ? Results.Forbid()
            : StaffResults.Status(await workouts.DeleteWorkout(id, trainerId));
    }

    public async Task<IResult> SaveSlot(string? id, SlotInput input, ClaimsPrincipal user)
    {
        var trainerId = user.FindFirstValue(JwtTokenService.TrainerIdClaim);
        return string.IsNullOrEmpty(trainerId)
            ? Results.Forbid()
            : StaffResults.Value(await slots.SaveSlot(id, input, trainerId));
    }

    public async Task<IResult> DeleteSlot(string id, ClaimsPrincipal user)
    {
        var trainerId = user.FindFirstValue(JwtTokenService.TrainerIdClaim);
        return string.IsNullOrEmpty(trainerId)
            ? Results.Forbid()
            : StaffResults.Status(await slots.DeleteSlot(id, trainerId));
    }
}
