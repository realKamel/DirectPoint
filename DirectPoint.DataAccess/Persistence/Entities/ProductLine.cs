namespace DirectPoint.DataAccess.Persistence.Entities;

internal class ProductLine : Entity
{
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    //productLine - Product
    public ICollection<Product> Products { get; set; } = new HashSet<Product>();
}
