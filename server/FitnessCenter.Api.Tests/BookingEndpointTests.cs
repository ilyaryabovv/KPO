using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FitnessCenter.Api.Auth;
using FitnessCenter.Api.Booking;
using FitnessCenter.Api.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessCenter.Api.Tests;

public sealed class BookingEndpointTests
{
    static BookingEndpointTests()
    {
        Environment.SetEnvironmentVariable("Mongo__Mode", "memory");
    }

    [Fact]
    public async Task Health_returns_ok()
    {
        await using var factory = new MemoryApiFactory();

        var response = await factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Booking_without_a_token_is_rejected()
    {
        await using var factory = new MemoryApiFactory();

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/bookings",
            new SlotRequest(DemoData.MorningYogaId));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Booking_decrements_free_seats()
    {
        await using var factory = new MemoryApiFactory();
        var client = await Login(factory, "anna@fitness.local");

        var response = await PostBooking(client, DemoData.MorningYogaId);
        response.EnsureSuccessStatusCode();

        var slot = await client.GetFromJsonAsync<TimeSlot>("/api/slots/" + DemoData.MorningYogaId);

        Assert.NotNull(slot);
        Assert.Equal(1, slot.FreeSeats);
    }

    [Fact]
    public async Task Second_booking_of_the_same_client_is_rejected()
    {
        await using var factory = new MemoryApiFactory();
        var client = await Login(factory, "anna@fitness.local");

        var first = await PostBooking(client, DemoData.MorningYogaId);
        var second = await PostBooking(client, DemoData.MorningYogaId);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);

        var slot = await client.GetFromJsonAsync<TimeSlot>("/api/slots/" + DemoData.MorningYogaId);
        Assert.NotNull(slot);
        Assert.Equal(1, slot.FreeSeats);
    }

    [Fact]
    public async Task Third_client_is_rejected_when_the_slot_is_full()
    {
        await using var factory = new MemoryApiFactory();
        var anna = await Login(factory, "anna@fitness.local");
        var peter = await Login(factory, "peter@fitness.local");
        var ira = await Login(factory, "ira@fitness.local");

        Assert.Equal(HttpStatusCode.OK, (await PostBooking(anna, DemoData.MorningYogaId)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await PostBooking(peter, DemoData.MorningYogaId)).StatusCode);

        var third = await PostBooking(ira, DemoData.MorningYogaId);

        Assert.Equal(HttpStatusCode.BadRequest, third.StatusCode);
    }

    [Fact]
    public async Task Unknown_slot_is_not_found()
    {
        await using var factory = new MemoryApiFactory();
        var client = await Login(factory, "anna@fitness.local");

        var response = await PostBooking(client, "missing-slot");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Schedule_lists_the_demo_slot_with_two_seats()
    {
        await using var factory = new MemoryApiFactory();

        var entries = await factory.CreateClient().GetFromJsonAsync<List<ScheduleEntry>>("/api/schedule");

        Assert.NotNull(entries);
        var demo = entries.Single(entry => entry.SlotId == DemoData.MorningYogaId);
        Assert.Equal("Утренняя йога", demo.Title);
        Assert.Equal(2, demo.FreeSeats);
    }

    [Fact]
    public async Task Cancel_returns_the_seat_and_allows_booking_again()
    {
        await using var factory = new MemoryApiFactory();
        var client = await Login(factory, "anna@fitness.local");

        Assert.Equal(HttpStatusCode.OK, (await PostBooking(client, DemoData.MorningYogaId)).StatusCode);

        var cancel = await client.PostAsync("/api/bookings/" + DemoData.MorningYogaId + "/cancel", null);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);

        var slot = await client.GetFromJsonAsync<TimeSlot>("/api/slots/" + DemoData.MorningYogaId);
        Assert.NotNull(slot);
        Assert.Equal(2, slot.FreeSeats);

        var again = await PostBooking(client, DemoData.MorningYogaId);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
    }

    [Fact]
    public async Task Cancel_of_another_clients_booking_is_not_found()
    {
        await using var factory = new MemoryApiFactory();
        var anna = await Login(factory, "anna@fitness.local");
        var peter = await Login(factory, "peter@fitness.local");
        await PostBooking(anna, DemoData.MorningYogaId);

        var cancel = await peter.PostAsync("/api/bookings/" + DemoData.MorningYogaId + "/cancel", null);

        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
        var slot = await anna.GetFromJsonAsync<TimeSlot>("/api/slots/" + DemoData.MorningYogaId);
        Assert.NotNull(slot);
        Assert.Equal(1, slot.FreeSeats);
    }

    [Fact]
    public async Task Login_rejects_a_wrong_password()
    {
        await using var factory = new MemoryApiFactory();

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest("anna@fitness.local", "wrong-password"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_rejects_a_duplicate_email()
    {
        await using var factory = new MemoryApiFactory();
        var client = factory.CreateClient();
        var request = new RegisterRequest("Новый клиент", "new@fitness.local", "secret1");

        var first = await client.PostAsJsonAsync("/api/auth/register", request);
        var second = await client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    private static async Task<HttpClient> Login(MemoryApiFactory factory, string email)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(email, DemoData.Password));
        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        return client;
    }

    private static Task<HttpResponseMessage> PostBooking(HttpClient client, string slotId)
    {
        return client.PostAsJsonAsync("/api/bookings", new SlotRequest(slotId));
    }

    private sealed class MemoryApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var stores = services.Where(service => service.ServiceType == typeof(IFitnessStore)).ToList();
                foreach (var store in stores)
                {
                    services.Remove(store);
                }

                services.AddSingleton<IFitnessStore, MemoryFitnessStore>();
            });
        }
    }
}
