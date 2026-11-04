using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Repositories.Interfaces;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class StatisticsRepository : IStatisticsRepository
{
    private readonly IMongoCollection<DirectionDocument> _directions;
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<SlotDocument> _slots;
    private readonly IMongoCollection<BookingDocument> _bookings;
    private readonly IMongoCollection<VisitDocument> _visits;

    public StatisticsRepository(IMongoDatabase database)
    {
        _directions = database.GetCollection<DirectionDocument>("directions");
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _slots = database.GetCollection<SlotDocument>("slots");
        _bookings = database.GetCollection<BookingDocument>("bookings");
        _visits = database.GetCollection<VisitDocument>("visits");
    }

    public async Task<IReadOnlyList<StatRow>> Statistics()
    {
        var visits = await _visits.Find(Builders<VisitDocument>.Filter.Empty).ToListAsync();
        var bookings = await _bookings.Find(Builders<BookingDocument>.Filter.Empty).ToListAsync();
        var workouts = await WorkoutsById();
        var directions = await DirectionsById();
        var slotDocs = await _slots.Find(Builders<SlotDocument>.Filter.Empty).ToListAsync();
        var slotById = slotDocs.ToDictionary(item => item.Id);
        var visitCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        var bookingCounts = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var visit in visits)
        {
            if (!slotById.TryGetValue(visit.SlotId, out var slot)
                || !workouts.TryGetValue(slot.WorkoutId, out var workout))
            {
                continue;
            }

            visitCounts[workout.Title] = visitCounts.GetValueOrDefault(workout.Title) + 1;
        }

        foreach (var booking in bookings)
        {
            if (!slotById.TryGetValue(booking.SlotId, out var slot)
                || !workouts.TryGetValue(slot.WorkoutId, out var workout))
            {
                continue;
            }

            bookingCounts[workout.Title] = bookingCounts.GetValueOrDefault(workout.Title) + 1;
        }

        return workouts.Values
            .OrderByDescending(item => visitCounts.GetValueOrDefault(item.Title))
            .ThenBy(item => item.Title)
            .Select(item =>
            {
                var direction = directions.TryGetValue(item.DirectionId, out var row)
                    ? row.Title
                    : item.DirectionId;
                return new StatRow(
                    item.Title,
                    direction,
                    visitCounts.GetValueOrDefault(item.Title),
                    bookingCounts.GetValueOrDefault(item.Title));
            })
            .ToList();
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
}
