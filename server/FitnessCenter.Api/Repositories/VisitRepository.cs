using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Models;
using FitnessCenter.Api.Repositories.Interfaces;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class VisitRepository : IVisitRepository
{
    private readonly IMongoCollection<UserDocument> _users;
    private readonly IMongoCollection<DirectionDocument> _directions;
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<SlotDocument> _slots;
    private readonly IMongoCollection<BookingDocument> _bookings;
    private readonly IMongoCollection<VisitDocument> _visits;

    public VisitRepository(IMongoDatabase database)
    {
        _users = database.GetCollection<UserDocument>("users");
        _directions = database.GetCollection<DirectionDocument>("directions");
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _slots = database.GetCollection<SlotDocument>("slots");
        _bookings = database.GetCollection<BookingDocument>("bookings");
        _visits = database.GetCollection<VisitDocument>("visits");
    }

    public async Task<IReadOnlyList<VisitSlotCard>> VisitBoard()
    {
        var now = DateTime.Now;
        var oldest = now.AddDays(-7);
        var slots = await _slots.Find(Builders<SlotDocument>.Filter.Empty).ToListAsync();
        var workouts = await WorkoutsById();
        var directions = await DirectionsById();
        var bookings = await _bookings.Find(Builders<BookingDocument>.Filter.Empty).ToListAsync();
        var visits = await _visits.Find(Builders<VisitDocument>.Filter.Empty).ToListAsync();
        var visitIds = visits.Select(item => item.Id).ToHashSet(StringComparer.Ordinal);
        var bookedBySlot = bookings
            .GroupBy(item => item.SlotId)
            .ToDictionary(group => group.Key, group => group.ToList());

        return slots
            .Select(slot =>
            {
                var start = StoreHelpers.ParseSlotStart(slot.Date, slot.Time);
                if (start is null
                    || start.Value > now
                    || start.Value < oldest
                    || !bookedBySlot.TryGetValue(slot.Id, out var slotBookings)
                    || !workouts.TryGetValue(slot.WorkoutId, out var workout))
                {
                    return null;
                }

                var direction = directions.TryGetValue(workout.DirectionId, out var row)
                    ? row.Title
                    : workout.DirectionId;
                var visited = slotBookings.Count(item => visitIds.Contains(item.Id));
                return new VisitSlotCard(
                    slot.Id,
                    workout.Title,
                    direction,
                    workout.Trainer,
                    slot.Date,
                    slot.Time,
                    slotBookings.Count,
                    visited);
            })
            .Where(item => item is not null)
            .Select(item => item!)
            .OrderByDescending(item => StoreHelpers.ParseSlotStart(item.Date, item.Time) ?? DateTime.MinValue)
            .ToList();
    }

    public async Task<IReadOnlyList<VisitRow>> Visits(string slotId)
    {
        var slot = await _slots.Find(item => item.Id == slotId).FirstOrDefaultAsync();
        if (slot is null)
        {
            return [];
        }

        var workout = await _workouts.Find(item => item.Id == slot.WorkoutId).FirstAsync();
        var bookings = await _bookings.Find(item => item.SlotId == slotId).ToListAsync();
        var rows = new List<VisitRow>();
        foreach (var booking in bookings)
        {
            var user = await _users.Find(item => item.Id == booking.ClientId).FirstOrDefaultAsync();
            var visited = await _visits.Find(item => item.Id == booking.Id).AnyAsync();
            rows.Add(new VisitRow(
                slot.Id,
                booking.ClientId,
                user?.Name ?? booking.ClientId,
                workout.Title,
                slot.Date,
                slot.Time,
                visited));
        }

        return rows;
    }

    public async Task<StaffError> MarkVisit(string slotId, string clientId)
    {
        if (await _slots.Find(item => item.Id == slotId).AnyAsync() == false)
        {
            return StaffError.NotFound;
        }

        var bookingId = StoreHelpers.BookingId(slotId, clientId);
        if (await _bookings.Find(item => item.Id == bookingId).AnyAsync() == false)
        {
            return StaffError.NotBooked;
        }

        if (await _visits.Find(item => item.Id == bookingId).AnyAsync())
        {
            return StaffError.AlreadyVisited;
        }

        await _visits.InsertOneAsync(new VisitDocument { Id = bookingId, SlotId = slotId, ClientId = clientId });
        return StaffError.None;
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
