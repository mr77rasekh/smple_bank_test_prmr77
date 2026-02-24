using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleBank.Api.Services;
using SimpleBank.Domain.Entities;
using SimpleBank.Infrastructure.Persistence;
using Xunit;

namespace SimpleBank.Tests;

public class CurrentAccountExtensionsTests
{
    [Fact]
    public async Task GetCurrentAccountAsync_WhenUserHasNoUserId_ReturnsForbid()
    {
        await using var db = TestFixture.CreateInMemoryDb(nameof(GetCurrentAccountAsync_WhenUserHasNoUserId_ReturnsForbid));
        var controller = CreateController(new ClaimsPrincipal(new ClaimsIdentity()));

        var (account, error) = await controller.GetCurrentAccountAsync(db, CancellationToken.None);

        Assert.Null(account);
        Assert.NotNull(error);
        Assert.IsType<ForbidResult>(error);
    }

    [Fact]
    public async Task GetCurrentAccountAsync_WhenUserHasNoAccount_ReturnsNotFound()
    {
        await using var db = TestFixture.CreateInMemoryDb(nameof(GetCurrentAccountAsync_WhenUserHasNoAccount_ReturnsNotFound));
        var userId = 999L;
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
        var controller = CreateController(new ClaimsPrincipal(new ClaimsIdentity(claims, "Test")));

        var (account, error) = await controller.GetCurrentAccountAsync(db, CancellationToken.None);

        Assert.Null(account);
        Assert.NotNull(error);
        Assert.IsType<NotFoundObjectResult>(error);
    }

    [Fact]
    public async Task GetCurrentAccountAsync_WhenUserHasAccount_ReturnsAccount()
    {
        await using var db = TestFixture.CreateInMemoryDb(nameof(GetCurrentAccountAsync_WhenUserHasAccount_ReturnsAccount));
        var user = new User { Id = 1, Username = "u", Password = "p", CreatedAt = DateTimeOffset.UtcNow };
        db.Users.Add(user);
        db.Accounts.Add(new Account { OwnerId = user.Id, CardNumber = "123", Balance = 0, Currency = "IRR", CreatedAt = DateTimeOffset.UtcNow });
        await db.SaveChangesAsync();

        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, "1") };
        var controller = CreateController(new ClaimsPrincipal(new ClaimsIdentity(claims, "Test")));

        var (account, error) = await controller.GetCurrentAccountAsync(db, CancellationToken.None);

        Assert.Null(error);
        Assert.NotNull(account);
        Assert.Equal(1, account.OwnerId);
        Assert.Equal("123", account.CardNumber);
    }

    private static TestController CreateController(ClaimsPrincipal user)
    {
        var controller = new TestController();
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        controller.ControllerContext.HttpContext.User = user;
        return controller;
    }

    private sealed class TestController : ControllerBase { }
}
