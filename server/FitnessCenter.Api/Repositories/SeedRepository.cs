using FitnessCenter.Api.Database;
using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Repositories.Interfaces;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class SeedRepository : ISeedRepository
{
    private readonly IMongoCollection<UserDocument> _users;
    private readonly IMongoCollection<TrainerDocument> _trainers;
    private readonly IMongoCollection<DirectionDocument> _directions;
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<SlotDocument> _slots;
    private readonly IMongoCollection<BookingDocument> _bookings;
    private readonly IMongoCollection<VisitDocument> _visits;

    public SeedRepository(IMongoDatabase database)
    {
        _users = database.GetCollection<UserDocument>("users");
        _trainers = database.GetCollection<TrainerDocument>("trainers");
        _directions = database.GetCollection<DirectionDocument>("directions");
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _slots = database.GetCollection<SlotDocument>("slots");
        _bookings = database.GetCollection<BookingDocument>("bookings");
        _visits = database.GetCollection<VisitDocument>("visits");
    }

    public async Task EnsureSeeded()
    {
        await _users.Indexes.CreateOneAsync(new CreateIndexModel<UserDocument>(
            Builders<UserDocument>.IndexKeys.Ascending(user => user.Email),
            new CreateIndexOptions { Unique = true }));

        if (await _workouts.CountDocumentsAsync(Builders<WorkoutDocument>.Filter.Empty) == 0)
        {
            await _trainers.InsertManyAsync(DemoData.Trainers());
            await _directions.InsertManyAsync(DemoData.Directions());
            await _workouts.InsertManyAsync(DemoData.Workouts());
            await _slots.InsertManyAsync(DemoData.Slots());
            await _bookings.InsertManyAsync(DemoData.Bookings());
            await _visits.InsertManyAsync(DemoData.Visits());
        }
        else
        {
            await SeedMissingCatalog();
            await EnrichLegacyWorkouts();
            await SyncDemoSlots();
            await SyncDemoBookingsAndVisits();
        }

        foreach (var user in DemoData.Users())
        {
            var existing = await _users.Find(item => item.Email == user.Email).FirstOrDefaultAsync();
            if (existing is null)
            {
                await _users.InsertOneAsync(user);
                continue;
            }

            if (existing.Role == user.Role && existing.TrainerId == user.TrainerId && existing.Name == user.Name)
            {
                continue;
            }

            existing.Role = user.Role;
            existing.TrainerId = user.TrainerId;
            existing.Name = user.Name;
            await _users.ReplaceOneAsync(item => item.Id == existing.Id, existing);
        }

        await SyncDemoDirections();
    }

    private async Task SeedMissingCatalog()
    {
        if (await _trainers.CountDocumentsAsync(Builders<TrainerDocument>.Filter.Empty) == 0)
        {
            await _trainers.InsertManyAsync(DemoData.Trainers());
        }

        if (await _directions.CountDocumentsAsync(Builders<DirectionDocument>.Filter.Empty) == 0)
        {
            await _directions.InsertManyAsync(DemoData.Directions());
        }
    }

    private async Task SyncDemoDirections()
    {
        foreach (var demo in DemoData.Directions())
        {
            var existing = await _directions.Find(item => item.Id == demo.Id).FirstOrDefaultAsync();
            if (existing is null)
            {
                await _directions.InsertOneAsync(demo);
                continue;
            }

            existing.Title = demo.Title;
            existing.Summary = demo.Summary;
            existing.DefaultAudience = demo.DefaultAudience;
            existing.DefaultGear = demo.DefaultGear;
            existing.ImageUrl = demo.ImageUrl;
            await _directions.ReplaceOneAsync(item => item.Id == existing.Id, existing);
        }
    }

    private async Task EnrichLegacyWorkouts()
    {
        foreach (var demo in DemoData.Workouts())
        {
            var existing = await _workouts.Find(item => item.Id == demo.Id).FirstOrDefaultAsync();
            if (existing is null)
            {
                continue;
            }

            if (!string.IsNullOrEmpty(existing.DirectionId)
                && !string.IsNullOrEmpty(existing.TrainerId)
                && !string.IsNullOrEmpty(existing.Level))
            {
                continue;
            }

            existing.DirectionId = demo.DirectionId;
            existing.TrainerId = demo.TrainerId;
            existing.Trainer = demo.Trainer;
            existing.Description = demo.Description;
            existing.Level = demo.Level;
            existing.Audience = demo.Audience;
            existing.Gear = demo.Gear;
            existing.ImageUrl = demo.ImageUrl;
            await _workouts.ReplaceOneAsync(item => item.Id == existing.Id, existing);
        }
    }

    private async Task SyncDemoSlots()
    {
        foreach (var demo in DemoData.Slots())
        {
            var existing = await _slots.Find(item => item.Id == demo.Id).FirstOrDefaultAsync();
            if (existing is null)
            {
                await _slots.InsertOneAsync(demo);
                continue;
            }

            if (existing.Date == demo.Date && existing.Time == demo.Time)
            {
                continue;
            }

            existing.Date = demo.Date;
            existing.Time = demo.Time;
            await _slots.ReplaceOneAsync(item => item.Id == existing.Id, existing);
        }
    }

    private async Task SyncDemoBookingsAndVisits()
    {
        foreach (var demo in DemoData.Bookings())
        {
            var exists = await _bookings.Find(item => item.Id == demo.Id).AnyAsync();
            if (exists)
            {
                continue;
            }

            await _bookings.InsertOneAsync(demo);
            await _slots.UpdateOneAsync(
                item => item.Id == demo.SlotId && item.FreeSeats > 0,
                Builders<SlotDocument>.Update.Inc(item => item.FreeSeats, -1));
        }

        foreach (var demo in DemoData.Visits())
        {
            var exists = await _visits.Find(item => item.Id == demo.Id).AnyAsync();
            if (!exists)
            {
                await _visits.InsertOneAsync(demo);
            }
        }
    }
}
