using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Services;

internal static class StaffResults
{
    public static IResult Value<T>(StaffOutcome<T> outcome)
    {
        return outcome.Error == StaffError.None ? Results.Ok(outcome.Value) : Status(outcome.Error);
    }

    public static IResult Status(StaffError error)
    {
        return error switch
        {
            StaffError.None => Results.Ok(),
            StaffError.NotFound or StaffError.NotBooked => Results.NotFound(new { error = error.ToString() }),
            StaffError.InUse or StaffError.AlreadyVisited => Results.Conflict(new { error = error.ToString() }),
            StaffError.Forbidden => Results.Json(new { error = error.ToString() }, statusCode: StatusCodes.Status403Forbidden),
            _ => Results.BadRequest(new { error = error.ToString() }),
        };
    }
}
