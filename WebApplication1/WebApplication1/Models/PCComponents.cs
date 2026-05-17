namespace WebApplication1.Models;

public class PCComponents
{
    public int PcId { get; set; }
    public string ComponentCode { get; set; }
    public int Amount { get; set; }
    
    public PCs PCs { get; set; } 
    public Components Component { get; set; } 
}