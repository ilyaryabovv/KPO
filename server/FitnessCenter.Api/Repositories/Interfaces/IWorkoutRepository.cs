using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Repositories.Interfaces;

public interface IWorkoutRepository
{
    Task<IReadOnlyList<WorkoutRow>> Workouts(string? trainerId = null);

    Task<StaffOutcome<WorkoutRow>> SaveWorkout(string? id, WorkoutInput input, string trainerId);

    Task<StaffError> DeleteWorkout(string id, string trainerId);
}
