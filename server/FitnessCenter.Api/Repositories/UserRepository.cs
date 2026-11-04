using FitnessCenter.Api.Database;
using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Infrastructure;
using FitnessCenter.Api.Models;
using FitnessCenter.Api.Repositories.Interfaces;
using MongoDB.Driver;

namespace FitnessCenter.Api.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly IMongoCollection<UserDocument> _users;

    public UserRepository(IMongoDatabase database)
    {
        _users = database.GetCollection<UserDocument>("users");
    }

    public async Task<AuthDecision> Login(string email, string password)
    {
        var key = StoreHelpers.Normalize(email);
        var user = await _users.Find(item => item.Email == key).FirstOrDefaultAsync();
        if (user is null || !PasswordHash.Verify(password ?? "", user.PasswordHash))
        {
            return new AuthDecision(false, AuthError.Invalid, null);
        }

        return new AuthDecision(true, AuthError.None, StoreHelpers.Profile(user));
    }

    public async Task<AuthDecision> Register(string name, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new AuthDecision(false, AuthError.EmptyName, null);
        }

        if (!StoreHelpers.IsEmail(email))
        {
            return new AuthDecision(false, AuthError.Invalid, null);
        }

        if (string.IsNullOrEmpty(password) || password.Length < 6)
        {
            return new AuthDecision(false, AuthError.WeakPassword, null);
        }

        var key = StoreHelpers.Normalize(email);
        var user = new UserDocument
        {
            Id = "user-" + Guid.NewGuid().ToString("N"),
            Name = name.Trim(),
            Email = key,
            PasswordHash = PasswordHash.Hash(password),
            Role = DemoData.ClientRole,
        };

        try
        {
            await _users.InsertOneAsync(user);
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return new AuthDecision(false, AuthError.DuplicateEmail, null);
        }

        return new AuthDecision(true, AuthError.None, StoreHelpers.Profile(user));
    }

    public async Task<AuthDecision> UpdateName(string userId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new AuthDecision(false, AuthError.EmptyName, null);
        }

        var user = await _users.Find(item => item.Id == userId).FirstOrDefaultAsync();
        if (user is null)
        {
            return new AuthDecision(false, AuthError.Invalid, null);
        }

        user.Name = name.Trim();
        await _users.ReplaceOneAsync(item => item.Id == userId, user);
        return new AuthDecision(true, AuthError.None, StoreHelpers.Profile(user));
    }

    public async Task<IReadOnlyList<ClientRow>> Clients()
    {
        var users = await _users.Find(item => item.Role == DemoData.ClientRole).ToListAsync();
        return users
            .OrderBy(user => user.Name)
            .Select(user => new ClientRow(user.Id, user.Name, user.Email))
            .ToList();
    }
}
