using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleBank.Api.Models;
using SimpleBank.Api.Services;
using SimpleBank.Infrastructure.Persistence;

namespace SimpleBank.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AccountsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AccountsController(AppDbContext db) => _db = db;

    [HttpGet("me")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var (account, error) = await this.GetCurrentAccountAsync(_db, ct, tracking: false);
        if (error != null) return error;

        return Ok(new AccountResponse(account!.Id, account.OwnerId, account.CardNumber, account.Balance, account.Currency, account.CreatedAt));
    }

    [HttpPatch("card-number")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeCardNumber(CancellationToken ct)
    {
        var (account, error) = await this.GetCurrentAccountAsync(_db, ct);
        if (error != null) return error;

        account!.CardNumber = Guid.NewGuid().ToString("N")[..12];
        await _db.SaveChangesAsync(ct);

        return Ok(new AccountResponse(account.Id, account.OwnerId, account.CardNumber, account.Balance, account.Currency, account.CreatedAt));
    }

    [HttpGet("entries")]
    [ProducesResponseType(typeof(AccountEntriesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEntries(
        [FromQuery] DateTimeOffset? fromDate,
        [FromQuery] DateTimeOffset? toDate,
        CancellationToken ct)
    {
        var (account, error) = await this.GetCurrentAccountAsync(_db, ct, tracking: false);
        if (error != null) return error;

        var query = _db.Entries.AsNoTracking().Where(e => e.AccountId == account!.Id);
        if (fromDate.HasValue) query = query.Where(e => e.CreatedAt >= fromDate.Value);
        if (toDate.HasValue) query = query.Where(e => e.CreatedAt <= toDate.Value);

        var entries = await query.OrderByDescending(e => e.CreatedAt)
            .Select(e => new EntryDto(e.Id, e.AccountId, e.Amount, e.CreatedAt))
            .ToListAsync(ct);

        return Ok(new AccountEntriesResponse(
            account!.Id, account.CardNumber, account.Balance, account.Currency, entries));
    }
}
