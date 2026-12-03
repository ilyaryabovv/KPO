using FitnessCenter.Api.Database;
using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Catalog;
using FitnessCenter.Api.Repositories.Interfaces;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class DirectionRepository : IDirectionRepository
{
    private readonly IMongoCollection<DirectionDocument> _directions;
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<SlotDocument> _slots;

    public DirectionRepository(IMongoDatabase database)
    {
        _directions = database.GetCollection<DirectionDocument>("directions");
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _slots = database.GetCollection<SlotDocument>("slots");
    }

    public async Task<IReadOnlyList<DirectionCard>> Directions()
    {
        var directions = await _directions.Find(Builders<DirectionDocument>.Filter.Empty).ToListAsync();
        var workouts = await WorkoutsById();
        var slots = await _slots.Find(Builders<SlotDocument>.Filter.Empty).ToListAsync();
        return directions
            .OrderBy(item => item.Title)
            .Select(item => new DirectionCard(
                item.Id,
                item.Title,
                item.Summary,
                item.ImageUrl,
                item.DefaultAudience,
                item.DefaultGear,
                slots.Count(slot => workouts[slot.WorkoutId].DirectionId == item.Id)))
            .ToList();
    }

    public async Task<DirectionPage?> FindDirection(string id)
    {
        var direction = await _directions.Find(item => item.Id == id).FirstOrDefaultAsync();
        if (direction is null)
        {
            return null;
        }

        var workouts = await _workouts.Find(item => item.DirectionId == id).ToListAsync();
        var slots = await _slots.Find(Builders<SlotDocument>.Filter.Empty).ToListAsync();
        var byId = workouts.ToDictionary(item => item.Id);
        var upcoming = slots
            .Where(slot => byId.ContainsKey(slot.WorkoutId))
            .Select(slot => ScheduleMap.ToLite(slot, byId[slot.WorkoutId]))
            .ToList();
        return new DirectionPage(
            direction.Id,
            direction.Title,
            direction.Summary,
            direction.ImageUrl,
            direction.DefaultAudience,
            direction.DefaultGear,
            workouts.OrderBy(item => item.Title).Select(ScheduleMap.ToWorkout).ToList(),
            upcoming);
    }

    private async Task<Dictionary<string, WorkoutDocument>> WorkoutsById()
    {
        var workouts = await _workouts.Find(Builders<WorkoutDocument>.Filter.Empty).ToListAsync();
        return workouts.ToDictionary(workout => workout.Id);
    }
}
