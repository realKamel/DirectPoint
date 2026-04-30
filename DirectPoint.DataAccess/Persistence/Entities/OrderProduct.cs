namespace DirectPoint.DataAccess.Persistence.Entities;

internal class OrderProduct : Entity
{
    public Product Product { get; set; }
    public int ProductId { get; set; }

    public Order Order { get; set; }
    public int OrderId { get; set; }
    
    public int? Quantity { get; set; }
    public decimal? PriceEach { get; set; }
}
