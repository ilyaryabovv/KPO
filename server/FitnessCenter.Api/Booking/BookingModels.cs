namespace FitnessCenter.Api.Booking;

public sealed record TimeSlot(string Id, int FreeSeats);

public sealed record ClientBooking(string SlotId, string ClientId);

public enum BookingError
{
    None = 0,
    EmptyClient = 1,
    UnknownSlot = 2,
    NoFreeSeats = 3,
    Duplicate = 4,
}

public sealed record BookingDecision(
    bool Accepted,
    BookingError Error,
    TimeSlot? Slot,
    ClientBooking? Created);

public sealed record ScheduleEntry(
    string SlotId,
    string Title,
    string Description,
    string Trainer,
    string Hall,
    int DurationMinutes,
    string Date,
    string Time,
    int Capacity,
    int FreeSeats);

public sealed record OwnBooking(
    string SlotId,
    string Title,
    string Date,
    string Time,
    string Hall,
    string Trainer);

public enum CancelError
{
    None = 0,
    EmptyClient = 1,
    UnknownSlot = 2,
    NotBooked = 3,
}

public sealed record CancelDecision(bool Accepted, CancelError Error, TimeSlot? Slot);
