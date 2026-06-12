namespace RetailPulse.Models;

public class StockMovement
{
    public int MovementId { get; set; }
    public string SKU { get; set; } = "";
    public string MovementType { get; set; } = "";
    public int Quantity { get; set; }
    public string ReferenceId { get; set; } = "";
    public string Notes { get; set; } = "";
}