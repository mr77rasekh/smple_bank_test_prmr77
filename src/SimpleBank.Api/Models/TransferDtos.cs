namespace SimpleBank.Api.Models;

public record CreateTransferRequest(string ToCardNumber, long Amount);

public record TransferResponse(
    long Id,
    long FromAccountId,
    long ToAccountId,
    long Amount,
    int Status,
    string StatusName,
    DateTimeOffset CreatedAt);

public record TransferReportItem(
    long Id,
    long FromAccountId,
    long ToAccountId,
    long Amount,
    int Status,
    DateTimeOffset CreatedAt);

public record TransferReportResponse(List<TransferReportItem> Items, string Period);
