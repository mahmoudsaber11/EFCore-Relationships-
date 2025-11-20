using EFCore_Relationships_.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFCore_Relationships_.Entity;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public BirthDay BirthDay { get; set; }
    public string Gender { get; set; }
    public string Position { get; set; }
    public string Qualifications { get; set; }


    public int AirLineId { get; set; }
    public AirLine AirLine { get; set; } = null!;

}

[Owned]
public class BirthDay 
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Day { get; set; }

}

