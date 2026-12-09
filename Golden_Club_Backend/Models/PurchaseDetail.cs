namespace Golden_Club_Backend.Models;

public class PurchaseDetail
{
    public int Id { get; set; }
    public int PurchaseId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }

    public Purchase? Purchase { get; set; }
    public Product? Product { get; set; }
}