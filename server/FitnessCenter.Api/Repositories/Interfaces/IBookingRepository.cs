using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Repositories.Interfaces;

public interface IBookingRepository
{
    Task<IReadOnlyList<OwnBooking>> OwnBookings(string clientId);

    Task<BookingDecision> Book(string slotId, string clientId);

    Task<CancelDecision> Cancel(string slotId, string clientId);
}
