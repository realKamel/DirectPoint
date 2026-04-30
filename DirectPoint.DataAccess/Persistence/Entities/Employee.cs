namespace DirectPoint.DataAccess.Persistence.Entities;

internal class Employee : Entity
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Extension { get; set; }
    public string? Email { get; set; }
    public string? JobTitle { get; set; }


    //Employee - customer
    public ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();


    //Employee reports to manager 
    public Employee? Manager { get; set; }
    public int? ManagerId { get; set; }
    // as manager 
    public ICollection<Employee> Reporters { get; set; } = new HashSet<Employee>();


    //employee - office
    public Office? Office { get; set; }
    public int? OfficeId { get; set; }


}
