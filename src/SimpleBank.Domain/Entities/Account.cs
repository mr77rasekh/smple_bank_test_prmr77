namespace SimpleBank.Domain.Entities;

public class Account
{
    public long Id { get; set; }
    public long OwnerId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public long Balance { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }

    public User Owner { get; set; } = null!;
    public ICollection<Entry> Entries { get; set; } = new List<Entry>();
    public ICollection<Transfer> TransfersFrom { get; set; } = new List<Transfer>();
    public ICollection<Transfer> TransfersTo { get; set; } = new List<Transfer>();
}
