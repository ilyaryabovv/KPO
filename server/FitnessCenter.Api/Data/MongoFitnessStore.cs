using FitnessCenter.Api.Auth;
using FitnessCenter.Api.Booking;
using MongoDB.Driver;

namespace FitnessCenter.Api.Data;

public sealed class MongoFitnessStore : IFitnessStore
{
    private readonly IMongoCollection<UserDocument> _users;
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<SlotDocument> _slots;
    private readonly IMongoCollection<BookingDocument> _bookings;

    public MongoFitnessStore(IMongoDatabase database)
    {
        _users = database.GetCollection<UserDocument>("users");
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _slots = database.GetCollection<SlotDocument>("slots");
        _bookings = database.GetCollection<BookingDocument>("bookings");
    }

    public async Task EnsureSeeded()
    {
        await _users.Indexes.CreateOneAsync(new CreateIndexModel<UserDocument>(
            Builders<UserDocument>.IndexKeys.Ascending(user => user.Email),
            new CreateIndexOptions { Unique = true }));

        if (await _workouts.CountDocumentsAsync(Builders<WorkoutDocument>.Filter.Empty) == 0)
        {
            await _workouts.InsertManyAsync(DemoData.Workouts());
            await _slots.InsertManyAsync(DemoData.Slots());
        }

        foreach (var user in DemoData.Users())
        {
            var exists = await _users.Find(item => item.Email == user.Email).AnyAsync();
            if (!exists)
            {
                await _users.InsertOneAsync(user);
            }
        }
    }

    public async Task<IReadOnlyList<ScheduleEntry>> Schedule()
    {
        var slots = await _slots.Find(Builders<SlotDocument>.Filter.Empty).ToListAsync();
        var workouts = await WorkoutsById();
        return slots.Select(slot => ScheduleMap.ToEntry(slot, workouts[slot.WorkoutId])).ToList();
    }

    public async Task<ScheduleEntry?> FindEntry(string slotId)
    {
        var slot = await _slots.Find(item => item.Id == slotId).FirstOrDefaultAsync();
        if (slot is null)
        {
            return null;
        }

        var workout = await _workouts.Find(item => item.Id == slot.WorkoutId).FirstAsync();
        return ScheduleMap.ToEntry(slot, workout);
    }

    public async Task<TimeSlot?> FindSlot(string slotId)
    {
        var slot = await _slots.Find(item => item.Id == slotId).FirstOrDefaultAsync();
        return slot is null ? null : new TimeSlot(slot.Id, slot.FreeSeats);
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
                Id = MemoryFitnessStore.BookingId(slotId, clientId),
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

        var deleted = await _bookings.DeleteOneAsync(item => item.Id == MemoryFitnessStore.BookingId(slotId, clientId));
        if (deleted.DeletedCount == 0)
        {
            return new CancelDecision(false, CancelError.NotBooked, new TimeSlot(slot.Id, slot.FreeSeats));
        }

        await ReturnSeat(slotId, slot.Capacity);
        var fresh = await _slots.Find(item => item.Id == slotId).FirstAsync();
        return new CancelDecision(true, CancelError.None, new TimeSlot(fresh.Id, fresh.FreeSeats));
    }

    public async Task<AuthDecision> Login(string email, string password)
    {
        var key = MemoryFitnessStore.Normalize(email);
        var user = await _users.Find(item => item.Email == key).FirstOrDefaultAsync();
        if (user is null || !PasswordHash.Verify(password ?? "", user.PasswordHash))
        {
            return new AuthDecision(false, AuthError.Invalid, null);
        }

        return new AuthDecision(true, AuthError.None, MemoryFitnessStore.Profile(user));
    }

    public async Task<AuthDecision> Register(string name, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new AuthDecision(false, AuthError.EmptyName, null);
        }

        if (!MemoryFitnessStore.IsEmail(email))
        {
            return new AuthDecision(false, AuthError.Invalid, null);
        }

        if (string.IsNullOrEmpty(password) || password.Length < 6)
        {
            return new AuthDecision(false, AuthError.WeakPassword, null);
        }

        var key = MemoryFitnessStore.Normalize(email);
        var user = new UserDocument
        {
            Id = "user-" + Guid.NewGuid().ToString("N"),
            Name = name.Trim(),
            Email = key,
            PasswordHash = PasswordHash.Hash(password),
            Role = DemoData.ClientRole,
        };

        try
        {
            await _users.InsertOneAsync(user);
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return new AuthDecision(false, AuthError.DuplicateEmail, null);
        }

        return new AuthDecision(true, AuthError.None, MemoryFitnessStore.Profile(user));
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
