using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Repositories;

internal static class StoreHelpers
{
    public static string Normalize(string email)
    {
        return (email ?? "").Trim().ToLowerInvariant();
    }

    public static bool IsEmail(string email)
    {
        var key = Normalize(email);
        var at = key.IndexOf('@');
        return at > 0 && key.IndexOf('.', at + 1) > at + 1;
    }

    public static string BookingId(string slotId, string clientId)
    {
        return slotId + ":" + clientId;
    }

    public static UserProfile Profile(UserDocument user)
    {
        return new UserProfile(user.Id, user.Name, user.Email, user.Role, user.TrainerId);
    }

    public static DateTime? ParseSlotStart(string date, string time)
    {
        if (!DateTime.TryParseExact(
                date + " " + time,
                "dd.MM.yyyy HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var start))
        {
            return null;
        }

        return start;
    }
}
