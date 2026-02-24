using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleBank.Domain.Entities;
using SimpleBank.Infrastructure.Persistence;

namespace SimpleBank.Api.Services;

public static class CurrentAccountExtensions
{
    public const string NoAccountMessage = "No account found for this user.";

    public static async Task<(Account? account, IActionResult? error)> GetCurrentAccountAsync(
        this ControllerBase controller,
        AppDbContext db,
        CancellationToken ct,
        bool tracking = true)
    {
        var userId = controller.User.GetUserId();
        if (userId == null) return (null, controller.Forbid());

        IQueryable<Account> query = db.Accounts
            .Where(a => a.OwnerId == userId.Value)
            .OrderBy(a => a.Id);
        if (!tracking) query = query.AsNoTracking();

        var account = await query.FirstOrDefaultAsync(ct);
        if (account == null) return (null, controller.NotFound(NoAccountMessage));
        return (account, null);
    }
}
