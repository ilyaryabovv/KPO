using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Models;

namespace FitnessCenter.Api.Repositories.Interfaces;

public interface IUserRepository
{
    Task<AuthDecision> Login(string email, string password);

    Task<AuthDecision> Register(string name, string email, string password);

    Task<AuthDecision> UpdateName(string userId, string name);

    Task<IReadOnlyList<ClientRow>> Clients();
}
