using FitnessCenter.Api.Services;

namespace FitnessCenter.Api.Controllers;

public static class ScheduleController
{
    public static void MapScheduleEndpoints(this WebApplication app)
    {
        app.MapGet("/api/schedule", async (string? directionId, string? trainerId, bool? freeOnly, ScheduleService schedule) =>
            Results.Ok(await schedule.List(directionId, trainerId, freeOnly == true)));

        app.MapGet("/api/schedule/{id}", (string id, ScheduleService schedule) => schedule.GetEntry(id));
        app.MapGet("/api/slots/{id}", (string id, ScheduleService schedule) => schedule.GetSlot(id));
    }
}
