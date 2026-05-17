namespace WebApplication1.Models;

public class ComponentManufacturers
{
    public int Id { get; set; }
    public string Abbreviation { get; set; }
    public string FullName { get; set; }
    public DateTime FoundationDate { get; set; }
    
    public ICollection<Components> Component { get; set; } = new List<Components>();
}