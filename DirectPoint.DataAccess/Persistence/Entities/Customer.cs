namespace DirectPoint.DataAccess.Persistence.Entities;

internal class Customer : Entity
{
    public string? Name { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public int? PostalCode { get; set; }
    public string? Country { get; set; }
    public decimal? CreditLimit { get; set; }

    //Employee - customer
    public Employee? SalesRepresentative { get; set; }
    public int? SalesRepresentativeId { get; set; }


    //customer - payment
    public ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();

    //customer - Orders
    public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
}
