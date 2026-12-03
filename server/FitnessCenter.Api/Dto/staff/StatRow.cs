namespace FitnessCenter.Api.Dto.Staff;

public sealed class StatRow
{
    public string Title { get; set; } = "";
    public string Direction { get; set; } = "";
    public int Visits { get; set; }
    public int Bookings { get; set; }

    public StatRow()
    {
    }

    public StatRow(string title, string direction, int visits, int bookings)
    {
        Title = title;
        Direction = direction;
        Visits = visits;
        Bookings = bookings;
    }
}
