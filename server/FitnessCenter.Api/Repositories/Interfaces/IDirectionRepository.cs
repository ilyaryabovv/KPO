using FitnessCenter.Api.Dto.Catalog;

namespace FitnessCenter.Api.Repositories.Interfaces;

public interface IDirectionRepository
{
    Task<IReadOnlyList<DirectionCard>> Directions();

    Task<DirectionPage?> FindDirection(string id);
}
