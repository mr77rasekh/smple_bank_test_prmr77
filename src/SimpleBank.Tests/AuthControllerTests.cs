using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SimpleBank.Api.Controllers;
using SimpleBank.Api.Models;
using SimpleBank.Api.Services;
using SimpleBank.Domain.Entities;
using SimpleBank.Infrastructure.Persistence;
using Xunit;

namespace SimpleBank.Tests;

public class AuthControllerTests
{
    [Fact]
    public async Task Login_WhenUserNotFound_ReturnsUnauthorized()
    {
        await using var db = TestFixture.CreateInMemoryDb(nameof(Login_WhenUserNotFound_ReturnsUnauthorized));
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = "SimpleBankTestSecretKeyAtLeast32CharactersLong!" })
            .Build();
        var controller = new AuthController(db, new JwtService(config));

        var result = await controller.Login(new LoginRequest("nobody", "wrong"), CancellationToken.None);

        var unauthorized = Assert.IsType<UnauthorizedResult>(result);
        Assert.Equal(401, unauthorized.StatusCode);
    }

    [Fact]
    public async Task Login_WhenUserExists_ReturnsOkWithToken()
    {
        await using var db = TestFixture.CreateInMemoryDb(nameof(Login_WhenUserExists_ReturnsOkWithToken));
        db.Users.Add(new User { Id = 1, Username = "alice", Password = "secret", CreatedAt = DateTimeOffset.UtcNow });
        await db.SaveChangesAsync();

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = "SimpleBankTestSecretKeyAtLeast32CharactersLong!" })
            .Build();
        var controller = new AuthController(db, new JwtService(config));

        var result = await controller.Login(new LoginRequest("alice", "secret"), CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<LoginResponse>(ok.Value);
        Assert.False(string.IsNullOrWhiteSpace(response.Token));
    }
}
