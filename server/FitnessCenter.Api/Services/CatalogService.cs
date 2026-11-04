using FitnessCenter.Api.Repositories.Interfaces;
using FitnessCenter.Api.Dto.Catalog;

namespace FitnessCenter.Api.Services;

public sealed class CatalogService(IDirectionRepository directions, ITrainerRepository trainers)
{
    public Task<IReadOnlyList<DirectionCard>> Directions() => directions.Directions();

    public async Task<IResult> Direction(string id)
    {
        var page = await directions.FindDirection(id);
        return page is null ? Results.NotFound() : Results.Ok(page);
    }

    public Task<IReadOnlyList<TrainerCard>> Trainers() => trainers.Trainers();

    public async Task<IResult> Trainer(string id)
    {
        var page = await trainers.FindTrainer(id);
        return page is null ? Results.NotFound() : Results.Ok(page);
    }
}
