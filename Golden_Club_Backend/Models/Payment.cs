namespace Golden_Club_Backend.Models;

public class Payment
{
    public int Id { get; set; }
    public int? ReservationId { get; set; }
    public int? BarSaleId { get; set; }
    public int UserId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string State { get; set; } = "completed";
    public string? Reference { get; set; }
    public string? Notes { get; set; }

    public Reservation? Reservation { get; set; }
    public BarSale? BarSale { get; set; }
    public User? User { get; set; }
}