namespace FitnessCenter.Api.Dto.Staff;

public sealed class VisitRow
{
    public string SlotId { get; set; } = "";
    public string ClientId { get; set; } = "";
    public string ClientName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public bool Visited { get; set; }

    public VisitRow()
    {
    }

    public VisitRow(
        string slotId,
        string clientId,
        string clientName,
        string title,
        string date,
        string time,
        bool visited)
    {
        SlotId = slotId;
        ClientId = clientId;
        ClientName = clientName;
        Title = title;
        Date = date;
        Time = time;
        Visited = visited;
    }
}
