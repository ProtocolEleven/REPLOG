using RepLog.Application.Auth;
using RepLog.Domain.Entities;

namespace RepLog.Tests;

public class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = new();

    public Task AddAsync(User user, CancellationToken ct = default)
    {
        Users.Add(user);

        return Task.CompletedTask;
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) => Task.FromResult(Users.Any(u => u.Email == email));

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) => await Task.FromResult(Users.FirstOrDefault(u => u.Email == email));

}

public class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password) => "hashed:" + password;


    public bool Verify(string password, string passwordHash) => passwordHash == Hash(password);
}

public class FakeTokenService : ITokenService
{
    public string CreateAccessToken(User user) => "token-for:" + user.Email;
}
