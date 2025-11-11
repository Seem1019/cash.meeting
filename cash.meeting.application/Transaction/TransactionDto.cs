namespace cash.meeting.application.Transaction;

public class TransactionDto
{
    public long TransactionId { get; set; }
    public int DeviceId { get; set; }
    public string DeviceCode { get; set; }
    public TransactionType TransactionType { get; set; }
    public string Category { get; set; }
    public DateOnly AccountDate { get; set; }
    public decimal Total { get; set; }
}
