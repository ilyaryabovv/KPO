namespace FitnessCenter.Api.Dto.Staff;

public sealed class SlotInput
{
    public string WorkoutId { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public int Capacity { get; set; }

    public SlotInput()
    {
    }

    public SlotInput(string workoutId, string date, string time, int capacity)
    {
        WorkoutId = workoutId;
        Date = date;
        Time = time;
        Capacity = capacity;
    }
}
