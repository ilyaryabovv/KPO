using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Repositories.Interfaces;

public interface IVisitRepository
{
    Task<IReadOnlyList<VisitSlotCard>> VisitBoard();

    Task<IReadOnlyList<VisitRow>> Visits(string slotId);

    Task<StaffError> MarkVisit(string slotId, string clientId);
}
