using System.Security.Claims;
using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Models;
using FitnessCenter.Api.Repositories.Interfaces;

namespace FitnessCenter.Api.Services;

public sealed class BookingService(IBookingRepository bookings)
{
    public async Task<IResult> Own(ClaimsPrincipal user)
    {
        var clientId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrEmpty(clientId)
            ? Results.Unauthorized()
            : Results.Ok(await bookings.OwnBookings(clientId));
    }

    public async Task<IResult> Book(SlotRequest request, ClaimsPrincipal user)
    {
        var clientId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(clientId))
        {
            return Results.Unauthorized();
        }

        var decision = await bookings.Book(request.SlotId, clientId);
        if (decision.Accepted)
        {
            return Results.Ok(decision);
        }

        return decision.Error switch
        {
            BookingError.UnknownSlot => Results.NotFound(decision),
            BookingError.Duplicate => Results.Conflict(decision),
            _ => Results.BadRequest(decision),
        };
    }

    public async Task<IResult> Cancel(string slotId, ClaimsPrincipal user)
    {
        var clientId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(clientId))
        {
            return Results.Unauthorized();
        }

        var decision = await bookings.Cancel(slotId, clientId);
        if (decision.Accepted)
        {
            return Results.Ok(decision);
        }

        return decision.Error switch
        {
            CancelError.UnknownSlot or CancelError.NotBooked => Results.NotFound(decision),
            _ => Results.BadRequest(decision),
        };
    }
}
