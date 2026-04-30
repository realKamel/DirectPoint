namespace DirectPoint.DataAccess.Persistence.Entities;

internal class Payment
{
    public required Guid CheckNumber { get; set; }
    public DateTimeOffset? PaymentDate { get; set; }
    public decimal? Amount { get; set; }

    //customer - payment
    public Customer? Customer { get; set; }
    public int? CustomerId { get; set; }
}
