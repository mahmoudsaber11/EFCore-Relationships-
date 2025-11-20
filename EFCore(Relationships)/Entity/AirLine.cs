namespace EFCore_Relationships_.Entity;

public class AirLine
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ContactPerson { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }


    public ICollection<Employee> EmployeessWorks { get; set; } = [];

    public ICollection<Transaction> Transactions { get; set; } = [];

    public ICollection<AirCraft> AirCrafts { get; set; } = [];

}
