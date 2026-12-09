namespace Golden_Club_Backend.Models;

public class PackageItem
{
    public int Id { get; set; }
    public int PackageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Quantity { get; set; }
    public string? Unit { get; set; }

    public Package? Package { get; set; }
}