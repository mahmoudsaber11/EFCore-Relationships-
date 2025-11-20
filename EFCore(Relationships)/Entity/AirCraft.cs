namespace EFCore_Relationships_.Entity;

public class AirCraft
{
      public int Id { get; set; }
      public string Model { get; set; }
      public decimal Capacity { get; set; }

      
      public Crew? Crew { get; set; } 


     public int AirLineId { get; set; }
    public AirLine AirLine { get; set; } = null!;

}
