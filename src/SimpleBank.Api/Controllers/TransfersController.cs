using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleBank.Api.Models;
using SimpleBank.Api.Services;
using SimpleBank.Domain.Entities;
using SimpleBank.Domain.Enums;
using SimpleBank.Infrastructure.Persistence;

namespace SimpleBank.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransfersController : ControllerBase
{
    private readonly AppDbContext _db;

    public TransfersController(AppDbContext db) => _db = db;

    [HttpPost]
    [ProducesResponseType(typeof(TransferResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateTransferRequest request, CancellationToken ct)
    {
        var (fromAccount, error) = await this.GetCurrentAccountAsync(_db, ct);
        if (error != null) return error;

        var toAccount = await _db.Accounts.FirstOrDefaultAsync(a => a.CardNumber == request.ToCardNumber, ct);
        if (toAccount == null) return NotFound("Destination card number not found.");

        if (fromAccount!.Id == toAccount.Id)
            return BadRequest("Cannot transfer to same account.");

        if (request.Amount <= 0)
            return BadRequest("Amount must be positive.");

        if (fromAccount.Balance < request.Amount)
            return BadRequest("Insufficient balance.");

        fromAccount.Balance -= request.Amount;
        _db.Entries.Add(new Entry
        {
            AccountId = fromAccount.Id,
            Amount = -request.Amount,
            CreatedAt = DateTimeOffset.UtcNow
        });
        var transfer = new Transfer
        {
            FromAccountId = fromAccount.Id,
            ToAccountId = toAccount.Id,
            Amount = request.Amount,
            Status = TransferStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow
        };
        _db.Transfers.Add(transfer);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = transfer.Id }, ToResponse(transfer));
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(TransferResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var userId = User.GetUserId();
        if (userId == null) return Forbid();

        var transfer = await _db.Transfers
            .AsNoTracking()
            .Include(t => t.FromAccount)
            .Include(t => t.ToAccount)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
        if (transfer == null) return NotFound();
        if (transfer.FromAccount.OwnerId != userId.Value && transfer.ToAccount.OwnerId != userId.Value)
            return Forbid();

        return Ok(ToResponse(transfer));
    }

    static TransferResponse ToResponse(Transfer t) => new(
        t.Id, t.FromAccountId, t.ToAccountId, t.Amount,
        (int)t.Status, t.Status.ToString(), t.CreatedAt);
}
