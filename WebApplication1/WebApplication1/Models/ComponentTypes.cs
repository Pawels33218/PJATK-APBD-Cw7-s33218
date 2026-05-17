namespace WebApplication1.Models;

public class ComponentTypes
{
    public int Id { get; set; }
    public string Abbreviation { get; set; }
    public string Name { get; set; }
    
    public ICollection<Components> Component { get; set; } = new List<Components>();
}