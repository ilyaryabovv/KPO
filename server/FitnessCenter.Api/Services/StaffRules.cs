using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Services;

internal static class StaffRules
{
    public static StaffError Workout(WorkoutInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Title)
            || string.IsNullOrWhiteSpace(input.Hall)
            || string.IsNullOrWhiteSpace(input.DirectionId))
        {
            return StaffError.Empty;
        }

        return input.DurationMinutes <= 0 ? StaffError.Invalid : StaffError.None;
    }

    public static StaffError Slot(SlotInput input, DateTime? now = null)
    {
        if (string.IsNullOrWhiteSpace(input.WorkoutId)
            || string.IsNullOrWhiteSpace(input.Date)
            || string.IsNullOrWhiteSpace(input.Time))
        {
            return StaffError.Empty;
        }

        if (input.Capacity <= 0)
        {
            return StaffError.Invalid;
        }

        if (!DateTime.TryParseExact(
                input.Date.Trim() + " " + input.Time.Trim(),
                "dd.MM.yyyy HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var start))
        {
            return StaffError.Invalid;
        }

        return start <= (now ?? DateTime.Now) ? StaffError.Invalid : StaffError.None;
    }
}
