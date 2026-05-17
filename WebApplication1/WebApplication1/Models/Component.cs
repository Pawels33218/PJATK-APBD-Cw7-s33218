namespace WebApplication1.Models;

public class Component
{
    public string Code  { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int ComponentManufacturersId { get; set; }
    public int ComponentTypesId  { get; set; }
    
    public ComponentType ComponentTypes { get; set; }
    public ComponentManufacturer ComponentManufacturers { get; set; }
    public ICollection<PCComponent> PcComponents { get; set; }  = new List<PCComponent>();
}