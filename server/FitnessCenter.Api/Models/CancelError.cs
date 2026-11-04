namespace FitnessCenter.Api.Models;

public enum CancelError
{
    None = 0,
    EmptyClient = 1,
    UnknownSlot = 2,
    NotBooked = 3,
}
