namespace Golden_Club_Backend.Models;

public class BarSale
{
    public int Id { get; set; }
    public int? CustomerId { get; set; }
    public int UserId { get; set; }
    public DateTime SaleAt { get; set; }
    public string State { get; set; } = "completed";
    public DateTime CreatedAt { get; set; }

    public Customer? Customer { get; set; }
    public User? User { get; set; }
    public ICollection<BarSaleDetail> BarSaleDetails { get; set; } = new List<BarSaleDetail>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}