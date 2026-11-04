using FitnessCenter.Api.Database;
using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Models;
using FitnessCenter.Api.Repositories.Interfaces;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class ScheduleRepository : IScheduleRepository
{
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<DirectionDocument> _directions;
    private readonly IMongoCollection<SlotDocument> _slots;

    public ScheduleRepository(IMongoDatabase database)
    {
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _directions = database.GetCollection<DirectionDocument>("directions");
        _slots = database.GetCollection<SlotDocument>("slots");
    }

    public async Task<IReadOnlyList<ScheduleEntry>> Schedule(string? directionId = null, string? trainerId = null, bool freeOnly = false)
    {
        var slots = await _slots.Find(Builders<SlotDocument>.Filter.Empty).ToListAsync();
        var workouts = await WorkoutsById();
        var directions = await DirectionsById();
        return slots
            .Select(slot =>
            {
                var workout = workouts[slot.WorkoutId];
                return ScheduleMap.ToEntry(slot, workout, DirectionTitle(directions, workout.DirectionId));
            })
            .Where(entry => string.IsNullOrEmpty(directionId) || entry.DirectionId == directionId)
            .Where(entry => string.IsNullOrEmpty(trainerId) || entry.TrainerId == trainerId)
            .Where(entry => !freeOnly || entry.FreeSeats > 0)
            .ToList();
    }

    public async Task<ScheduleEntry?> FindEntry(string slotId)
    {
        var slot = await _slots.Find(item => item.Id == slotId).FirstOrDefaultAsync();
        if (slot is null)
        {
            return null;
        }

        var workout = await _workouts.Find(item => item.Id == slot.WorkoutId).FirstAsync();
        var directions = await DirectionsById();
        return ScheduleMap.ToEntry(slot, workout, DirectionTitle(directions, workout.DirectionId));
    }

    public async Task<TimeSlot?> FindSlot(string slotId)
    {
        var slot = await _slots.Find(item => item.Id == slotId).FirstOrDefaultAsync();
        return slot is null ? null : new TimeSlot(slot.Id, slot.FreeSeats);
    }

    private async Task<Dictionary<string, WorkoutDocument>> WorkoutsById()
    {
        var workouts = await _workouts.Find(Builders<WorkoutDocument>.Filter.Empty).ToListAsync();
        return workouts.ToDictionary(workout => workout.Id);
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
