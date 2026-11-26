using FitnessCenter.Api.Booking;

namespace FitnessCenter.Api.Data;

internal static class ScheduleMap
{
    public static ScheduleEntry ToEntry(SlotDocument slot, WorkoutDocument workout)
    {
        return new ScheduleEntry(
            slot.Id,
            workout.Title,
            workout.Description,
            workout.Trainer,
            workout.Hall,
            workout.DurationMinutes,
            slot.Date,
            slot.Time,
            slot.Capacity,
            slot.FreeSeats);
    }

    public static OwnBooking ToOwn(SlotDocument slot, WorkoutDocument workout)
    {
        return new OwnBooking(slot.Id, workout.Title, slot.Date, slot.Time, workout.Hall, workout.Trainer);
    }
}
