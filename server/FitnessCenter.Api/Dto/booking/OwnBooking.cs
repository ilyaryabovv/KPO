namespace FitnessCenter.Api.Dto.Booking;

public sealed class OwnBooking
{
    public string SlotId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public string Hall { get; set; } = "";
    public string Trainer { get; set; } = "";
}
