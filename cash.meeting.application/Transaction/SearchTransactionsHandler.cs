namespace cash.meeting.application.Transaction;

public class SearchTransactionsHandler()
{
    public async Task<PagedResult<TransactionDto>> Handle(SearchTransactionsRequest request)
    {
        await Task.Delay(0);

        return new PagedResult<TransactionDto>
        {
            Items = new List<TransactionDto>(),
            TotalCount = 0,
            PageSize = request.PageSize,
            PageNumber = request.PageNumber
        };
    }
}


public record SearchTransactionsRequest(int PageSize, int PageNumber, string DeviceCode, int DeviceId, List<TransactionType> TransactionTypes) : PagedRequest(PageSize, PageNumber)
{  
}
