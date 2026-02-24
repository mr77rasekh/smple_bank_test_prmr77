namespace SimpleBank.Api.Models;

public record CreateEntryRequest(long Amount);

public record EntryResponse(long Id, long AccountId, long Amount, long Balance, DateTimeOffset CreatedAt);
