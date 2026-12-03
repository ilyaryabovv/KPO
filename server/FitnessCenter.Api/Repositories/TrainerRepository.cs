using FitnessCenter.Api.Database;
using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Catalog;
using FitnessCenter.Api.Repositories.Interfaces;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class TrainerRepository : ITrainerRepository
{
    private readonly IMongoCollection<TrainerDocument> _trainers;
    private readonly IMongoCollection<WorkoutDocument> _workouts;
    private readonly IMongoCollection<SlotDocument> _slots;

    public TrainerRepository(IMongoDatabase database)
    {
        _trainers = database.GetCollection<TrainerDocument>("trainers");
        _workouts = database.GetCollection<WorkoutDocument>("workouts");
        _slots = database.GetCollection<SlotDocument>("slots");
    }

    public async Task<IReadOnlyList<TrainerCard>> Trainers()
    {
        var trainers = await _trainers.Find(Builders<TrainerDocument>.Filter.Empty).ToListAsync();
        var workouts = await WorkoutsById();
        var slots = await _slots.Find(Builders<SlotDocument>.Filter.Empty).ToListAsync();
        return trainers
            .OrderBy(item => item.Name)
            .Select(item => new TrainerCard(
                item.Id,
                item.Name,
                item.RoleTitle,
                item.Bio,
                item.ImageUrl,
                slots.Count(slot => workouts[slot.WorkoutId].TrainerId == item.Id)))
            .ToList();
    }

    public async Task<TrainerPage?> FindTrainer(string id)
    {
        var trainer = await _trainers.Find(item => item.Id == id).FirstOrDefaultAsync();
        if (trainer is null)
        {
            return null;
        }

        var workouts = await WorkoutsById();
        var slots = await _slots.Find(Builders<SlotDocument>.Filter.Empty).ToListAsync();
        var upcoming = slots
            .Where(slot => workouts[slot.WorkoutId].TrainerId == id)
            .Select(slot => ScheduleMap.ToLite(slot, workouts[slot.WorkoutId]))
            .ToList();
        return new TrainerPage(
            trainer.Id,
            trainer.Name,
            trainer.RoleTitle,
            trainer.Bio,
            trainer.ImageUrl,
            upcoming);
    }

    private async Task<Dictionary<string, WorkoutDocument>> WorkoutsById()
    {
        var workouts = await _workouts.Find(Builders<WorkoutDocument>.Filter.Empty).ToListAsync();
        return workouts.ToDictionary(workout => workout.Id);
    }
}
