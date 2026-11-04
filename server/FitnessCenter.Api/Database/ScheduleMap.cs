using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Dto.Catalog;
using FitnessCenter.Api.Dto.Staff;

namespace FitnessCenter.Api.Database;

internal static class ScheduleMap
{
    public static ScheduleEntry ToEntry(SlotDocument slot, WorkoutDocument workout, string directionTitle)
    {
        return new ScheduleEntry
        {
            SlotId = slot.Id,
            WorkoutId = workout.Id,
            DirectionId = workout.DirectionId,
            Direction = directionTitle,
            Title = workout.Title,
            Description = workout.Description,
            TrainerId = workout.TrainerId,
            Trainer = workout.Trainer,
            Hall = workout.Hall,
            DurationMinutes = workout.DurationMinutes,
            Level = workout.Level,
            Audience = workout.Audience,
            Gear = workout.Gear,
            ImageUrl = workout.ImageUrl,
            Date = slot.Date,
            Time = slot.Time,
            Capacity = slot.Capacity,
            FreeSeats = slot.FreeSeats,
        };
    }

    public static ScheduleEntryLite ToLite(SlotDocument slot, WorkoutDocument workout)
    {
        return new ScheduleEntryLite
        {
            SlotId = slot.Id,
            Title = workout.Title,
            DirectionId = workout.DirectionId,
            TrainerId = workout.TrainerId,
            Trainer = workout.Trainer,
            Date = slot.Date,
            Time = slot.Time,
            FreeSeats = slot.FreeSeats,
            Capacity = slot.Capacity,
        };
    }

    public static OwnBooking ToOwn(SlotDocument slot, WorkoutDocument workout)
    {
        return new OwnBooking
        {
            SlotId = slot.Id,
            Title = workout.Title,
            Date = slot.Date,
            Time = slot.Time,
            Hall = workout.Hall,
            Trainer = workout.Trainer,
        };
    }

    public static WorkoutRow ToWorkout(WorkoutDocument workout)
    {
        return new WorkoutRow
        {
            Id = workout.Id,
            Title = workout.Title,
            Description = workout.Description,
            TrainerId = workout.TrainerId,
            Trainer = workout.Trainer,
            DirectionId = workout.DirectionId,
            Hall = workout.Hall,
            DurationMinutes = workout.DurationMinutes,
            Level = workout.Level,
            Audience = workout.Audience,
            Gear = workout.Gear,
            ImageUrl = workout.ImageUrl,
        };
    }
}
