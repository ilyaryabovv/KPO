namespace FitnessCenter.Api.Models;

public sealed class CancelDecision
{
    public bool Accepted { get; set; }
    public CancelError Error { get; set; }
    public TimeSlot? Slot { get; set; }

    public CancelDecision()
    {
    }

    public CancelDecision(bool accepted, CancelError error, TimeSlot? slot)
    {
        Accepted = accepted;
        Error = error;
        Slot = slot;
    }
}
