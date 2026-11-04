namespace FitnessCenter.Api.Models;

public sealed class BookingDecision
{
    public bool Accepted { get; set; }
    public BookingError Error { get; set; }
    public TimeSlot? Slot { get; set; }
    public ClientBooking? Created { get; set; }

    public BookingDecision()
    {
    }

    public BookingDecision(bool accepted, BookingError error, TimeSlot? slot, ClientBooking? created)
    {
        Accepted = accepted;
        Error = error;
        Slot = slot;
        Created = created;
    }
}
