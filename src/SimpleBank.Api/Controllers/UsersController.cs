using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleBank.Api.Models;
using SimpleBank.Domain.Entities;
using SimpleBank.Infrastructure.Persistence;

namespace SimpleBank.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CreateUserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
            return BadRequest("Username required.");

        var exists = await _db.Users.AsNoTracking().AnyAsync(u => u.Username == request.Username, ct);
        if (exists)
            return BadRequest("Username already exists.");

        var user = new User
        {
            Username = request.Username,
            Password = request.Password ?? "",
            CreatedAt = DateTimeOffset.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        var cardNumber = Guid.NewGuid().ToString("N")[..12];
        var account = new Account
        {
            OwnerId = user.Id,
            CardNumber = cardNumber,
            Balance = 0,
            Currency = "IRR",
            CreatedAt = DateTimeOffset.UtcNow
        };
        _db.Accounts.Add(account);
        await _db.SaveChangesAsync(ct);

        var response = new CreateUserResponse(user.Id, user.Username, user.CreatedAt, account.Id, account.CardNumber);
        return CreatedAtAction("GetMe", "Accounts", null, response);
    }
}
