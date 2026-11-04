namespace FitnessCenter.Api.Models;

public sealed class StaffOutcome<T>
{
    public StaffError Error { get; set; }
    public T? Value { get; set; }

    public StaffOutcome()
    {
    }

    public StaffOutcome(StaffError error, T? value)
    {
        Error = error;
        Value = value;
    }
}
