using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using FitnessCenter.Api.Auth;
using FitnessCenter.Api.Booking;
using FitnessCenter.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var mongoMode = builder.Configuration["Mongo:Mode"];
if (string.Equals(mongoMode, "memory", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddSingleton<IFitnessStore, MemoryFitnessStore>();
}
else
{
    builder.Services.AddSingleton<IMongoDatabase>(_ =>
    {
        var client = new MongoClient(builder.Configuration["Mongo:ConnectionString"]);
        return client.GetDatabase(builder.Configuration["Mongo:Database"] ?? "fitness");
    });
    builder.Services.AddSingleton<IFitnessStore, MongoFitnessStore>();
}

builder.Services.AddHostedService<FitnessSeedService>();
builder.Services.AddSingleton<JwtTokenService>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not set.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/auth/login", async (LoginRequest request, IFitnessStore store, JwtTokenService tokens) =>
{
    var decision = await store.Login(request.Email, request.Password);
    return decision.Accepted && decision.User is not null
        ? Results.Ok(tokens.Create(decision.User))
        : Results.Json(new { error = decision.Error.ToString() }, statusCode: StatusCodes.Status401Unauthorized);
});

app.MapPost("/api/auth/register", async (RegisterRequest request, IFitnessStore store, JwtTokenService tokens) =>
{
    var decision = await store.Register(request.Name, request.Email, request.Password);
    if (decision.Accepted && decision.User is not null)
    {
        return Results.Ok(tokens.Create(decision.User));
    }

    var status = decision.Error == AuthError.DuplicateEmail
        ? StatusCodes.Status409Conflict
        : StatusCodes.Status400BadRequest;
    return Results.Json(new { error = decision.Error.ToString() }, statusCode: status);
});

app.MapGet("/api/schedule", async (IFitnessStore store) => Results.Ok(await store.Schedule()));

app.MapGet("/api/schedule/{id}", async (string id, IFitnessStore store) =>
{
    var entry = await store.FindEntry(id);
    return entry is null ? Results.NotFound() : Results.Ok(entry);
});

app.MapGet("/api/slots/{id}", async (string id, IFitnessStore store) =>
{
    var slot = await store.FindSlot(id);
    return slot is null ? Results.NotFound() : Results.Ok(slot);
});

var bookings = app.MapGroup("/api/bookings").RequireAuthorization(policy => policy.RequireRole(DemoData.ClientRole));

bookings.MapGet("/", async (ClaimsPrincipal user, IFitnessStore store) =>
{
    var clientId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    return string.IsNullOrEmpty(clientId)
        ? Results.Unauthorized()
        : Results.Ok(await store.OwnBookings(clientId));
});

bookings.MapPost("/", async (SlotRequest request, ClaimsPrincipal user, IFitnessStore store) =>
{
    var clientId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrEmpty(clientId))
    {
        return Results.Unauthorized();
    }

    var decision = await store.Book(request.SlotId, clientId);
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
});

bookings.MapPost("/{slotId}/cancel", async (string slotId, ClaimsPrincipal user, IFitnessStore store) =>
{
    var clientId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrEmpty(clientId))
    {
        return Results.Unauthorized();
    }

    var decision = await store.Cancel(slotId, clientId);
    if (decision.Accepted)
    {
        return Results.Ok(decision);
    }

    return decision.Error switch
    {
        CancelError.UnknownSlot or CancelError.NotBooked => Results.NotFound(decision),
        _ => Results.BadRequest(decision),
    };
});

app.Run();

public sealed class FitnessSeedService(IFitnessStore store) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        return store.EnsureSeeded();
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

public partial class Program
{
}
