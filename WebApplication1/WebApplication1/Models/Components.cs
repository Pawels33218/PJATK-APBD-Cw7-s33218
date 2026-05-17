namespace WebApplication1.Models;

public class Components
{
    public string Code  { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int ComponentManufacturersId { get; set; }
    public int ComponentTypesId  { get; set; }
    
    public ComponentTypes ComponentType { get; set; }
    public ComponentManufacturers ComponentManufacturer { get; set; }
    public ICollection<PCComponents> PcComponent { get; set; }  = new List<PCComponents>();
}