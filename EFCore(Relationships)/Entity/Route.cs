
namespace EFCore_Relationships_.Entity;

public class Route
{
    public int Id { get; set; }
    public string Orgin {  get; set; }
    public string Classification{ get; set; }
    public string Destination { get; set; }
    public decimal  Distance { get; set; }

    public ICollection<Assigned> assigneds { get; set; } = [];
}
