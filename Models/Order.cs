namespace RetailPulse.Models;

public class Order
{
    public string OrderId { get; set; } = "";
    public string Platform { get; set; } = "";
    public string SKU { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal DeliveryFee { get; set; }
    public string Status { get; set; } = "";
    public int Flags { get; set; }
    public DateTime OrderedAt { get; set; }
}