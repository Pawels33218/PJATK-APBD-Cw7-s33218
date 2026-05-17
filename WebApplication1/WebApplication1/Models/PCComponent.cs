namespace WebApplication1.Models;

public class PCComponent
{
    public int PcId { get; set; }
    public string ComponentCode { get; set; }
    public int Amount { get; set; }
    
    public PC PC { get; set; } 
    public Component Component { get; set; } 
}