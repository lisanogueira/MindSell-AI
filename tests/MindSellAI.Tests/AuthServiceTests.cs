using MindSellAI.Application.DTOs.Auth;
using MindSellAI.Application.Interfaces.Repositories;
using MindSellAI.Application.Interfaces.Security;
using MindSellAI.Application.Services;
using MindSellAI.Domain.Entities;
using Xunit;

namespace MindSellAI.Tests;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_creates_admin_user_with_hashed_password()
    {
        var users = new FakeUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new AuthService(users, new FakePasswordHasher(), new FakeJwtTokenService(), unitOfWork);

        var response = await service.RegisterAsync(
            new RegisterRequest("Admin", "ADMIN@EXAMPLE.COM", "Password1"),
            CancellationToken.None);

        Assert.Equal("admin@example.com", response.Email);
        Assert.Equal("Admin", response.Role);
        Assert.Equal("fake-token", response.Token);
        Assert.Equal("hashed:Password1", users.Users.Single().PasswordHash);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public List<User> Users { get; } = new();

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(Users.FirstOrDefault(x => x.Id == id));
        }

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return Task.FromResult(Users.FirstOrDefault(x => x.Email == email));
        }

        public Task AddAsync(User user, CancellationToken cancellationToken)
        {
            Users.Add(user);
            return Task.CompletedTask;
        }
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => $"hashed:{password}";
        public bool Verify(string password, string passwordHash) => passwordHash == $"hashed:{password}";
    }

    private sealed class FakeJwtTokenService : IJwtTokenService
    {
        public (string Token, DateTimeOffset ExpiresAt) Generate(User user)
        {
            return ("fake-token", DateTimeOffset.UtcNow.AddHours(1));
        }
    }
}
