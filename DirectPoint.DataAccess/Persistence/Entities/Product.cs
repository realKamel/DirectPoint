namespace DirectPoint.DataAccess.Persistence.Entities;

internal class Product : Entity
{
    public string? Name { get; set; }
    public int? Scale { get; set; }
    public string? Vendor { get; set; }
    public string? PdtDescription { get; set; }
    public int? QuantityInStock { get; set; }
    public decimal? BuyPrice { get; set; }
    public string? MSRP { get; set; }

    //productLine-product
    public ProductLine? ProductLine { get; set; }
    public int? ProductLineId { get; set; }

    //product- OrderProduct
    public ICollection<OrderProduct> Orders { get; set; } = new HashSet<OrderProduct>();
}
