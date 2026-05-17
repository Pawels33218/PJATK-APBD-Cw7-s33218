
namespace WebApplication1.Models;

public class PCComponents
{
    public int PcId { get; set; }
    public string ComponentCode { get; set; } =  string.Empty;
    public int Amount { get; set; }
    
    public PCs PCs { get; set; } 
    public Components Components { get; set; } 
}