namespace FitnessCenter.Api.Dto.Booking;

public sealed class SlotRequest
{
    public string SlotId { get; set; } = "";

    public SlotRequest()
    {
    }

    public SlotRequest(string slotId)
    {
        SlotId = slotId;
    }
}
