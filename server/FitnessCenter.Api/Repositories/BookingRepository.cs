using FitnessCenter.Api.Database;
using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Models;
using FitnessCenter.Api.Repositories.Interfaces;
using FitnessCenter.Api.Services;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<SlotDocument> _slots;
    private readonly IMongoCollection<BookingDocument> _bookings;

    public BookingRepository(IMongoDatabase database)
    {
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _slots = database.GetCollection<SlotDocument>("slots");
        _bookings = database.GetCollection<BookingDocument>("bookings");
    }

    public async Task<IReadOnlyList<OwnBooking>> OwnBookings(string clientId)
    {
        var bookings = await _bookings.Find(item => item.ClientId == clientId).ToListAsync();
        var workouts = await WorkoutsById();
        var result = new List<OwnBooking>();
        foreach (var booking in bookings)
        {
            var slot = await _slots.Find(item => item.Id == booking.SlotId).FirstAsync();
            result.Add(ScheduleMap.ToOwn(slot, workouts[slot.WorkoutId]));
        }

        return result;
    }

    public async Task<BookingDecision> Book(string slotId, string clientId)
    {
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return new BookingDecision(false, BookingError.EmptyClient, null, null);
        }

        var slot = await _slots.Find(item => item.Id == slotId).FirstOrDefaultAsync();
        if (slot is null)
        {
            return new BookingDecision(false, BookingError.UnknownSlot, null, null);
        }

        var existing = await _bookings.Find(item => item.SlotId == slotId && item.ClientId == clientId).ToListAsync();
        var decision = BookingPolicy.TryBook(
            new TimeSlot(slot.Id, slot.FreeSeats),
            clientId,
            existing.Select(item => new ClientBooking(item.SlotId, item.ClientId)).ToList());
        if (!decision.Accepted || decision.Created is null)
        {
            return decision;
        }

        var taken = await _slots.UpdateOneAsync(
            item => item.Id == slotId && item.FreeSeats > 0,
            Builders<SlotDocument>.Update.Inc(item => item.FreeSeats, -1));
        if (taken.ModifiedCount == 0)
        {
            return new BookingDecision(false, BookingError.NoFreeSeats, new TimeSlot(slot.Id, slot.FreeSeats), null);
        }

        try
        {
            await _bookings.InsertOneAsync(new BookingDocument
            {
                Id = StoreHelpers.BookingId(slotId, clientId),
                SlotId = slotId,
                ClientId = clientId,
            });
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            await ReturnSeat(slotId, slot.Capacity);
            var fresh = await _slots.Find(item => item.Id == slotId).FirstAsync();
            return new BookingDecision(false, BookingError.Duplicate, new TimeSlot(fresh.Id, fresh.FreeSeats), null);
        }

        var updated = await _slots.Find(item => item.Id == slotId).FirstAsync();
        return new BookingDecision(true, BookingError.None, new TimeSlot(updated.Id, updated.FreeSeats), decision.Created);
    }

    public async Task<CancelDecision> Cancel(string slotId, string clientId)
    {
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return new CancelDecision(false, CancelError.EmptyClient, null);
        }

        var slot = await _slots.Find(item => item.Id == slotId).FirstOrDefaultAsync();
        if (slot is null)
        {
            return new CancelDecision(false, CancelError.UnknownSlot, null);
        }

        var deleted = await _bookings.DeleteOneAsync(item => item.Id == StoreHelpers.BookingId(slotId, clientId));
        if (deleted.DeletedCount == 0)
        {
            return new CancelDecision(false, CancelError.NotBooked, new TimeSlot(slot.Id, slot.FreeSeats));
        }

        await ReturnSeat(slotId, slot.Capacity);
        var fresh = await _slots.Find(item => item.Id == slotId).FirstAsync();
        return new CancelDecision(true, CancelError.None, new TimeSlot(fresh.Id, fresh.FreeSeats));
    }

    private async Task<Dictionary<string, WorkoutDocument>> WorkoutsById()
    {
        var workouts = await _workouts.Find(Builders<WorkoutDocument>.Filter.Empty).ToListAsync();
        return workouts.ToDictionary(workout => workout.Id);
    }

    private Task ReturnSeat(string slotId, int capacity)
    {
        return _slots.UpdateOneAsync(
            item => item.Id == slotId && item.FreeSeats < capacity,
            Builders<SlotDocument>.Update.Inc(item => item.FreeSeats, 1));
    }
}
