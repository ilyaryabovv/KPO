namespace FitnessCenter.Api.Models;

public enum BookingError
{
    None = 0,
    EmptyClient = 1,
    UnknownSlot = 2,
    NoFreeSeats = 3,
    Duplicate = 4,
}
