namespace cash.meeting.application;

public record PagedRequest(int PageSize, int PageNumber)
{
    public PagedRequest() : this(500, 1)
    {
    }
}