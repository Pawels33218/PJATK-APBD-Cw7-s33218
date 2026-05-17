namespace WebApplication1.Models;

public class ComponentManufacturers
{
    public int Id { get; set; }
    public string Abbreviation { get; set; } =  string.Empty;
    public string FullName { get; set; }  =  string.Empty;
    public DateTime FoundationDate { get; set; }


    public ICollection<Components> Component { get; set; } = new List<Components>();
}