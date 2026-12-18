namespace EquipmentRental.DL.Models;

public class AppData
{
    public List<Equipment> Equipment { get; set; } = new();
    public List<Rental> Rentals { get; set; } = new();
}
