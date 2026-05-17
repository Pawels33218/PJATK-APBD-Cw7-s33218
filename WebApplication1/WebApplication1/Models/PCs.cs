

using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;



public class PCs
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    
    public ICollection<PCComponents> PcComponent { get; set; }  = new List<PCComponents>();
}