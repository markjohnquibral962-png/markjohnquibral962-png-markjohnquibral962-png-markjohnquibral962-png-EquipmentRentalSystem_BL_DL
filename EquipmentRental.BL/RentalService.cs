using EquipmentRental.DL.Models;
using EquipmentRental.DL.Repositories;

namespace EquipmentRental.BL;

public record SummaryInfo(
    int EquipmentCount,
    int ActiveRentals,
    int OverdueRentals);

/// <summary>
/// Business Logic Layer: all rules for equipment and rentals live here.
/// </summary>
public class RentalService
{
    /// <summary>
    /// Late fee = 50% of the daily rate, per unit, per late day.
    /// </summary>
    public const decimal LateFeeRate = 0.5m;

    private readonly IDataRepository repository;
    private readonly AppData data;

    public RentalService(IDataRepository repository)
    {
        this.repository = repository;
        data = repository.Load();
    }

    public string DataFilePath => repository.Location;

    public string DataFolder =>
        Path.GetDirectoryName(repository.Location) ?? "";

    private void Commit() => repository.Save(data);

    public void Save() => Commit();

    // ------------------------------------------------------------
    // EQUIPMENT
    // ------------------------------------------------------------

    public List<Equipment> GetEquipment(string? search = null)
    {
        var q = search?.Trim() ?? "";

        return data.Equipment
            .Where(e =>
                q.Length == 0 ||
                e.Name.Contains(
                    q,
                    StringComparison.OrdinalIgnoreCase) ||
                e.Category.Contains(
                    q,
                    StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.Id)
            .ToList();
    }

    public List<Equipment> GetAvailableEquipment() =>
        data.Equipment
            .Where(e => e.AvailableQuantity > 0)
            .ToList();

    public void AddEquipment(Equipment draft)
    {
        ValidateEquipment(draft);

        data.Equipment.Add(new Equipment
        {
            Id = 0,
            Name = draft.Name.Trim(),
            Category = draft.Category.Trim(),
            DailyRate = draft.DailyRate,
            TotalQuantity = draft.TotalQuantity,
            AvailableQuantity = draft.TotalQuantity,
            Condition = draft.Condition
        });

        Commit();
    }

    public void UpdateEquipment(int id, Equipment draft)
    {
        var eq = FindEquipment(id);

        ValidateEquipment(draft);

        int rented = eq.TotalQuantity - eq.AvailableQuantity;

        if (draft.TotalQuantity < rented)
        {
            throw new BusinessRuleException(
                $"{rented} unit(s) are currently rented out. " +
                "Total quantity cannot be less than that.");
        }

        eq.Name = draft.Name.Trim();
        eq.Category = draft.Category.Trim();
        eq.DailyRate = draft.DailyRate;
        eq.TotalQuantity = draft.TotalQuantity;
        eq.AvailableQuantity = draft.TotalQuantity - rented;
        eq.Condition = draft.Condition;

        Commit();
    }

    public void DeleteEquipment(int id)
    {
        var eq = FindEquipment(id);

        if (data.Rentals.Any(
            r => r.EquipmentId == id && !r.ReturnDate.HasValue))
        {
            throw new BusinessRuleException(
                "This equipment still has active rentals and cannot be deleted.");
        }

        data.Equipment.Remove(eq);

        Commit();
    }

    private static void ValidateEquipment(Equipment e)
    {
        if (string.IsNullOrWhiteSpace(e.Name))
            throw new BusinessRuleException("Equipment name is required.");

        if (e.DailyRate <= 0)
            throw new BusinessRuleException(
                "Daily rate must be greater than zero.");

        if (e.TotalQuantity < 1)
            throw new BusinessRuleException(
                "Total quantity must be at least 1.");
    }

    private Equipment FindEquipment(int id) =>
        data.Equipment.FirstOrDefault(e => e.Id == id)
        ?? throw new BusinessRuleException("Equipment not found.");

    // ------------------------------------------------------------
    // RENTALS
    // ------------------------------------------------------------

    /// <param name="status">
    /// All, Active, Overdue or Returned
    /// </param>
    public List<Rental> GetRentals(string status = "All") =>
        data.Rentals
            .Where(r => status == "All" || r.Status == status)
            .OrderByDescending(r => r.Id)
            .ToList();

    public static int CountDays(DateTime start, DateTime due) =>
        Math.Max(1, (due.Date - start.Date).Days);

    public decimal ComputeRentalTotal(
        Equipment equipment,
        int quantity,
        DateTime start,
        DateTime due) =>
        equipment.DailyRate *
        quantity *
        CountDays(start, due);

    public Rental CreateRental(
        int equipmentId,
        string customer,
        string contact,
        int quantity,
        DateTime start,
        DateTime due,
        string email = "")
    {
        if (string.IsNullOrWhiteSpace(customer))
            throw new BusinessRuleException(
                "Customer name is required.");

        if (due.Date < start.Date)
            throw new BusinessRuleException(
                "Due date cannot be earlier than the rental date.");

        var eq = FindEquipment(equipmentId);

        if (quantity < 1)
            throw new BusinessRuleException(
                "Quantity must be at least 1.");

        if (quantity > eq.AvailableQuantity)
        {
            throw new BusinessRuleException(
                $"Only {eq.AvailableQuantity} unit(s) of {eq.Name} are available.");
        }

        eq.AvailableQuantity -= quantity;

        var rental = new Rental
        {
            Id = 0,
            EquipmentId = eq.Id,
            EquipmentName = eq.Name,
            CustomerName = customer.Trim(),
            Contact = contact.Trim(),
            Email = (email ?? "").Trim(),
            Quantity = quantity,
            StartDate = start.Date,
            DueDate = due.Date,
            TotalCost = ComputeRentalTotal(
                eq,
                quantity,
                start,
                due)
        };

        data.Rentals.Add(rental);

        Commit();

        return rental;
    }

    /// <summary>
    /// Active rentals whose due date is the given day.
    /// </summary>
    public List<Rental> GetActiveRentalsDueOn(DateTime day) =>
        data.Rentals
            .Where(r =>
                !r.ReturnDate.HasValue &&
                r.DueDate.Date == day.Date)
            .ToList();

    public void MarkReminderSent(int rentalId)
    {
        FindRental(rentalId).ReminderSent = true;

        Commit();
    }

    /// <summary>
    /// Preview the late fee if the item were returned today.
    /// </summary>
    public decimal ComputeLateFee(
        Rental rental,
        out int lateDays)
    {
        lateDays = Math.Max(
            0,
            (DateTime.Today - rental.DueDate.Date).Days);

        var rate = data.Equipment
            .FirstOrDefault(e => e.Id == rental.EquipmentId)
            ?.DailyRate ?? 0m;

        return lateDays *
               rate *
               rental.Quantity *
               LateFeeRate;
    }

    public void ReturnRental(int rentalId)
    {
        var rental = FindRental(rentalId);

        if (rental.ReturnDate.HasValue)
        {
            throw new BusinessRuleException(
                "This item was already returned.");
        }

        rental.LateFee = ComputeLateFee(rental, out _);
        rental.ReturnDate = DateTime.Today;

        var eq = data.Equipment
            .FirstOrDefault(e => e.Id == rental.EquipmentId);

        if (eq != null)
        {
            eq.AvailableQuantity = Math.Min(
                eq.TotalQuantity,
                eq.AvailableQuantity + rental.Quantity);
        }

        Commit();
    }

    public void DeleteRental(int rentalId)
    {
        var rental = FindRental(rentalId);

        if (!rental.ReturnDate.HasValue)
        {
            throw new BusinessRuleException(
                "Only returned rentals can be deleted. Return the item first.");
        }

        data.Rentals.Remove(rental);

        Commit();
    }
    
    private Rental FindRental(int id) =>
        data.Rentals.FirstOrDefault(r => r.Id == id)
        ?? throw new BusinessRuleException("Rental not found.");

    // ------------------------------------------------------------
    // SUMMARY
    // ------------------------------------------------------------

    public SummaryInfo GetSummary() => new(
        data.Equipment.Count,
        data.Rentals.Count(r => r.Status == "Active"),
        data.Rentals.Count(r => r.Status == "Overdue"));
}