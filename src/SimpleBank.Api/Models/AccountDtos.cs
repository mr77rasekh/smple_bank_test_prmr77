namespace SimpleBank.Api.Models;

public record CreateAccountRequest(long OwnerId, string Currency = "IRR");

public record AccountResponse(long Id, long OwnerId, string CardNumber, long Balance, string Currency, DateTimeOffset CreatedAt);

public record AccountWithTransactionsResponse(
    long Id,
    long OwnerId,
    string CardNumber,
    long Balance,
    string Currency,
    DateTimeOffset CreatedAt,
    List<EntryDto> Entries,
    List<TransferSummaryDto> TransfersFrom,
    List<TransferSummaryDto> TransfersTo);

public record EntryDto(long Id, long AccountId, long Amount, DateTimeOffset CreatedAt);

public record AccountEntriesResponse(long AccountId, string CardNumber, long Balance, string Currency, List<EntryDto> Entries);

public record TransferSummaryDto(long Id, long FromAccountId, long ToAccountId, long Amount, int Status, DateTimeOffset CreatedAt);
