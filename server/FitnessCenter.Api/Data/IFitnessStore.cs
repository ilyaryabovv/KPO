using FitnessCenter.Api.Auth;
using FitnessCenter.Api.Booking;

namespace FitnessCenter.Api.Data;

public interface IFitnessStore
{
    Task EnsureSeeded();

    Task<IReadOnlyList<ScheduleEntry>> Schedule();

    Task<ScheduleEntry?> FindEntry(string slotId);

    Task<TimeSlot?> FindSlot(string slotId);

    Task<IReadOnlyList<OwnBooking>> OwnBookings(string clientId);

    Task<BookingDecision> Book(string slotId, string clientId);

    Task<CancelDecision> Cancel(string slotId, string clientId);

    Task<AuthDecision> Login(string email, string password);

    Task<AuthDecision> Register(string name, string email, string password);
}
