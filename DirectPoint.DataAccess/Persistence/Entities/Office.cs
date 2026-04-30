namespace DirectPoint.DataAccess.Persistence.Entities;

internal class Office : Entity
{
    public string? City { get; set; }
    public string? Phone { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? Territory { get; set; }
    public int? PostalCode { get; set; }


    //employee - office
    public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
}
