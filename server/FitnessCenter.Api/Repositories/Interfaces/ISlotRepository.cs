using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Repositories.Interfaces;

public interface ISlotRepository
{
    Task<StaffOutcome<ScheduleEntry>> SaveSlot(string? id, SlotInput input, string trainerId);

    Task<StaffError> DeleteSlot(string id, string trainerId);
}
