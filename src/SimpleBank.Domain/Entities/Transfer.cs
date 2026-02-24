using SimpleBank.Domain.Enums;

namespace SimpleBank.Domain.Entities;

public class Transfer
{
    public long Id { get; set; }
    public long FromAccountId { get; set; }
    public long ToAccountId { get; set; }
    public long Amount { get; set; }
    public TransferStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Account FromAccount { get; set; } = null!;
    public Account ToAccount { get; set; } = null!;
}
