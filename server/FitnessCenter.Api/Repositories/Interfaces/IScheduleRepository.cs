using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Repositories.Interfaces;

public interface IScheduleRepository
{
    Task<IReadOnlyList<ScheduleEntry>> Schedule(string? directionId = null, string? trainerId = null, bool freeOnly = false);

    Task<ScheduleEntry?> FindEntry(string slotId);

    Task<TimeSlot?> FindSlot(string slotId);
}
