using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FitnessCenter.Api.Database;
using FitnessCenter.Api.Dto.Auth;
using FitnessCenter.Api.Dto.Booking;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Tests;

public sealed class StaffEndpointTests
{
    [Fact]
    public async Task Client_cannot_create_a_workout()
    {
        await using var factory = new ApiFactory();
        var client = await Login(factory, "anna@fitness.local");

        var response = await client.PostAsJsonAsync("/api/staff/workouts", SampleWorkout());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Staff_cannot_create_a_workout()
    {
        await using var factory = new ApiFactory();
        var staff = await Login(factory, "olga@fitness.local");

        var response = await staff.PostAsJsonAsync("/api/staff/workouts", SampleWorkout());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Trainer_adds_a_workout_and_a_slot_to_the_schedule()
    {
        await using var factory = new ApiFactory();
        var trainer = await Login(factory, "anna.sokolova@fitness.local");

        var created = await trainer.PostAsJsonAsync("/api/staff/workouts", SampleWorkout());
        created.EnsureSuccessStatusCode();
        var workout = await created.Content.ReadFromJsonAsync<WorkoutRow>();
        Assert.NotNull(workout);
        Assert.Equal("trainer-anna", workout.TrainerId);
        Assert.Equal("yoga", workout.DirectionId);

        var futureDate = DateTime.Today.AddDays(7).ToString("dd.MM.yyyy");
        var slot = await trainer.PostAsJsonAsync(
            "/api/staff/slots",
            new SlotInput(workout.Id, futureDate, "19:00", 8));
        slot.EnsureSuccessStatusCode();

        var schedule = await factory.CreateClient().GetFromJsonAsync<List<ScheduleEntry>>("/api/schedule");
        Assert.NotNull(schedule);
        Assert.Contains(schedule, entry => entry.Title == "Пилатес" && entry.FreeSeats == 8 && entry.Date == futureDate);
    }

    [Fact]
    public async Task Workout_with_a_slot_cannot_be_deleted()
    {
        await using var factory = new ApiFactory();
        var trainer = await Login(factory, "anna.sokolova@fitness.local");

        var response = await trainer.DeleteAsync("/api/staff/workouts/yoga");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Client_renames_the_profile()
    {
        await using var factory = new ApiFactory();
        var client = await Login(factory, "anna@fitness.local");

        var response = await client.PutAsJsonAsync("/api/profile", new NameInput("Анна К."));
        response.EnsureSuccessStatusCode();
        var profile = await response.Content.ReadFromJsonAsync<UserProfile>();

        Assert.NotNull(profile);
        Assert.Equal("Анна К.", profile.Name);
    }

    [Fact]
    public async Task Empty_profile_name_is_rejected()
    {
        await using var factory = new ApiFactory();
        var client = await Login(factory, "anna@fitness.local");

        var response = await client.PutAsJsonAsync("/api/profile", new NameInput("  "));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Visit_requires_a_booking_and_then_counts_in_statistics()
    {
        await using var factory = new ApiFactory();
        var anna = await Login(factory, "anna@fitness.local");
        var staff = await Login(factory, "olga@fitness.local");
        Assert.Equal(HttpStatusCode.OK, (await anna.PostAsJsonAsync("/api/bookings", new SlotRequest(DemoData.MorningYogaId))).StatusCode);

        var missing = await staff.PostAsJsonAsync("/api/staff/visits", new VisitInput(DemoData.MorningYogaId, "client-peter"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var marked = await staff.PostAsJsonAsync("/api/staff/visits", new VisitInput(DemoData.MorningYogaId, "client-anna"));
        Assert.Equal(HttpStatusCode.OK, marked.StatusCode);

        var again = await staff.PostAsJsonAsync("/api/staff/visits", new VisitInput(DemoData.MorningYogaId, "client-anna"));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        var board = await staff.GetFromJsonAsync<List<VisitSlotCard>>("/api/staff/visit-board");
        Assert.NotNull(board);
        Assert.Contains(board, card => card.SlotId == DemoData.MorningYogaId && card.Booked >= 1);

        var stats = await staff.GetFromJsonAsync<List<StatRow>>("/api/staff/statistics");
        Assert.NotNull(stats);
        var yoga = Assert.Single(stats, row => row.Title == "Утренняя йога");
        Assert.Equal(1, yoga.Visits);
        Assert.True(yoga.Bookings >= 1);
        Assert.Contains(stats, row => row.Title == "Силовая тренировка" && row.Visits == 2);
        Assert.Contains(stats, row => row.Title == "Растяжка" && row.Visits == 2);
    }

    private static WorkoutInput SampleWorkout()
    {
        return new WorkoutInput(
            "Пилатес",
            "Сила и контроль.",
            "Зал 1",
            50,
            "yoga",
            "Средний",
            "Для любого уровня",
            "Коврик");
    }

    private static async Task<HttpClient> Login(ApiFactory factory, string email)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, DemoData.Password));
        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        return client;
    }
}
