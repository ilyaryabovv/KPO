using FitnessCenter.Api.Dto.Catalog;

namespace FitnessCenter.Api.Repositories.Interfaces;

public interface ITrainerRepository
{
    Task<IReadOnlyList<TrainerCard>> Trainers();

    Task<TrainerPage?> FindTrainer(string id);
}
