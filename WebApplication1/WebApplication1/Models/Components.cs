namespace WebApplication1.Models;

public class Components
{
    public string Code  { get; set; } = string.Empty;
    public string Name { get; set; }  = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ComponentManufacturersId { get; set; }
    public int ComponentTypesId  { get; set; }
    
    public ComponentTypes ComponentTypes { get; set; }
    public ComponentManufacturers ComponentManufacturers { get; set; }
    public ICollection<PCComponents> PCComponent { get; set; } = new List<PCComponents>();
}