namespace Golden_Club_Backend.Models;

public class BarSaleDetail
{
    public int Id { get; set; }
    public int BarSaleId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public BarSale? BarSale { get; set; }
    public Product? Product { get; set; }
}