using System.Security.Claims;
using FitnessCenter.Api.Database;
using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Services;

namespace FitnessCenter.Api.Controllers;

public static class BookingsController
{
    public static void MapBookingsEndpoints(this WebApplication app)
    {
        var bookings = app.MapGroup("/api/bookings").RequireAuthorization(policy => policy.RequireRole(DemoData.ClientRole));
        bookings.MapGet("/", (ClaimsPrincipal user, BookingService booking) => booking.Own(user));
        bookings.MapPost("/", (SlotRequest request, ClaimsPrincipal user, BookingService booking) => booking.Book(request, user));
        bookings.MapPost("/{slotId}/cancel", (string slotId, ClaimsPrincipal user, BookingService booking) => booking.Cancel(slotId, user));
    }
}
