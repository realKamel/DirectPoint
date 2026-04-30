namespace DirectPoint.DataAccess.Persistence.Entities;

internal class Order : Entity
{
    public DateTimeOffset? OrderDate { get; set; }
    public DateTimeOffset? RequiredDate { get; set; }
    public DateTimeOffset? ShippedDate { get; set; }
    public int? Status { get; set; }
    public string? Comments { get; set; }


    //Customer - order
    public Customer? Customer { get; set; }
    public int? CustomerId { get; set; }


    //Order- OrderProduct
    public ICollection<OrderProduct> Products { get; set; } = new HashSet<OrderProduct>();
}
