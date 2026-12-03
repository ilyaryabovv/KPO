using FitnessCenter.Api.Database;
using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Models;
using FitnessCenter.Api.Repositories.Interfaces;
using FitnessCenter.Api.Services;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class SlotRepository : ISlotRepository
{
    private readonly IMongoCollection<DirectionDocument> _directions;
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<SlotDocument> _slots;
    private readonly IMongoCollection<BookingDocument> _bookings;
    private readonly IMongoCollection<VisitDocument> _visits;

    public SlotRepository(IMongoDatabase database)
    {
        _directions = database.GetCollection<DirectionDocument>("directions");
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _slots = database.GetCollection<SlotDocument>("slots");
        _bookings = database.GetCollection<BookingDocument>("bookings");
        _visits = database.GetCollection<VisitDocument>("visits");
    }

    public async Task<StaffOutcome<ScheduleEntry>> SaveSlot(string? id, SlotInput input, string trainerId)
    {
        var error = StaffRules.Slot(input);
        if (error != StaffError.None)
        {
            return new StaffOutcome<ScheduleEntry>(error, null);
        }

        var workout = await _workouts.Find(item => item.Id == input.WorkoutId).FirstOrDefaultAsync();
        if (workout is null || workout.TrainerId != trainerId)
        {
            return new StaffOutcome<ScheduleEntry>(StaffError.Forbidden, null);
        }

        SlotDocument slot;
        if (string.IsNullOrEmpty(id))
        {
            slot = new SlotDocument
            {
                Id = "slot-" + Guid.NewGuid().ToString("N"),
                FreeSeats = input.Capacity,
            };
        }
        else
        {
            slot = await _slots.Find(item => item.Id == id).FirstOrDefaultAsync();
            if (slot is null)
            {
                return new StaffOutcome<ScheduleEntry>(StaffError.NotFound, null);
            }

            var current = await _workouts.Find(item => item.Id == slot.WorkoutId).FirstOrDefaultAsync();
            if (current is null || current.TrainerId != trainerId)
            {
                return new StaffOutcome<ScheduleEntry>(StaffError.Forbidden, null);
            }

            var booked = await _bookings.CountDocumentsAsync(item => item.SlotId == id);
            if (input.Capacity < booked)
            {
                return new StaffOutcome<ScheduleEntry>(StaffError.Invalid, null);
            }

            slot.FreeSeats = input.Capacity - (int)booked;
        }

        slot.WorkoutId = input.WorkoutId.Trim();
        slot.Date = input.Date.Trim();
        slot.Time = input.Time.Trim();
        slot.Capacity = input.Capacity;
        if (string.IsNullOrEmpty(id))
        {
            await _slots.InsertOneAsync(slot);
        }
        else
        {
            await _slots.ReplaceOneAsync(item => item.Id == slot.Id, slot);
        }

        var directions = await DirectionsById();
        return new StaffOutcome<ScheduleEntry>(
            StaffError.None,
            ScheduleMap.ToEntry(slot, workout, DirectionTitle(directions, workout.DirectionId)));
    }

    public async Task<StaffError> DeleteSlot(string id, string trainerId)
    {
        var slot = await _slots.Find(item => item.Id == id).FirstOrDefaultAsync();
        if (slot is null)
        {
            return StaffError.NotFound;
        }

        var workout = await _workouts.Find(item => item.Id == slot.WorkoutId).FirstOrDefaultAsync();
        if (workout is null || workout.TrainerId != trainerId)
        {
            return StaffError.Forbidden;
        }

        var booked = await _bookings.Find(item => item.SlotId == id).AnyAsync();
        var visited = await _visits.Find(item => item.SlotId == id).AnyAsync();
        if (booked || visited)
        {
            return StaffError.InUse;
        }

        await _slots.DeleteOneAsync(item => item.Id == id);
        return StaffError.None;
    }

    private async Task<Dictionary<string, DirectionDocument>> DirectionsById()
    {
        var directions = await _directions.Find(Builders<DirectionDocument>.Filter.Empty).ToListAsync();
        return directions.ToDictionary(item => item.Id);
    }

    private static string DirectionTitle(IReadOnlyDictionary<string, DirectionDocument> directions, string directionId)
    {
        return directions.TryGetValue(directionId, out var direction) ? direction.Title : directionId;
    }
}
