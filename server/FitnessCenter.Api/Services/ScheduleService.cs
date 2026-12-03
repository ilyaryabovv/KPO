using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Repositories.Interfaces;

namespace FitnessCenter.Api.Services;

public sealed class ScheduleService(IScheduleRepository schedule)
{
    public Task<IReadOnlyList<ScheduleEntry>> List(string? directionId, string? trainerId, bool freeOnly) =>
        schedule.Schedule(directionId, trainerId, freeOnly);

    public async Task<IResult> GetEntry(string id)
    {
        var entry = await schedule.FindEntry(id);
        return entry is null ? Results.NotFound() : Results.Ok(entry);
    }

    public async Task<IResult> GetSlot(string id)
    {
        var slot = await schedule.FindSlot(id);
        return slot is null ? Results.NotFound() : Results.Ok(slot);
    }
}
