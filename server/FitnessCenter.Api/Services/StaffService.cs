using FitnessCenter.Api.Repositories.Interfaces;
using FitnessCenter.Api.Dto.Staff;

namespace FitnessCenter.Api.Services;

public sealed class StaffService(
    IUserRepository users,
    IVisitRepository visits,
    IStatisticsRepository statistics)
{
    public async Task<IResult> Clients() => Results.Ok(await users.Clients());

    public async Task<IResult> VisitBoard() => Results.Ok(await visits.VisitBoard());

    public async Task<IResult> Visits(string slotId) => Results.Ok(await visits.Visits(slotId));

    public async Task<IResult> MarkVisit(VisitInput input) =>
        StaffResults.Status(await visits.MarkVisit(input.SlotId, input.ClientId));

    public async Task<IResult> Statistics() => Results.Ok(await statistics.Statistics());
}
