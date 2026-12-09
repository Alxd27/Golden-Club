namespace Golden_Club_Backend.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string State { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Customer? Customer { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    public ICollection<BarSale> BarSales { get; set; } = new List<BarSale>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}