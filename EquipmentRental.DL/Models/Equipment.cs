namespace EquipmentRental.DL.Models;

public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal DailyRate { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public string Condition { get; set; } = "Good";

    public override string ToString() =>
        $"{Name}  (₱{DailyRate:N2}/day, {AvailableQuantity} available)";
}
