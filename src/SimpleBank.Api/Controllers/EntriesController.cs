using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleBank.Api.Models;
using SimpleBank.Api.Services;
using SimpleBank.Domain.Entities;
using SimpleBank.Infrastructure.Persistence;

namespace SimpleBank.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EntriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public EntriesController(AppDbContext db) => _db = db;

    [HttpPost]
    [ProducesResponseType(typeof(EntryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateEntryRequest request, CancellationToken ct)
    {
        var (account, error) = await this.GetCurrentAccountAsync(_db, ct);
        if (error != null) return error;

        if (request.Amount == 0)
            return BadRequest("Amount must not be zero.");

        var newBalance = account!.Balance + request.Amount;
        if (newBalance < 0)
            return BadRequest("Insufficient balance for withdrawal.");

        account.Balance = newBalance;
        var entry = new Entry
        {
            AccountId = account.Id,
            Amount = request.Amount,
            CreatedAt = DateTimeOffset.UtcNow
        };
        _db.Entries.Add(entry);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(Create), new { id = entry.Id }, new EntryResponse(entry.Id, entry.AccountId, entry.Amount, account.Balance, entry.CreatedAt));
    }
}
