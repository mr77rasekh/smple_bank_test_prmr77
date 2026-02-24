using Microsoft.EntityFrameworkCore;
using SimpleBank.Domain.Entities;
using SimpleBank.Domain.Enums;
using SimpleBank.Infrastructure.Persistence;

namespace SimpleBank.Api.Services;

public class TransferCompletionHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TransferCompletionHostedService> _logger;
    private readonly IConfiguration _config;

    public TransferCompletionHostedService(IServiceScopeFactory scopeFactory, ILogger<TransferCompletionHostedService> logger, IConfiguration config) =>
        (_scopeFactory, _logger, _config) = (scopeFactory, logger, config);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var minutes = _config.GetValue("TransferCompletion:IntervalMinutes", 360);
        var interval = TimeSpan.FromMinutes(minutes);
        _logger.LogInformation("Transfer completion job started. Will run every {Minutes} minute(s) ({Hours} hour(s)).", minutes, minutes / 60.0);

        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            await ProcessPendingTransfersAsync(stoppingToken);
            await Task.Delay(interval, stoppingToken);
        }
    }

    private async Task ProcessPendingTransfersAsync(CancellationToken ct)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var pending = await db.Transfers
                .Where(t => t.Status == TransferStatus.Pending)
                .ToListAsync(ct);

            if (pending.Count == 0)
            {
                _logger.LogInformation("Transfer job ran: no pending transfers.");
                return;
            }

            _logger.LogInformation("Transfer job: processing {Count} pending transfer(s).", pending.Count);

            foreach (var t in pending)
            {
                var toAccount = await db.Accounts.FindAsync(new object[] { t.ToAccountId }, ct);
                if (toAccount == null)
                {
                    _logger.LogWarning("Transfer {TransferId}: ToAccount {AccountId} not found, skipping.", t.Id, t.ToAccountId);
                    continue;
                }
                toAccount.Balance += t.Amount;
                db.Entries.Add(new Entry
                {
                    AccountId = t.ToAccountId,
                    Amount = t.Amount,
                    CreatedAt = DateTimeOffset.UtcNow
                });
                t.Status = TransferStatus.Completed;
            }
            await db.SaveChangesAsync(ct);
            _logger.LogInformation("Transfer job: completed {Count} transfer(s).", pending.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transfer job: error processing pending transfers.");
        }
    }
}
