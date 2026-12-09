namespace Golden_Club_Backend.Models;

public class Purchase
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public int UserId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public string? InvoiceNumber { get; set; }
    public string State { get; set; } = "registered";
    public DateTime CreatedAt { get; set; }

    public Supplier? Supplier { get; set; }
    public User? User { get; set; }
    public ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
}