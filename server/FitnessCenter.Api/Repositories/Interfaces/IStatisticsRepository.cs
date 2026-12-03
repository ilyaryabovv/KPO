using FitnessCenter.Api.Dto.Staff;

namespace FitnessCenter.Api.Repositories.Interfaces;

public interface IStatisticsRepository
{
    Task<IReadOnlyList<StatRow>> Statistics();
}
