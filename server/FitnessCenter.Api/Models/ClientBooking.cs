namespace FitnessCenter.Api.Models;

public sealed class ClientBooking
{
    public string SlotId { get; set; } = "";
    public string ClientId { get; set; } = "";

    public ClientBooking()
    {
    }

    public ClientBooking(string slotId, string clientId)
    {
        SlotId = slotId;
        ClientId = clientId;
    }
}
