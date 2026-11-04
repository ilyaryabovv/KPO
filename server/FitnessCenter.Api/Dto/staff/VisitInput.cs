namespace FitnessCenter.Api.Dto.Staff;

public sealed class VisitInput
{
    public string SlotId { get; set; } = "";
    public string ClientId { get; set; } = "";

    public VisitInput()
    {
    }

    public VisitInput(string slotId, string clientId)
    {
        SlotId = slotId;
        ClientId = clientId;
    }
}
