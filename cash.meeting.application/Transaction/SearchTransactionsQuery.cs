namespace cash.meeting.application.Transaction;

public record SearchTransactionsQuery(
    int PageSize = 10,
    int PageNumber = 1,
    string DeviceCode = "",
    int DeviceId = 0,
    TransactionType[]? TransactionTypes = null) : PagedRequest(PageSize, PageNumber)
{
    public SearchTransactionsRequest ToRequest() => new(
        PageSize,
        PageNumber,
        DeviceCode,
        DeviceId,
        TransactionTypes?.ToList() ?? []
    );
}