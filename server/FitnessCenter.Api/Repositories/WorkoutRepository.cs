using FitnessCenter.Api.Database;
using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Models;
using FitnessCenter.Api.Repositories.Interfaces;
using FitnessCenter.Api.Services;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class WorkoutRepository : IWorkoutRepository
{
    private readonly IMongoCollection<TrainerDocument> _trainers;
    private readonly IMongoCollection<DirectionDocument> _directions;
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<SlotDocument> _slots;

    public WorkoutRepository(IMongoDatabase database)
    {
        _trainers = database.GetCollection<TrainerDocument>("trainers");
        _directions = database.GetCollection<DirectionDocument>("directions");
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _slots = database.GetCollection<SlotDocument>("slots");
    }

    public async Task<IReadOnlyList<WorkoutRow>> Workouts(string? trainerId = null)
    {
        var filter = string.IsNullOrEmpty(trainerId)
            ? Builders<WorkoutDocument>.Filter.Empty
            : Builders<WorkoutDocument>.Filter.Eq(item => item.TrainerId, trainerId);
        var workouts = await _workouts.Find(filter).ToListAsync();
        return workouts
            .OrderBy(item => item.Title)
            .Select(ScheduleMap.ToWorkout)
            .ToList();
    }

    public async Task<StaffOutcome<WorkoutRow>> SaveWorkout(string? id, WorkoutInput input, string trainerId)
    {
        var trainer = await _trainers.Find(item => item.Id == trainerId).FirstOrDefaultAsync();
        if (trainer is null)
        {
            return new StaffOutcome<WorkoutRow>(StaffError.Forbidden, null);
        }

        var error = StaffRules.Workout(input);
        if (error != StaffError.None)
        {
            return new StaffOutcome<WorkoutRow>(error, null);
        }

        var direction = await _directions.Find(item => item.Id == input.DirectionId.Trim()).FirstOrDefaultAsync();
        if (direction is null)
        {
            return new StaffOutcome<WorkoutRow>(StaffError.Invalid, null);
        }

        WorkoutDocument workout;
        if (string.IsNullOrEmpty(id))
        {
            workout = new WorkoutDocument { Id = "workout-" + Guid.NewGuid().ToString("N") };
        }
        else
        {
            workout = await _workouts.Find(item => item.Id == id).FirstOrDefaultAsync();
            if (workout is null)
            {
                return new StaffOutcome<WorkoutRow>(StaffError.NotFound, null);
            }

            if (workout.TrainerId != trainerId)
            {
                return new StaffOutcome<WorkoutRow>(StaffError.Forbidden, null);
            }
        }

        CopyWorkout(workout, input, trainer, direction);
        if (string.IsNullOrEmpty(id))
        {
            await _workouts.InsertOneAsync(workout);
        }
        else
        {
            await _workouts.ReplaceOneAsync(item => item.Id == workout.Id, workout);
        }

        return new StaffOutcome<WorkoutRow>(StaffError.None, ScheduleMap.ToWorkout(workout));
    }

    public async Task<StaffError> DeleteWorkout(string id, string trainerId)
    {
        var workout = await _workouts.Find(item => item.Id == id).FirstOrDefaultAsync();
        if (workout is null)
        {
            return StaffError.NotFound;
        }

        if (workout.TrainerId != trainerId)
        {
            return StaffError.Forbidden;
        }

        if (await _slots.Find(item => item.WorkoutId == id).AnyAsync())
        {
            return StaffError.InUse;
        }

        await _workouts.DeleteOneAsync(item => item.Id == id);
        return StaffError.None;
    }

    private static void CopyWorkout(
        WorkoutDocument workout,
        WorkoutInput input,
        TrainerDocument trainer,
        DirectionDocument direction)
    {
        workout.Title = input.Title.Trim();
        workout.Description = (input.Description ?? "").Trim();
        workout.TrainerId = trainer.Id;
        workout.Trainer = trainer.Name;
        workout.Hall = input.Hall.Trim();
        workout.DurationMinutes = input.DurationMinutes;
        workout.DirectionId = direction.Id;
        workout.Level = string.IsNullOrWhiteSpace(input.Level) ? workout.Level : input.Level.Trim();
        if (string.IsNullOrWhiteSpace(workout.Level))
        {
            workout.Level = "Лёгкий";
        }

        workout.Audience = string.IsNullOrWhiteSpace(input.Audience)
            ? direction.DefaultAudience
            : input.Audience.Trim();
        workout.Gear = string.IsNullOrWhiteSpace(input.Gear) ? direction.DefaultGear : input.Gear.Trim();
        workout.ImageUrl = string.IsNullOrWhiteSpace(input.ImageUrl)
            ? direction.ImageUrl
            : input.ImageUrl.Trim();
    }
}
