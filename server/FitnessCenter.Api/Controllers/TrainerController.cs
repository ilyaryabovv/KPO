using System.Security.Claims;
using FitnessCenter.Api.Database;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Services;

namespace FitnessCenter.Api.Controllers;

public static class TrainerController
{
    public static void MapTrainerEndpoints(this WebApplication app)
    {
        var trainerApi = app.MapGroup("/api/staff").RequireAuthorization(policy => policy.RequireRole(DemoData.TrainerRole));
        trainerApi.MapGet("/workouts", (ClaimsPrincipal user, TrainerService trainer) => trainer.Workouts(user));
        trainerApi.MapPost("/workouts", (WorkoutInput input, ClaimsPrincipal user, TrainerService trainer) =>
            trainer.SaveWorkout(null, input, user));
        trainerApi.MapPut("/workouts/{id}", (string id, WorkoutInput input, ClaimsPrincipal user, TrainerService trainer) =>
            trainer.SaveWorkout(id, input, user));
        trainerApi.MapDelete("/workouts/{id}", (string id, ClaimsPrincipal user, TrainerService trainer) =>
            trainer.DeleteWorkout(id, user));
        trainerApi.MapPost("/slots", (SlotInput input, ClaimsPrincipal user, TrainerService trainer) =>
            trainer.SaveSlot(null, input, user));
        trainerApi.MapPut("/slots/{id}", (string id, SlotInput input, ClaimsPrincipal user, TrainerService trainer) =>
            trainer.SaveSlot(id, input, user));
        trainerApi.MapDelete("/slots/{id}", (string id, ClaimsPrincipal user, TrainerService trainer) =>
            trainer.DeleteSlot(id, user));
    }
}
