using FitnessCenter.Api.Auth;
using FitnessCenter.Api.Booking;

namespace FitnessCenter.Api.Data;

public sealed class MemoryFitnessStore : IFitnessStore
{
    private readonly object _gate = new();
    private readonly Dictionary<string, UserDocument> _users = new(StringComparer.Ordinal);
    private readonly Dictionary<string, WorkoutDocument> _workouts = new(StringComparer.Ordinal);
    private readonly Dictionary<string, SlotDocument> _slots = new(StringComparer.Ordinal);
    private readonly List<BookingDocument> _bookings = [];
    private bool _seeded;

    public Task EnsureSeeded()
    {
        lock (_gate)
        {
            if (_seeded)
            {
                return Task.CompletedTask;
            }

            foreach (var workout in DemoData.Workouts())
            {
                _workouts[workout.Id] = workout;
            }

            foreach (var slot in DemoData.Slots())
            {
                _slots[slot.Id] = slot;
            }

            foreach (var user in DemoData.Users())
            {
                _users[user.Email] = user;
            }

            _seeded = true;
            return Task.CompletedTask;
        }
    }

    public Task<IReadOnlyList<ScheduleEntry>> Schedule()
    {
        lock (_gate)
        {
            IReadOnlyList<ScheduleEntry> entries = _slots.Values.Select(ToEntry).ToList();
            return Task.FromResult(entries);
        }
    }

    public Task<ScheduleEntry?> FindEntry(string slotId)
    {
        lock (_gate)
        {
            return Task.FromResult(_slots.TryGetValue(slotId, out var slot) ? ToEntry(slot) : null);
        }
    }

    public Task<TimeSlot?> FindSlot(string slotId)
    {
        lock (_gate)
        {
            return Task.FromResult(_slots.TryGetValue(slotId, out var slot) ? new TimeSlot(slot.Id, slot.FreeSeats) : null);
        }
    }

    public Task<IReadOnlyList<OwnBooking>> OwnBookings(string clientId)
    {
        lock (_gate)
        {
            IReadOnlyList<OwnBooking> items = _bookings
                .Where(booking => booking.ClientId == clientId)
                .Select(ToOwn)
                .ToList();
            return Task.FromResult(items);
        }
    }

    public Task<BookingDecision> Book(string slotId, string clientId)
    {
        lock (_gate)
        {
            if (string.IsNullOrWhiteSpace(clientId))
            {
                return Task.FromResult(new BookingDecision(false, BookingError.EmptyClient, null, null));
            }

            if (string.IsNullOrWhiteSpace(slotId) || !_slots.TryGetValue(slotId, out var slot))
            {
                return Task.FromResult(new BookingDecision(false, BookingError.UnknownSlot, null, null));
            }

            var existing = _bookings
                .Where(booking => booking.SlotId == slotId)
                .Select(booking => new ClientBooking(booking.SlotId, booking.ClientId))
                .ToList();
            var decision = BookingPolicy.TryBook(new TimeSlot(slot.Id, slot.FreeSeats), clientId, existing);
            if (!decision.Accepted || decision.Created is null || decision.Slot is null)
            {
                return Task.FromResult(decision);
            }

            slot.FreeSeats = decision.Slot.FreeSeats;
            _bookings.Add(new BookingDocument
            {
                Id = BookingId(slotId, clientId),
                SlotId = slotId,
                ClientId = clientId,
            });
            return Task.FromResult(decision);
        }
    }

    public Task<CancelDecision> Cancel(string slotId, string clientId)
    {
        lock (_gate)
        {
            if (string.IsNullOrWhiteSpace(clientId))
            {
                return Task.FromResult(new CancelDecision(false, CancelError.EmptyClient, null));
            }

            if (string.IsNullOrWhiteSpace(slotId) || !_slots.TryGetValue(slotId, out var slot))
            {
                return Task.FromResult(new CancelDecision(false, CancelError.UnknownSlot, null));
            }

            var index = _bookings.FindIndex(booking => booking.Id == BookingId(slotId, clientId));
            if (index < 0)
            {
                return Task.FromResult(new CancelDecision(false, CancelError.NotBooked, new TimeSlot(slot.Id, slot.FreeSeats)));
            }

            _bookings.RemoveAt(index);
            if (slot.FreeSeats < slot.Capacity)
            {
                slot.FreeSeats++;
            }

            return Task.FromResult(new CancelDecision(true, CancelError.None, new TimeSlot(slot.Id, slot.FreeSeats)));
        }
    }

    public Task<AuthDecision> Login(string email, string password)
    {
        lock (_gate)
        {
            var key = Normalize(email);
            if (!_users.TryGetValue(key, out var user) || !PasswordHash.Verify(password ?? "", user.PasswordHash))
            {
                return Task.FromResult(new AuthDecision(false, AuthError.Invalid, null));
            }

            return Task.FromResult(new AuthDecision(true, AuthError.None, Profile(user)));
        }
    }

    public Task<AuthDecision> Register(string name, string email, string password)
    {
        lock (_gate)
        {
            var decision = Validate(name, email, password);
            if (decision is not null)
            {
                return Task.FromResult(decision);
            }

            var key = Normalize(email);
            if (_users.ContainsKey(key))
            {
                return Task.FromResult(new AuthDecision(false, AuthError.DuplicateEmail, null));
            }

            var user = new UserDocument
            {
                Id = "user-" + Guid.NewGuid().ToString("N"),
                Name = name.Trim(),
                Email = key,
                PasswordHash = PasswordHash.Hash(password),
                Role = DemoData.ClientRole,
            };
            _users[key] = user;
            return Task.FromResult(new AuthDecision(true, AuthError.None, Profile(user)));
        }
    }

    private ScheduleEntry ToEntry(SlotDocument slot)
    {
        return ScheduleMap.ToEntry(slot, _workouts[slot.WorkoutId]);
    }

    private OwnBooking ToOwn(BookingDocument booking)
    {
        var slot = _slots[booking.SlotId];
        return ScheduleMap.ToOwn(slot, _workouts[slot.WorkoutId]);
    }

    private AuthDecision? Validate(string name, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new AuthDecision(false, AuthError.EmptyName, null);
        }

        if (!IsEmail(email))
        {
            return new AuthDecision(false, AuthError.Invalid, null);
        }

        if (string.IsNullOrEmpty(password) || password.Length < 6)
        {
            return new AuthDecision(false, AuthError.WeakPassword, null);
        }

        return null;
    }

    internal static string Normalize(string email)
    {
        return (email ?? "").Trim().ToLowerInvariant();
    }

    internal static bool IsEmail(string email)
    {
        var key = Normalize(email);
        var at = key.IndexOf('@');
        return at > 0 && key.IndexOf('.', at + 1) > at + 1;
    }

    internal static string BookingId(string slotId, string clientId)
    {
        return slotId + ":" + clientId;
    }

    internal static UserProfile Profile(UserDocument user)
    {
        return new UserProfile(user.Id, user.Name, user.Email, user.Role);
    }
}
