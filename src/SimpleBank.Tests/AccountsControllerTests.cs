using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleBank.Api.Controllers;
using SimpleBank.Api.Models;
using SimpleBank.Api.Services;
using SimpleBank.Domain.Entities;
using SimpleBank.Infrastructure.Persistence;
using Xunit;

namespace SimpleBank.Tests;

public class AccountsControllerTests
{
    private static (AccountsController controller, AppDbContext db) CreateControllerWithAccount(long userId, long balance = 0)
    {
        var db = TestFixture.CreateInMemoryDb(Guid.NewGuid().ToString());
        db.Users.Add(new User { Id = userId, Username = "u", Password = "p", CreatedAt = DateTimeOffset.UtcNow });
        db.Accounts.Add(new Account { OwnerId = userId, CardNumber = "123456789012", Balance = balance, Currency = "IRR", CreatedAt = DateTimeOffset.UtcNow });
        db.SaveChanges();
        var controller = new AccountsController(db)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        controller.ControllerContext.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "Test"));
        return (controller, db);
    }

    [Fact]
    public async Task GetMe_WhenAccountExists_ReturnsAccountResponse()
    {
        var (controller, db) = CreateControllerWithAccount(1);
        await using (db)
        {
            var result = await controller.GetMe(CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AccountResponse>(ok.Value);
            Assert.Equal(1, response.OwnerId);
            Assert.Equal("123456789012", response.CardNumber);
            Assert.Equal(0, response.Balance);
        }
    }

    [Fact]
    public async Task GetEntries_WhenAccountExists_ReturnsEntriesResponse()
    {
        var (controller, db) = CreateControllerWithAccount(1);
        await using (db)
        {
            var result = await controller.GetEntries(null, null, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AccountEntriesResponse>(ok.Value);
            Assert.Equal(0, response.Balance);
            Assert.NotNull(response.Entries);
            Assert.Empty(response.Entries);
        }
    }

    [Fact]
    public async Task ChangeCardNumber_WhenAccountExists_ReturnsNewCardNumber()
    {
        var (controller, db) = CreateControllerWithAccount(1);
        await using (db)
        {
            var result = await controller.ChangeCardNumber(CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AccountResponse>(ok.Value);
            Assert.Equal(12, response.CardNumber.Length);
            Assert.True(response.CardNumber.All(char.IsLetterOrDigit));
            Assert.NotEqual("123456789012", response.CardNumber);
        }
    }
}
