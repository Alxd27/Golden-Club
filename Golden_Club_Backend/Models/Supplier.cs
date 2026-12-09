namespace Golden_Club_Backend.Models;

public class Supplier
{
    public int Id { get; set; }
    public string? TaxId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string State { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}