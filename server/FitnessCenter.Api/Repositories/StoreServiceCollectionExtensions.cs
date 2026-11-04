using FitnessCenter.Api.Repositories.Interfaces;

namespace FitnessCenter.Api.Repositories;

public static class StoreServiceCollectionExtensions
{
    public static IServiceCollection AddFitnessRepositories(this IServiceCollection services)
    {
        services.AddSingleton<ISeedRepository, SeedRepository>();
        services.AddSingleton<IUserRepository, UserRepository>();
        services.AddSingleton<IDirectionRepository, DirectionRepository>();
        services.AddSingleton<ITrainerRepository, TrainerRepository>();
        services.AddSingleton<IScheduleRepository, ScheduleRepository>();
        services.AddSingleton<IBookingRepository, BookingRepository>();
        services.AddSingleton<IWorkoutRepository, WorkoutRepository>();
        services.AddSingleton<ISlotRepository, SlotRepository>();
        services.AddSingleton<IVisitRepository, VisitRepository>();
        services.AddSingleton<IStatisticsRepository, StatisticsRepository>();
        return services;
    }
}
