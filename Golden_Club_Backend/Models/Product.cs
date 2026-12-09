namespace Golden_Club_Backend.Models;

public class Product
{
    public int Id { get; set; }
    public int ProductCategoryId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal Stock { get; set; }
    public decimal SalePrice { get; set; }
    public string State { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ProductCategory? ProductCategory { get; set; }
    public ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
    public ICollection<BarSaleDetail> BarSaleDetails { get; set; } = new List<BarSaleDetail>();
}